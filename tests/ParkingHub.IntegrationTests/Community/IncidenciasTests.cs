using System.Net;
using System.Text.Json;
using ParkingHub.IntegrationTests.Infrastructure;

namespace ParkingHub.IntegrationTests.Community;

[Collection("Integration")]
public class IncidenciasTests(ParkingHubWebApplicationFactory factory)
    : IntegrationTestBase(factory)
{
    private static object BuildIncidenciaBody(
        string titulo = "Puerta averiada",
        string categoria = "AVERIA",
        string urgencia = "ALTA") => new
    {
        titulo,
        descripcion = "La puerta de acceso no cierra correctamente.",
        categoria,
        urgencia
    };

    private async Task<string> CreatePropietarioTokenAsync() =>
        await CreateUserAndLoginAsync($"prop-inc-{Guid.NewGuid():N}@test.com", "Test123!", "PROPIETARIO");

    private async Task<string> CreateInquilinoTokenAsync() =>
        await CreateUserAndLoginAsync($"inq-inc-{Guid.NewGuid():N}@test.com", "Test123!", "INQUILINO");

    private async Task<(HttpStatusCode Status, JsonElement Body)> PostIncidenciaJson(string token, object body)
    {
        var req = new HttpRequestMessage(HttpMethod.Post, "/api/v1/incidencias");
        req.Headers.Host = Host;
        req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        req.Content = new StringContent(
            JsonSerializer.Serialize(body),
            System.Text.Encoding.UTF8,
            "application/json");
        var resp = await Client.SendAsync(req);
        var json = JsonSerializer.Deserialize<JsonElement>(await resp.Content.ReadAsStringAsync());
        return (resp.StatusCode, json);
    }

    [Fact]
    public async Task Propietario_CreaIncidencia_Returns201()
    {
        var token = await CreatePropietarioTokenAsync();
        var (status, resp) = await PostIncidenciaJson(token, BuildIncidenciaBody());

        Assert.Equal(HttpStatusCode.Created, status);
        Assert.Equal("ABIERTA", resp.GetProperty("data").GetProperty("estado").GetString());
        Assert.Equal("AVERIA", resp.GetProperty("data").GetProperty("categoria").GetString());
    }

    [Fact]
    public async Task Inquilino_CreaIncidencia_Returns201()
    {
        var token = await CreateInquilinoTokenAsync();
        var (status, resp) = await PostIncidenciaJson(token, BuildIncidenciaBody("Cámara sin imagen", "SEGURIDAD", "URGENTE"));

        Assert.Equal(HttpStatusCode.Created, status);
        Assert.Equal("ABIERTA", resp.GetProperty("data").GetProperty("estado").GetString());
    }

    [Fact]
    public async Task CrearIncidencia_NotificaAdminGestor_NoFalla()
    {
        // La notificación es fire-and-forget; solo verificamos que la creación no falla
        var token = await CreatePropietarioTokenAsync();
        var (status, _) = await PostIncidenciaJson(token, BuildIncidenciaBody("Test notificación", "LIMPIEZA", "BAJA"));
        Assert.Equal(HttpStatusCode.Created, status);
    }

    [Fact]
    public async Task Admin_CambiaEstado_Returns200()
    {
        var propToken = await CreatePropietarioTokenAsync();
        var (_, created) = await PostIncidenciaJson(propToken, BuildIncidenciaBody());
        var id = created.GetProperty("data").GetProperty("id").GetString()!;

        var adminToken = await LoginSuperAdminAsync();
        var (status, resp) = await SendWithStatusAsync(
            Req(HttpMethod.Patch, $"/api/v1/incidencias/{id}", new { estado = "EN_PROGRESO" }, adminToken));

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal("EN_PROGRESO", resp.GetProperty("data").GetProperty("estado").GetString());
    }

    [Fact]
    public async Task Propietario_NoPuedeCambiarEstado_Returns403()
    {
        var propToken = await CreatePropietarioTokenAsync();
        var (_, created) = await PostIncidenciaJson(propToken, BuildIncidenciaBody());
        var id = created.GetProperty("data").GetProperty("id").GetString()!;

        var (status, _) = await SendWithStatusAsync(
            Req(HttpMethod.Patch, $"/api/v1/incidencias/{id}", new { estado = "CERRADA" }, propToken));

        Assert.Equal(HttpStatusCode.Forbidden, status);
    }

    [Fact]
    public async Task Admin_GetDetalle_TieneComentariosInternos()
    {
        var propToken = await CreatePropietarioTokenAsync();
        var (_, created) = await PostIncidenciaJson(propToken, BuildIncidenciaBody());
        var id = created.GetProperty("data").GetProperty("id").GetString()!;

        var adminToken = await LoginSuperAdminAsync();
        await SendWithStatusAsync(
            Req(HttpMethod.Post, $"/api/v1/incidencias/{id}/comentarios", new { texto = "Revisando el problema" }, adminToken));

        var (status, resp) = await SendWithStatusAsync(
            Req(HttpMethod.Get, $"/api/v1/incidencias/{id}", token: adminToken));

        Assert.Equal(HttpStatusCode.OK, status);
        var comentarios = resp.GetProperty("data").GetProperty("comentariosInternos");
        Assert.False(comentarios.ValueKind == JsonValueKind.Null);
        Assert.NotEmpty(comentarios.EnumerateArray().ToList());
    }

    [Fact]
    public async Task Propietario_GetDetalle_NoTieneComentariosInternos()
    {
        var propToken = await CreatePropietarioTokenAsync();
        var (_, created) = await PostIncidenciaJson(propToken, BuildIncidenciaBody());
        var id = created.GetProperty("data").GetProperty("id").GetString()!;

        var adminToken = await LoginSuperAdminAsync();
        await SendWithStatusAsync(
            Req(HttpMethod.Post, $"/api/v1/incidencias/{id}/comentarios", new { texto = "Interno" }, adminToken));

        var (status, resp) = await SendWithStatusAsync(
            Req(HttpMethod.Get, $"/api/v1/incidencias/{id}", token: propToken));

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal(JsonValueKind.Null, resp.GetProperty("data").GetProperty("comentariosInternos").ValueKind);
    }

    [Fact]
    public async Task Admin_ListadoConFiltroUrgencia_Returns200()
    {
        var propToken = await CreatePropietarioTokenAsync();
        await PostIncidenciaJson(propToken, BuildIncidenciaBody("Urgente test", urgencia: "URGENTE"));

        var adminToken = await LoginSuperAdminAsync();
        var (status, resp) = await SendWithStatusAsync(
            Req(HttpMethod.Get, "/api/v1/incidencias?urgencia=URGENTE", token: adminToken));

        Assert.Equal(HttpStatusCode.OK, status);
        var lista = resp.GetProperty("data").EnumerateArray().ToList();
        Assert.NotEmpty(lista);
        Assert.All(lista, i => Assert.Equal("URGENTE", i.GetProperty("urgencia").GetString()));
    }

    [Fact]
    public async Task Propietario_SoloVeSusIncidencias()
    {
        var prop1Token = await CreatePropietarioTokenAsync();
        var prop2Token = await CreatePropietarioTokenAsync();

        await PostIncidenciaJson(prop1Token, BuildIncidenciaBody("Inc de prop1"));
        await PostIncidenciaJson(prop2Token, BuildIncidenciaBody("Inc de prop2"));

        var (status, resp) = await SendWithStatusAsync(
            Req(HttpMethod.Get, "/api/v1/incidencias", token: prop1Token));

        Assert.Equal(HttpStatusCode.OK, status);
        var lista = resp.GetProperty("data").EnumerateArray().ToList();
        Assert.All(lista, i => Assert.Equal("Inc de prop1", i.GetProperty("titulo").GetString()));
    }

    [Fact]
    public async Task UsuarioAnonimo_NoAccede_Returns401()
    {
        var req = new HttpRequestMessage(HttpMethod.Get, "/api/v1/incidencias");
        req.Headers.Host = Host;
        var resp = await Client.SendAsync(req);
        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }
}
