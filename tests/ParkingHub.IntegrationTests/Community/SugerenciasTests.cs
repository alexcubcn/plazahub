using System.Net;
using System.Text.Json;
using ParkingHub.IntegrationTests.Infrastructure;

namespace ParkingHub.IntegrationTests.Community;

[Collection("Integration")]
public class SugerenciasTests(ParkingHubWebApplicationFactory factory)
    : IntegrationTestBase(factory)
{
    private async Task<string> CreatePropietarioTokenAsync() =>
        await CreateUserAndLoginAsync($"prop-sug-{Guid.NewGuid():N}@test.com", "Test123!", "PROPIETARIO");

    [Fact]
    public async Task Propietario_EnviaSugerencia_Returns201()
    {
        var token = await CreatePropietarioTokenAsync();
        var body = new { tipo = "SUGERENCIA", contenido = "Instalar más iluminación en la planta -1.", anonima = false };

        var (status, resp) = await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/sugerencias", body, token));

        Assert.Equal(HttpStatusCode.Created, status);
        Assert.Equal("SUGERENCIA", resp.GetProperty("data").GetProperty("tipo").GetString());
        Assert.Equal("RECIBIDA", resp.GetProperty("data").GetProperty("estado").GetString());
        Assert.False(resp.GetProperty("data").GetProperty("anonima").GetBoolean());
    }

    [Fact]
    public async Task Propietario_EnviaQuejaAnonima_AutorIdNull()
    {
        var token = await CreatePropietarioTokenAsync();
        var body = new { tipo = "QUEJA", contenido = "El acceso al parking es inseguro.", anonima = true };

        var (status, resp) = await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/sugerencias", body, token));

        Assert.Equal(HttpStatusCode.Created, status);
        Assert.Equal(JsonValueKind.Null, resp.GetProperty("data").GetProperty("autorId").ValueKind);
        Assert.True(resp.GetProperty("data").GetProperty("anonima").GetBoolean());
    }

    [Fact]
    public async Task Admin_CambiaEstadoConNota_Returns200()
    {
        var propToken = await CreatePropietarioTokenAsync();
        var (_, created) = await SendWithStatusAsync(
            Req(HttpMethod.Post, "/api/v1/sugerencias",
                new { tipo = "SUGERENCIA", contenido = "Mejorar la señalización.", anonima = false },
                propToken));
        var id = created.GetProperty("data").GetProperty("id").GetString()!;

        var adminToken = await LoginSuperAdminAsync();
        var (status, resp) = await SendWithStatusAsync(
            Req(HttpMethod.Patch, $"/api/v1/sugerencias/{id}",
                new { estado = "RESUELTA", notaRespuesta = "Se ha instalado señalización adicional." },
                adminToken));

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal("RESUELTA", resp.GetProperty("data").GetProperty("estado").GetString());
    }

    [Fact]
    public async Task Propietario_SoloVeSusSugerencias()
    {
        var prop1Token = await CreatePropietarioTokenAsync();
        var prop2Token = await CreatePropietarioTokenAsync();

        await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/sugerencias",
            new { tipo = "SUGERENCIA", contenido = "Sugerencia de prop1.", anonima = false }, prop1Token));
        await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/sugerencias",
            new { tipo = "SUGERENCIA", contenido = "Sugerencia de prop2.", anonima = false }, prop2Token));

        var (status, resp) = await SendWithStatusAsync(Req(HttpMethod.Get, "/api/v1/sugerencias", token: prop1Token));

        Assert.Equal(HttpStatusCode.OK, status);
        var lista = resp.GetProperty("data").EnumerateArray().ToList();
        Assert.NotEmpty(lista);
        Assert.DoesNotContain(lista, s => s.GetProperty("tipo").GetString() == "SUGERENCIA" &&
            lista.Any(other => other.GetProperty("id").GetString() != s.GetProperty("id").GetString()));
    }

    [Fact]
    public async Task Admin_ListaTodas_VeQuejaAnonimaSinAutor()
    {
        var propToken = await CreatePropietarioTokenAsync();
        await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/sugerencias",
            new { tipo = "QUEJA", contenido = "Queja anónima de prueba.", anonima = true }, propToken));

        var adminToken = await LoginSuperAdminAsync();
        var (status, resp) = await SendWithStatusAsync(
            Req(HttpMethod.Get, "/api/v1/sugerencias?tipo=QUEJA", token: adminToken));

        Assert.Equal(HttpStatusCode.OK, status);
        var lista = resp.GetProperty("data").EnumerateArray().ToList();
        var quejaAnonima = lista.FirstOrDefault(s =>
            s.GetProperty("anonima").GetBoolean() &&
            s.GetProperty("autorId").ValueKind == JsonValueKind.Null);
        Assert.NotEqual(default, quejaAnonima);
    }

    [Fact]
    public async Task UsuarioAnonimo_NoAccede_Returns401()
    {
        var req = new HttpRequestMessage(HttpMethod.Get, "/api/v1/sugerencias");
        req.Headers.Host = Host;
        var resp = await Client.SendAsync(req);
        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }
}
