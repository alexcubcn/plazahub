using System.Net;
using System.Text.Json;
using ParkingHub.IntegrationTests.Infrastructure;

namespace ParkingHub.IntegrationTests.Community;

[Collection("Integration")]
public class DirectorioTests(ParkingHubWebApplicationFactory factory)
    : IntegrationTestBase(factory)
{
    private static object BuildContactoBody(string nombre = "Reparación puertas") => new
    {
        nombre,
        telefono = "+34 93 123 45 67",
        categoria = "MANTENIMIENTO",
        descripcion = "Empresa de mantenimiento de puertas automáticas",
        email = (string?)null,
        orden = 1
    };

    [Fact]
    public async Task Admin_CreaContacto_Returns201()
    {
        var token = await LoginSuperAdminAsync();
        var (status, resp) = await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/directorio", BuildContactoBody(), token));

        Assert.Equal(HttpStatusCode.Created, status);
        Assert.Equal("MANTENIMIENTO", resp.GetProperty("data").GetProperty("categoria").GetString());
        Assert.True(resp.GetProperty("data").GetProperty("activo").GetBoolean());
    }

    [Fact]
    public async Task Propietario_VeContacto_Returns200()
    {
        var adminToken = await LoginSuperAdminAsync();
        await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/directorio", BuildContactoBody("Cámaras seguridad"), adminToken));

        var propToken = await CreateUserAndLoginAsync($"prop-dir-{Guid.NewGuid():N}@test.com", "Test123!", "PROPIETARIO");
        var (status, resp) = await SendWithStatusAsync(Req(HttpMethod.Get, "/api/v1/directorio", token: propToken));

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.NotEmpty(resp.GetProperty("data").EnumerateArray().ToList());
    }

    [Fact]
    public async Task Inquilino_VeDirectorio_Returns200()
    {
        var inqToken = await CreateUserAndLoginAsync($"inq-dir-{Guid.NewGuid():N}@test.com", "Test123!", "INQUILINO");
        var (status, _) = await SendWithStatusAsync(Req(HttpMethod.Get, "/api/v1/directorio", token: inqToken));
        Assert.Equal(HttpStatusCode.OK, status);
    }

    [Fact]
    public async Task Admin_DesactivaContacto_NoApareceEnListadoPublico()
    {
        var adminToken = await LoginSuperAdminAsync();
        var (_, created) = await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/directorio", BuildContactoBody("Proveedor inactivo"), adminToken));
        var id = created.GetProperty("data").GetProperty("id").GetString()!;

        await SendWithStatusAsync(Req(HttpMethod.Patch, $"/api/v1/directorio/{id}", new { activo = false }, adminToken));

        var propToken = await CreateUserAndLoginAsync($"prop-dir2-{Guid.NewGuid():N}@test.com", "Test123!", "PROPIETARIO");
        var (status, resp) = await SendWithStatusAsync(Req(HttpMethod.Get, "/api/v1/directorio", token: propToken));
        var lista = resp.GetProperty("data").EnumerateArray().ToList();
        Assert.DoesNotContain(lista, c => c.GetProperty("id").GetString() == id);
    }

    [Fact]
    public async Task Admin_ListaConInactivosTrue_VeContactoInactivo()
    {
        var adminToken = await LoginSuperAdminAsync();
        var (_, created) = await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/directorio", BuildContactoBody("Inactivo visible admin"), adminToken));
        var id = created.GetProperty("data").GetProperty("id").GetString()!;
        await SendWithStatusAsync(Req(HttpMethod.Patch, $"/api/v1/directorio/{id}", new { activo = false }, adminToken));

        var (status, resp) = await SendWithStatusAsync(Req(HttpMethod.Get, "/api/v1/directorio?incluirInactivos=true", token: adminToken));
        Assert.Equal(HttpStatusCode.OK, status);
        var lista = resp.GetProperty("data").EnumerateArray().ToList();
        var encontrado = lista.FirstOrDefault(c => c.GetProperty("id").GetString() == id);
        Assert.NotEqual(default, encontrado);
        Assert.False(encontrado.GetProperty("activo").GetBoolean());
    }

    [Fact]
    public async Task UsuarioAnonimo_NoAccedeAlDirectorio_Returns401()
    {
        var req = new HttpRequestMessage(HttpMethod.Get, "/api/v1/directorio");
        req.Headers.Host = Host;
        var resp = await Client.SendAsync(req);
        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }

    [Fact]
    public async Task Admin_EliminaContacto_Returns204()
    {
        var adminToken = await LoginSuperAdminAsync();
        var (_, created) = await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/directorio", BuildContactoBody("Eliminar test"), adminToken));
        var id = created.GetProperty("data").GetProperty("id").GetString()!;

        var (status, _) = await SendWithStatusAsync(Req(HttpMethod.Delete, $"/api/v1/directorio/{id}", token: adminToken));
        Assert.Equal(HttpStatusCode.NoContent, status);
    }
}
