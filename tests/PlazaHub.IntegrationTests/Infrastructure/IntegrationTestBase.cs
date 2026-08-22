using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PlazaHub.Domain.Spots;
using PlazaHub.Infrastructure.Auth;
using PlazaHub.Infrastructure.Persistence;
using System.Net.Http.Headers;

namespace PlazaHub.IntegrationTests.Infrastructure;

public abstract class IntegrationTestBase : IClassFixture<PlazaHubWebApplicationFactory>
{
    protected readonly HttpClient Client;
    protected readonly PlazaHubWebApplicationFactory Factory;
    protected const string Host = "barcelona.plazahub.com";
    protected const string SuperAdminEmail = "superadmin@plazahub.com";
    protected const string SuperAdminPassword = "SuperAdmin123!";

    protected IntegrationTestBase(PlazaHubWebApplicationFactory factory)
    {
        Factory = factory;
        Client = factory.CreateClient();
    }

    protected HttpRequestMessage Req(HttpMethod method, string url, object? body = null, string? token = null)
    {
        var req = new HttpRequestMessage(method, url);
        req.Headers.Host = Host;
        if (body is not null)
            req.Content = new StringContent(
                JsonSerializer.Serialize(body),
                System.Text.Encoding.UTF8,
                "application/json");
        if (token is not null)
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return req;
    }

    protected async Task<string> LoginSuperAdminAsync() =>
        await PlazaHubWebApplicationFactory.LoginAsync(Client, SuperAdminEmail, SuperAdminPassword, Host);

    protected async Task<string> CreateUserAndLoginAsync(string email, string password, string role)
    {
        var parkingId = await GetBarcelonaParkingIdAsync();
        return await Factory.CreateUserAndGetTokenAsync(Client, email, password, role, parkingId, Host);
    }

    protected async Task<Guid> GetBarcelonaParkingIdAsync()
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var parking = await db.Parkings.FirstAsync(p => p.Slug == "barcelona");
        return parking.Id;
    }

    protected async Task<(Guid PlazaId, Guid PropietarioId)> CreatePlazaWithPropietarioAsync(
        string numeroPlaza, bool delegadaAGestor = false)
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var parkingId = await GetBarcelonaParkingIdAsync();

        var propEmail = $"propietario-{Guid.NewGuid():N}@test.com";
        var propUser = new ApplicationUser
        {
            UserName = propEmail, Email = propEmail, EmailConfirmed = true,
            FullName = "Test Propietario", ParkingId = parkingId
        };
        await userManager.CreateAsync(propUser, "Test123!");
        await userManager.AddToRoleAsync(propUser, "PROPIETARIO");

        var perfil = new PropietarioProfile(Guid.NewGuid())
        {
            ParkingId = parkingId,
            UserId = propUser.Id,
            NombreCompleto = "Test Propietario",
            Nif = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
            Telefono = "600000000",
            Email = propEmail
        };
        db.Propietarios.Add(perfil);

        var plaza = new PlazaParking(Guid.NewGuid())
        {
            ParkingId = parkingId,
            PropietarioId = perfil.Id,
            NumeroPlaza = numeroPlaza,
            Estado = EstadoPlaza.Disponible,
            DelegadaAGestor = delegadaAGestor
        };
        db.PlazasParking.Add(plaza);
        await db.SaveChangesAsync();

        return (plaza.Id, perfil.Id);
    }

    protected async Task<(Guid ContratoId, string InquilinoId)> CreateContratoAsync(
        Guid plazaId, string metodo = "EFECTIVO")
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var parkingId = await GetBarcelonaParkingIdAsync();

        var inqEmail = $"inquilino-{Guid.NewGuid():N}@test.com";
        var inqUser = new ApplicationUser
        {
            UserName = inqEmail, Email = inqEmail, EmailConfirmed = true,
            FullName = "Test Inquilino", ParkingId = parkingId
        };
        await userManager.CreateAsync(inqUser, "Test123!");
        await userManager.AddToRoleAsync(inqUser, "INQUILINO");

        var plaza = await db.PlazasParking.FindAsync(plazaId);
        plaza!.Estado = EstadoPlaza.Alquilada;

        var contrato = new ContratoAlquiler(Guid.NewGuid())
        {
            ParkingId = parkingId,
            PlazaId = plazaId,
            InquilinoId = inqUser.Id,
            FechaInicio = DateTime.UtcNow,
            PrecioMensual = 150m,
            Estado = EstadoContrato.Activo,
            MetodoPagoConfigurado = metodo
        };
        db.ContratosAlquiler.Add(contrato);
        await db.SaveChangesAsync();

        return (contrato.Id, inqUser.Id);
    }

    protected async Task<JsonElement> SendAsync(HttpRequestMessage req)
    {
        var resp = await Client.SendAsync(req);
        var content = await resp.Content.ReadAsStringAsync();
        return System.Text.Json.JsonSerializer.Deserialize<JsonElement>(content);
    }

    protected async Task<(System.Net.HttpStatusCode Status, JsonElement Body)> SendWithStatusAsync(HttpRequestMessage req)
    {
        var resp = await Client.SendAsync(req);
        var content = await resp.Content.ReadAsStringAsync();
        var body = string.IsNullOrWhiteSpace(content)
            ? default
            : System.Text.Json.JsonSerializer.Deserialize<JsonElement>(content);
        return (resp.StatusCode, body);
    }
}
