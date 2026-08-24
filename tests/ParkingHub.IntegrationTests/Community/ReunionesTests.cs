using System.Net;
using System.Text.Json;
using ParkingHub.IntegrationTests.Infrastructure;

namespace ParkingHub.IntegrationTests.Community;

[Collection("Integration")]
public class ReunionesTests(ParkingHubWebApplicationFactory factory)
    : IntegrationTestBase(factory)
{
    private async Task<string> CreatePropietarioTokenAsync()
    {
        var email = $"prop-reun-{Guid.NewGuid():N}@test.com";
        return await CreateUserAndLoginAsync(email, "Test123!", "PROPIETARIO");
    }

    private static object BuildReunionBody(string titulo = "Junta general") => new
    {
        titulo,
        descripcion = "Orden del día: presupuesto 2027",
        fechaHora = DateTime.UtcNow.AddDays(10).ToString("O"),
        lugar = "Sala de reuniones, planta 0",
        modalidad = "PRESENCIAL"
    };

    [Fact]
    public async Task Admin_CreaReunion_Returns201()
    {
        var token = await LoginSuperAdminAsync();
        var (status, resp) = await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/reuniones", BuildReunionBody(), token));

        Assert.Equal(HttpStatusCode.Created, status);
        Assert.Equal("CONVOCADA", resp.GetProperty("data").GetProperty("estado").GetString());
    }

    [Fact]
    public async Task Propietario_ListaReuniones_MiAsistenciaPendiente()
    {
        var adminToken = await LoginSuperAdminAsync();
        await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/reuniones", BuildReunionBody("Reunión listado"), adminToken));

        var propToken = await CreatePropietarioTokenAsync();
        var (status, resp) = await SendWithStatusAsync(Req(HttpMethod.Get, "/api/v1/reuniones", token: propToken));

        Assert.Equal(HttpStatusCode.OK, status);
        var lista = resp.GetProperty("data").EnumerateArray().ToList();
        Assert.NotEmpty(lista);
        Assert.Equal("PENDIENTE", lista.First().GetProperty("miAsistencia").GetString());
    }

    [Fact]
    public async Task Propietario_ConfirmaAsistencia_LuegoApareceCONFIRMADA()
    {
        var adminToken = await LoginSuperAdminAsync();
        var (_, created) = await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/reuniones", BuildReunionBody("Reunión confirmar"), adminToken));
        var id = created.GetProperty("data").GetProperty("id").GetString()!;

        var propToken = await CreatePropietarioTokenAsync();
        var (confirmStatus, _) = await SendWithStatusAsync(
            Req(HttpMethod.Put, $"/api/v1/reuniones/{id}/asistencia", new { estado = "CONFIRMADA" }, propToken));
        Assert.Equal(HttpStatusCode.OK, confirmStatus);

        var (listStatus, listResp) = await SendWithStatusAsync(Req(HttpMethod.Get, "/api/v1/reuniones", token: propToken));
        var reunion = listResp.GetProperty("data").EnumerateArray()
            .FirstOrDefault(r => r.GetProperty("id").GetString() == id);
        Assert.Equal("CONFIRMADA", reunion.GetProperty("miAsistencia").GetString());
    }

    [Fact]
    public async Task Admin_PublicaActa_EstadoCambiaCELEBRADA()
    {
        var adminToken = await LoginSuperAdminAsync();
        var (_, created) = await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/reuniones", BuildReunionBody("Reunión acta"), adminToken));
        var id = created.GetProperty("data").GetProperty("id").GetString()!;

        var (status, _) = await SendWithStatusAsync(
            Req(HttpMethod.Put, $"/api/v1/reuniones/{id}/acta", new { acta = "Se aprobó el presupuesto por unanimidad." }, adminToken));
        Assert.Equal(HttpStatusCode.OK, status);

        var (detStatus, detResp) = await SendWithStatusAsync(Req(HttpMethod.Get, $"/api/v1/reuniones/{id}", token: adminToken));
        Assert.Equal(HttpStatusCode.OK, detStatus);
        Assert.Equal("CELEBRADA", detResp.GetProperty("data").GetProperty("estado").GetString());
        Assert.NotNull(detResp.GetProperty("data").GetProperty("acta").GetString());
    }

    [Fact]
    public async Task Admin_CancelaReunion_EstadoCANCELADA()
    {
        var adminToken = await LoginSuperAdminAsync();
        var (_, created) = await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/reuniones", BuildReunionBody("Reunión cancelar"), adminToken));
        var id = created.GetProperty("data").GetProperty("id").GetString()!;

        var (status, _) = await SendWithStatusAsync(Req(HttpMethod.Put, $"/api/v1/reuniones/{id}/cancelar", token: adminToken));
        Assert.Equal(HttpStatusCode.OK, status);

        var (detStatus, detResp) = await SendWithStatusAsync(Req(HttpMethod.Get, $"/api/v1/reuniones/{id}", token: adminToken));
        Assert.Equal("CANCELADA", detResp.GetProperty("data").GetProperty("estado").GetString());
    }

    [Fact]
    public async Task Inquilino_NoAccedeAReuniones_Returns403()
    {
        var inqToken = await CreateUserAndLoginAsync($"inq-reun-{Guid.NewGuid():N}@test.com", "Test123!", "INQUILINO");
        var (status, _) = await SendWithStatusAsync(Req(HttpMethod.Get, "/api/v1/reuniones", token: inqToken));
        Assert.Equal(HttpStatusCode.Forbidden, status);
    }
}
