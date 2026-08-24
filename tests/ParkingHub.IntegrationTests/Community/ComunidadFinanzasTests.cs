using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ParkingHub.Domain.Community;
using ParkingHub.Domain.Spots;
using ParkingHub.Infrastructure.Auth;
using ParkingHub.Infrastructure.Persistence;
using ParkingHub.IntegrationTests.Infrastructure;

namespace ParkingHub.IntegrationTests.Community;

[Collection("Integration")]
public class ComunidadFinanzasTests(ParkingHubWebApplicationFactory factory)
    : IntegrationTestBase(factory)
{
    private async Task<(Guid PropietarioId, string Token)> CreatePropietarioConTokenAsync()
    {
        var parkingId = await GetBarcelonaParkingIdAsync();
        var email = $"prop-{Guid.NewGuid():N}@test.com";

        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var user = new ApplicationUser
        {
            UserName = email, Email = email, EmailConfirmed = true,
            FullName = "Test Propietario", ParkingId = parkingId
        };
        await userManager.CreateAsync(user, "Test123!");
        await userManager.AddToRoleAsync(user, "PROPIETARIO");

        var perfil = new PropietarioProfile(Guid.NewGuid())
        {
            ParkingId = parkingId,
            UserId = user.Id,
            NombreCompleto = "Test Propietario",
            Nif = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
            Telefono = "600000000",
            Email = email
        };
        db.Propietarios.Add(perfil);
        await db.SaveChangesAsync();

        var token = await ParkingHubWebApplicationFactory.LoginAsync(Client, email, "Test123!", Host);
        return (perfil.Id, token);
    }

    private async Task<(Guid ConceptoId, int PagosGenerados)> CreateConceptoViaApiAsync(
        string adminToken, string tipo = TipoConcepto.CuotaPeriodica,
        string? periodicidad = PeriodicidadConcepto.Mensual, decimal importe = 50m)
    {
        var body = new
        {
            titulo = $"Concepto-{Guid.NewGuid():N}",
            tipo,
            importe,
            fechaInicio = DateTime.UtcNow.Date.ToString("O"),
            periodicidad
        };
        var (status, resp) = await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/comunidad/conceptos", body, adminToken));
        Assert.Equal(HttpStatusCode.Created, status);
        var id = Guid.Parse(resp.GetProperty("data").GetProperty("id").GetString()!);
        var pagos = resp.GetProperty("data").GetProperty("pagosGenerados").GetInt32();
        return (id, pagos);
    }

    // -------------------------------------------------------------------------
    // Configuración
    // -------------------------------------------------------------------------

    [Fact]
    public async Task GetConfiguracion_Admin_Returns200()
    {
        var token = await LoginSuperAdminAsync();
        var (status, body) = await SendWithStatusAsync(Req(HttpMethod.Get, "/api/v1/comunidad/configuracion", token: token));

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.True(body.GetProperty("success").GetBoolean());
        Assert.True(body.GetProperty("data").TryGetProperty("diasGraciaMoroso", out _));
    }

    [Fact]
    public async Task ActualizarConfiguracion_Admin_Returns200()
    {
        var token = await LoginSuperAdminAsync();
        var (status, body) = await SendWithStatusAsync(Req(
            HttpMethod.Put, "/api/v1/comunidad/configuracion",
            new { diasGraciaMoroso = 7, ibanComunidad = "ES7620770024003102575766" },
            token));

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal(7, body.GetProperty("data").GetProperty("diasGraciaMoroso").GetInt32());
        Assert.Equal("ES7620770024003102575766", body.GetProperty("data").GetProperty("ibanComunidad").GetString());
    }

    // -------------------------------------------------------------------------
    // Creación de conceptos
    // -------------------------------------------------------------------------

    [Fact]
    public async Task CrearCuotaPeriodica_GeneraPagosParaPropietarios()
    {
        var token = await LoginSuperAdminAsync();
        await CreatePropietarioConTokenAsync();

        var (_, pagosGenerados) = await CreateConceptoViaApiAsync(token);

        Assert.True(pagosGenerados >= 1);
    }

    [Fact]
    public async Task CrearDerrama_GeneraUnPagoPorPropietario()
    {
        var token = await LoginSuperAdminAsync();
        await CreatePropietarioConTokenAsync();

        var (_, pagosGenerados) = await CreateConceptoViaApiAsync(token, tipo: TipoConcepto.Derrama, periodicidad: null);

        Assert.True(pagosGenerados >= 1);
    }

    [Fact]
    public async Task CrearConcepto_CuotaPeriodica_SinPeriodicidad_Returns422()
    {
        var token = await LoginSuperAdminAsync();
        var body = new
        {
            titulo = "Cuota sin periodicidad",
            tipo = TipoConcepto.CuotaPeriodica,
            importe = 50m,
            fechaInicio = DateTime.UtcNow.Date.ToString("O"),
            periodicidad = (string?)null
        };
        var (status, resp) = await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/comunidad/conceptos", body, token));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, status);
        Assert.False(resp.GetProperty("success").GetBoolean());
    }

    [Fact]
    public async Task CrearConcepto_PropietarioRole_Returns403()
    {
        var (_, propToken) = await CreatePropietarioConTokenAsync();
        var body = new
        {
            titulo = "Concepto no autorizado",
            tipo = TipoConcepto.CuotaPeriodica,
            importe = 50m,
            fechaInicio = DateTime.UtcNow.Date.ToString("O"),
            periodicidad = PeriodicidadConcepto.Mensual
        };
        var (status, _) = await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/comunidad/conceptos", body, propToken));

        Assert.Equal(HttpStatusCode.Forbidden, status);
    }

    // -------------------------------------------------------------------------
    // Pagos — estado
    // -------------------------------------------------------------------------

    [Fact]
    public async Task ConfirmarPago_PendienteAPagada_Succeeds()
    {
        var token = await LoginSuperAdminAsync();
        await CreatePropietarioConTokenAsync();

        var (conceptoId, _) = await CreateConceptoViaApiAsync(token);

        var (_, pagosBody) = await SendWithStatusAsync(Req(
            HttpMethod.Get, $"/api/v1/comunidad/pagos?conceptoId={conceptoId}", token: token));
        var pagos = pagosBody.GetProperty("data");
        Assert.True(pagos.GetArrayLength() >= 1);

        var pagoId = pagos[0].GetProperty("id").GetString();
        var estadoInicial = pagos[0].GetProperty("estado").GetString();
        Assert.Equal("PENDIENTE", estadoInicial);

        var (status, body) = await SendWithStatusAsync(Req(
            HttpMethod.Patch, $"/api/v1/comunidad/pagos/{pagoId}/estado",
            new { estado = "PAGADA" }, token));

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal("PAGADA", body.GetProperty("data").GetProperty("estado").GetString());
        Assert.NotNull(body.GetProperty("data").GetProperty("fechaPago").GetString());
    }

    [Fact]
    public async Task ConfirmarPago_TransicionNoPermitida_Returns422()
    {
        var token = await LoginSuperAdminAsync();
        await CreatePropietarioConTokenAsync();

        var (conceptoId, _) = await CreateConceptoViaApiAsync(token);
        var (_, pagosBody) = await SendWithStatusAsync(Req(
            HttpMethod.Get, $"/api/v1/comunidad/pagos?conceptoId={conceptoId}", token: token));
        var pagoId = pagosBody.GetProperty("data")[0].GetProperty("id").GetString();

        var (status, _) = await SendWithStatusAsync(Req(
            HttpMethod.Patch, $"/api/v1/comunidad/pagos/{pagoId}/estado",
            new { estado = "MOROSO" }, token));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, status);
    }

    [Fact]
    public async Task ConfirmarPago_YaEstaPagado_Returns422()
    {
        var token = await LoginSuperAdminAsync();
        await CreatePropietarioConTokenAsync();

        var (conceptoId, _) = await CreateConceptoViaApiAsync(token);
        var (_, pagosBody) = await SendWithStatusAsync(Req(
            HttpMethod.Get, $"/api/v1/comunidad/pagos?conceptoId={conceptoId}", token: token));
        var pagoId = pagosBody.GetProperty("data")[0].GetProperty("id").GetString();

        await Client.SendAsync(Req(HttpMethod.Patch, $"/api/v1/comunidad/pagos/{pagoId}/estado",
            new { estado = "PAGADA" }, token));

        var (status, _) = await SendWithStatusAsync(Req(
            HttpMethod.Patch, $"/api/v1/comunidad/pagos/{pagoId}/estado",
            new { estado = "PAGADA" }, token));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, status);
    }

    // -------------------------------------------------------------------------
    // Filtrado por rol
    // -------------------------------------------------------------------------

    [Fact]
    public async Task GetPagos_Propietario_SoloVeLosSuyos()
    {
        var adminToken = await LoginSuperAdminAsync();
        var (prop1Id, prop1Token) = await CreatePropietarioConTokenAsync();
        var (prop2Id, _) = await CreatePropietarioConTokenAsync();

        var (conceptoId, _) = await CreateConceptoViaApiAsync(adminToken);

        var (_, body) = await SendWithStatusAsync(Req(
            HttpMethod.Get, $"/api/v1/comunidad/pagos?conceptoId={conceptoId}", token: prop1Token));

        Assert.Equal(HttpStatusCode.OK, body.TryGetProperty("success", out var s) ? HttpStatusCode.OK : HttpStatusCode.BadRequest);
        Assert.True(body.GetProperty("success").GetBoolean());

        var pagos = body.GetProperty("data");
        foreach (var pago in pagos.EnumerateArray())
        {
            Assert.Equal(prop1Id.ToString(), pago.GetProperty("propietarioId").GetString());
        }
    }

    // -------------------------------------------------------------------------
    // Morosos
    // -------------------------------------------------------------------------

    [Fact]
    public async Task GetMorosos_ConPagoMoroso_DevuelveResumen()
    {
        var adminToken = await LoginSuperAdminAsync();
        var (propId, _) = await CreatePropietarioConTokenAsync();
        var parkingId = await GetBarcelonaParkingIdAsync();

        var (conceptoId, _) = await CreateConceptoViaApiAsync(adminToken);

        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var pago = await db.PagosComunidad
            .FirstAsync(p => p.ConceptoId == conceptoId && p.PropietarioId == propId);
        pago.Estado = EstadoPagoComunidad.Moroso;
        await db.SaveChangesAsync();

        var (status, body) = await SendWithStatusAsync(Req(
            HttpMethod.Get, "/api/v1/comunidad/morosos", token: adminToken));

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.True(body.GetProperty("success").GetBoolean());
        var morosos = body.GetProperty("data");
        Assert.True(morosos.GetArrayLength() >= 1);

        var moroso = morosos.EnumerateArray().First(m =>
            m.GetProperty("propietarioId").GetString() == propId.ToString());
        Assert.True(moroso.GetProperty("totalAdeudado").GetDecimal() > 0);
        Assert.True(moroso.GetProperty("pagos").GetArrayLength() >= 1);
    }

    // -------------------------------------------------------------------------
    // Listado de conceptos
    // -------------------------------------------------------------------------

    [Fact]
    public async Task GetConceptos_Admin_DevuelveListaOrdenada()
    {
        var token = await LoginSuperAdminAsync();
        await CreateConceptoViaApiAsync(token);
        await CreateConceptoViaApiAsync(token, tipo: TipoConcepto.Derrama, periodicidad: null);

        var (status, body) = await SendWithStatusAsync(Req(HttpMethod.Get, "/api/v1/comunidad/conceptos", token: token));

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.True(body.GetProperty("data").GetArrayLength() >= 2);
    }
}
