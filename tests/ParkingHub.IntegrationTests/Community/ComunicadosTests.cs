using System.Net;
using System.Text.Json;
using ParkingHub.IntegrationTests.Infrastructure;

namespace ParkingHub.IntegrationTests.Community;

[Collection("Integration")]
public class ComunicadosTests(ParkingHubWebApplicationFactory factory)
    : IntegrationTestBase(factory)
{
    private async Task<string> CreatePropietarioTokenAsync()
    {
        var email = $"prop-com-{Guid.NewGuid():N}@test.com";
        return await CreateUserAndLoginAsync(email, "Test123!", "PROPIETARIO");
    }

    private async Task<string> CreateInquilinoTokenAsync()
    {
        var email = $"inq-com-{Guid.NewGuid():N}@test.com";
        return await CreateUserAndLoginAsync(email, "Test123!", "INQUILINO");
    }

    [Fact]
    public async Task Admin_CreaComunicado_Returns201()
    {
        var token = await LoginSuperAdminAsync();
        var body = new { titulo = "Test circular", cuerpo = "<p>Contenido</p>", tipo = "CIRCULAR", destinatarios = "TODOS" };

        var (status, resp) = await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/comunicados", body, token));

        Assert.Equal(HttpStatusCode.Created, status);
        Assert.True(resp.GetProperty("success").GetBoolean());
        Assert.Equal("CIRCULAR", resp.GetProperty("data").GetProperty("tipo").GetString());
    }

    [Fact]
    public async Task Propietario_ListaComunicados_LeidoFalseInicialmente()
    {
        var adminToken = await LoginSuperAdminAsync();
        var body = new { titulo = "Aviso test", cuerpo = "<p>Texto</p>", tipo = "AVISO", destinatarios = "PROPIETARIOS" };
        await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/comunicados", body, adminToken));

        var propToken = await CreatePropietarioTokenAsync();
        var (status, resp) = await SendWithStatusAsync(Req(HttpMethod.Get, "/api/v1/comunicados", token: propToken));

        Assert.Equal(HttpStatusCode.OK, status);
        var lista = resp.GetProperty("data").EnumerateArray().ToList();
        Assert.NotEmpty(lista);
        Assert.False(lista.First().GetProperty("leido").GetBoolean());
    }

    [Fact]
    public async Task Propietario_MarcaLeido_LuegoAparaceLeido()
    {
        var adminToken = await LoginSuperAdminAsync();
        var body = new { titulo = "Circular lectura", cuerpo = "<p>x</p>", tipo = "CIRCULAR", destinatarios = "TODOS" };
        var (_, created) = await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/comunicados", body, adminToken));
        var id = created.GetProperty("data").GetProperty("id").GetString()!;

        var propToken = await CreatePropietarioTokenAsync();
        var (leerStatus, _) = await SendWithStatusAsync(Req(HttpMethod.Post, $"/api/v1/comunicados/{id}/leer", token: propToken));
        Assert.Equal(HttpStatusCode.OK, leerStatus);

        // Segunda llamada es idempotente
        var (leerStatus2, _) = await SendWithStatusAsync(Req(HttpMethod.Post, $"/api/v1/comunicados/{id}/leer", token: propToken));
        Assert.Equal(HttpStatusCode.OK, leerStatus2);

        var (listStatus, listResp) = await SendWithStatusAsync(Req(HttpMethod.Get, "/api/v1/comunicados", token: propToken));
        Assert.Equal(HttpStatusCode.OK, listStatus);
        var leido = listResp.GetProperty("data").EnumerateArray()
            .FirstOrDefault(c => c.GetProperty("id").GetString() == id);
        Assert.True(leido.GetProperty("leido").GetBoolean());
    }

    [Fact]
    public async Task Admin_GetDetalle_TieneTotalLecturas()
    {
        var adminToken = await LoginSuperAdminAsync();
        var body = new { titulo = "Detalle test", cuerpo = "<p>y</p>", tipo = "INFORMACION", destinatarios = "TODOS" };
        var (_, created) = await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/comunicados", body, adminToken));
        var id = created.GetProperty("data").GetProperty("id").GetString()!;

        var propToken = await CreatePropietarioTokenAsync();
        await SendWithStatusAsync(Req(HttpMethod.Post, $"/api/v1/comunicados/{id}/leer", token: propToken));

        var (status, resp) = await SendWithStatusAsync(Req(HttpMethod.Get, $"/api/v1/comunicados/{id}", token: adminToken));
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal(1, resp.GetProperty("data").GetProperty("totalLecturas").GetInt32());
    }

    [Fact]
    public async Task Inquilino_NoPuedeVerComunicadoSoloPropietarios()
    {
        var adminToken = await LoginSuperAdminAsync();
        var body = new { titulo = "Solo propietarios", cuerpo = "<p>z</p>", tipo = "AVISO", destinatarios = "PROPIETARIOS" };
        var (_, created) = await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/comunicados", body, adminToken));
        var id = created.GetProperty("data").GetProperty("id").GetString()!;

        var inqToken = await CreateInquilinoTokenAsync();
        var (status, _) = await SendWithStatusAsync(Req(HttpMethod.Post, $"/api/v1/comunicados/{id}/leer", token: inqToken));
        Assert.Equal(HttpStatusCode.Forbidden, status);
    }
}
