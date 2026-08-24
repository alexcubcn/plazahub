using Microsoft.Extensions.DependencyInjection;
using ParkingHub.IntegrationTests.Infrastructure;
using System.Net;
using System.Net.Http.Headers;

namespace ParkingHub.IntegrationTests.Payments;

[Collection("Integration")]
public class PagosAlquilerTests(ParkingHubWebApplicationFactory factory)
    : IntegrationTestBase(factory)
{
    // -------------------------------------------------------------------------
    // POST /pagos — creación
    // -------------------------------------------------------------------------

    [Fact]
    public async Task CreatePago_InheritsMetodoFromContrato()
    {
        var token = await LoginSuperAdminAsync();
        var (plazaId, _) = await CreatePlazaWithPropietarioAsync(Guid.NewGuid().ToString("N")[..8]);
        var (contratoId, _) = await CreateContratoAsync(plazaId, "BIZUM_PARKING");

        var (status, body) = await SendWithStatusAsync(Req(
            HttpMethod.Post, "/api/v1/pagos",
            new { contratoId, periodo = "2026-01" },
            token));

        Assert.Equal(HttpStatusCode.Created, status);
        Assert.Equal("BIZUM_PARKING", body.GetProperty("data").GetProperty("metodo").GetString());
        Assert.Equal("PENDIENTE", body.GetProperty("data").GetProperty("estado").GetString());
    }

    [Fact]
    public async Task CreatePago_DuplicatePeriodo_Returns422()
    {
        var token = await LoginSuperAdminAsync();
        var (plazaId, _) = await CreatePlazaWithPropietarioAsync(Guid.NewGuid().ToString("N")[..8]);
        var (contratoId, _) = await CreateContratoAsync(plazaId);

        await Client.SendAsync(Req(HttpMethod.Post, "/api/v1/pagos",
            new { contratoId, periodo = "2026-02" }, token));

        var (status, body) = await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/pagos",
            new { contratoId, periodo = "2026-02" }, token));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, status);
        Assert.False(body.GetProperty("success").GetBoolean());
    }

    [Fact]
    public async Task CreatePago_ContratoFinalizado_Returns422()
    {
        var token = await LoginSuperAdminAsync();
        var (plazaId, _) = await CreatePlazaWithPropietarioAsync(Guid.NewGuid().ToString("N")[..8]);
        var (contratoId, _) = await CreateContratoAsync(plazaId);

        // Finalizar el contrato
        await Client.SendAsync(Req(HttpMethod.Patch, $"/api/v1/contratos/{contratoId}/estado",
            new { estado = "FINALIZADO" }, token));

        var (status, _) = await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/pagos",
            new { contratoId, periodo = "2026-03" }, token));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, status);
    }

    // -------------------------------------------------------------------------
    // PATCH /pagos/{id}/estado — flujo EFECTIVO
    // -------------------------------------------------------------------------

    [Fact]
    public async Task EstadoEfectivo_FullFlow_Succeeds()
    {
        var token = await LoginSuperAdminAsync();
        var (plazaId, _) = await CreatePlazaWithPropietarioAsync(Guid.NewGuid().ToString("N")[..8]);
        var (contratoId, _) = await CreateContratoAsync(plazaId, "EFECTIVO");

        var (_, pagoBody) = await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/pagos",
            new { contratoId, periodo = "2026-04" }, token));
        var pagoId = pagoBody.GetProperty("data").GetProperty("id").GetString();

        // PENDIENTE → EN_GARITA
        var (s1, b1) = await SendWithStatusAsync(Req(HttpMethod.Patch,
            $"/api/v1/pagos/{pagoId}/estado", new { estado = "EN_GARITA" }, token));
        Assert.Equal(HttpStatusCode.OK, s1);
        Assert.Equal("EN_GARITA", b1.GetProperty("data").GetProperty("estado").GetString());

        // EN_GARITA → ENTREGADO_PROPIETARIO
        var (s2, b2) = await SendWithStatusAsync(Req(HttpMethod.Patch,
            $"/api/v1/pagos/{pagoId}/estado", new { estado = "ENTREGADO_PROPIETARIO" }, token));
        Assert.Equal(HttpStatusCode.OK, s2);
        Assert.Equal("ENTREGADO_PROPIETARIO", b2.GetProperty("data").GetProperty("estado").GetString());
        Assert.NotEqual("null", b2.GetProperty("data").GetProperty("fechaPago").ToString());
    }

    [Fact]
    public async Task EstadoEfectivo_SkipState_Returns422()
    {
        var token = await LoginSuperAdminAsync();
        var (plazaId, _) = await CreatePlazaWithPropietarioAsync(Guid.NewGuid().ToString("N")[..8]);
        var (contratoId, _) = await CreateContratoAsync(plazaId, "EFECTIVO");

        var (_, pagoBody) = await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/pagos",
            new { contratoId, periodo = "2026-05" }, token));
        var pagoId = pagoBody.GetProperty("data").GetProperty("id").GetString();

        // Saltar EN_GARITA → directo a ENTREGADO_PROPIETARIO
        var (status, _) = await SendWithStatusAsync(Req(HttpMethod.Patch,
            $"/api/v1/pagos/{pagoId}/estado", new { estado = "ENTREGADO_PROPIETARIO" }, token));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, status);
    }

    // -------------------------------------------------------------------------
    // PATCH /pagos/{id}/estado — flujo BIZUM_PARKING
    // -------------------------------------------------------------------------

    [Fact]
    public async Task EstadoBizumParking_EnGarita_Returns422()
    {
        var token = await LoginSuperAdminAsync();
        var (plazaId, _) = await CreatePlazaWithPropietarioAsync(Guid.NewGuid().ToString("N")[..8]);
        var (contratoId, _) = await CreateContratoAsync(plazaId, "BIZUM_PARKING");

        var (_, pagoBody) = await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/pagos",
            new { contratoId, periodo = "2026-06" }, token));
        var pagoId = pagoBody.GetProperty("data").GetProperty("id").GetString();

        var (status, _) = await SendWithStatusAsync(Req(HttpMethod.Patch,
            $"/api/v1/pagos/{pagoId}/estado", new { estado = "EN_GARITA" }, token));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, status);
    }

    [Fact]
    public async Task EstadoBizumParking_InquilinoNotifica_AdminConfirma_Succeeds()
    {
        var adminToken = await LoginSuperAdminAsync();
        var (plazaId, _) = await CreatePlazaWithPropietarioAsync(Guid.NewGuid().ToString("N")[..8]);
        var (contratoId, inquilinoId) = await CreateContratoAsync(plazaId, "BIZUM_PARKING");

        var inqEmail = $"inq-{Guid.NewGuid():N}@test.com";
        var inqToken = await CreateUserAndLoginAsync(inqEmail, "Test123!", "INQUILINO");
        // Usar el inquilino real del contrato
        var inqContratoToken = await ParkingHubWebApplicationFactory.LoginAsync(
            Client,
            (await GetInquilinoEmailAsync(inquilinoId)),
            "Test123!",
            Host);

        await Client.SendAsync(Req(HttpMethod.Post, "/api/v1/pagos",
            new { contratoId, periodo = "2026-07" }, adminToken));

        var listReq = Req(HttpMethod.Get, $"/api/v1/pagos?contratoId={contratoId}&periodo=2026-07", token: adminToken);
        var (_, listBody) = await SendWithStatusAsync(listReq);
        var pagoId = listBody.GetProperty("data")[0].GetProperty("id").GetString();

        // Inquilino notifica
        var (s1, _) = await SendWithStatusAsync(Req(HttpMethod.Patch,
            $"/api/v1/pagos/{pagoId}/estado", new { estado = "NOTIFICADO_POR_INQUILINO" }, inqContratoToken));
        Assert.Equal(HttpStatusCode.OK, s1);

        // Admin confirma
        var (s2, b2) = await SendWithStatusAsync(Req(HttpMethod.Patch,
            $"/api/v1/pagos/{pagoId}/estado", new { estado = "CONFIRMADO" }, adminToken));
        Assert.Equal(HttpStatusCode.OK, s2);
        Assert.Equal("CONFIRMADO", b2.GetProperty("data").GetProperty("estado").GetString());
    }

    // -------------------------------------------------------------------------
    // PATCH /pagos/{id}/estado — flujo BIZUM_PROPIETARIO
    // -------------------------------------------------------------------------

    [Fact]
    public async Task EstadoBizumPropietario_GestorNoPuedeConfirmar_Returns403()
    {
        var adminToken = await LoginSuperAdminAsync();
        var (plazaId, _) = await CreatePlazaWithPropietarioAsync(
            Guid.NewGuid().ToString("N")[..8], delegadaAGestor: true);
        var (contratoId, inquilinoId) = await CreateContratoAsync(plazaId, "BIZUM_PROPIETARIO");

        await Client.SendAsync(Req(HttpMethod.Post, "/api/v1/pagos",
            new { contratoId, periodo = "2026-08" }, adminToken));

        var listReq = Req(HttpMethod.Get, $"/api/v1/pagos?contratoId={contratoId}&periodo=2026-08", token: adminToken);
        var (_, listBody) = await SendWithStatusAsync(listReq);
        var pagoId = listBody.GetProperty("data")[0].GetProperty("id").GetString();

        // Inquilino notifica
        var inqToken = await ParkingHubWebApplicationFactory.LoginAsync(
            Client, await GetInquilinoEmailAsync(inquilinoId), "Test123!", Host);
        await Client.SendAsync(Req(HttpMethod.Patch,
            $"/api/v1/pagos/{pagoId}/estado", new { estado = "NOTIFICADO_POR_INQUILINO" }, inqToken));

        // Gestor intenta confirmar → 403
        var gestorToken = await CreateUserAndLoginAsync($"gestor-{Guid.NewGuid():N}@test.com", "Test123!", "GESTOR");
        var (status, _) = await SendWithStatusAsync(Req(HttpMethod.Patch,
            $"/api/v1/pagos/{pagoId}/estado", new { estado = "CONFIRMADO" }, gestorToken));

        Assert.Equal(HttpStatusCode.Forbidden, status);
    }

    // -------------------------------------------------------------------------
    // GET /pagos/{id}/recibo — PDF
    // -------------------------------------------------------------------------

    [Fact]
    public async Task GetRecibo_PagoPendiente_Returns422()
    {
        var token = await LoginSuperAdminAsync();
        var (plazaId, _) = await CreatePlazaWithPropietarioAsync(Guid.NewGuid().ToString("N")[..8]);
        var (contratoId, _) = await CreateContratoAsync(plazaId);

        var (_, pagoBody) = await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/pagos",
            new { contratoId, periodo = "2026-09" }, token));
        var pagoId = pagoBody.GetProperty("data").GetProperty("id").GetString();

        var resp = await Client.SendAsync(Req(HttpMethod.Get, $"/api/v1/pagos/{pagoId}/recibo", token: token));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, resp.StatusCode);
    }

    [Fact]
    public async Task GetRecibo_PagoEntregado_ReturnsPdf()
    {
        var token = await LoginSuperAdminAsync();
        var (plazaId, _) = await CreatePlazaWithPropietarioAsync(Guid.NewGuid().ToString("N")[..8]);
        var (contratoId, _) = await CreateContratoAsync(plazaId, "EFECTIVO");

        var (_, pagoBody) = await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/pagos",
            new { contratoId, periodo = "2026-10" }, token));
        var pagoId = pagoBody.GetProperty("data").GetProperty("id").GetString();

        await Client.SendAsync(Req(HttpMethod.Patch, $"/api/v1/pagos/{pagoId}/estado",
            new { estado = "EN_GARITA" }, token));
        await Client.SendAsync(Req(HttpMethod.Patch, $"/api/v1/pagos/{pagoId}/estado",
            new { estado = "ENTREGADO_PROPIETARIO" }, token));

        var resp = await Client.SendAsync(Req(HttpMethod.Get, $"/api/v1/pagos/{pagoId}/recibo", token: token));
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        Assert.Equal("application/pdf", resp.Content.Headers.ContentType?.MediaType);
    }

    // -------------------------------------------------------------------------
    // GET /pagos — filtrado por rol
    // -------------------------------------------------------------------------

    [Fact]
    public async Task GetPagos_Inquilino_SoloVeSusPagos()
    {
        var adminToken = await LoginSuperAdminAsync();
        var (plazaId, _) = await CreatePlazaWithPropietarioAsync(Guid.NewGuid().ToString("N")[..8]);
        var (contratoId, inquilinoId) = await CreateContratoAsync(plazaId);

        await Client.SendAsync(Req(HttpMethod.Post, "/api/v1/pagos",
            new { contratoId, periodo = "2026-11" }, adminToken));

        var inqToken = await ParkingHubWebApplicationFactory.LoginAsync(
            Client, await GetInquilinoEmailAsync(inquilinoId), "Test123!", Host);

        var (status, body) = await SendWithStatusAsync(
            Req(HttpMethod.Get, "/api/v1/pagos", token: inqToken));

        Assert.Equal(HttpStatusCode.OK, status);
        var pagos = body.GetProperty("data");
        Assert.True(pagos.GetArrayLength() > 0);
        foreach (var pago in pagos.EnumerateArray())
            Assert.Equal(inquilinoId, pago.GetProperty("inquilinoId").GetString());
    }

    // -------------------------------------------------------------------------
    // PATCH /contratos/{id}/metodo-pago
    // -------------------------------------------------------------------------

    [Fact]
    public async Task UpdateMetodoPago_ContratoActivo_Succeeds()
    {
        var token = await LoginSuperAdminAsync();
        var (plazaId, _) = await CreatePlazaWithPropietarioAsync(Guid.NewGuid().ToString("N")[..8]);
        var (contratoId, _) = await CreateContratoAsync(plazaId, "EFECTIVO");

        var (status, body) = await SendWithStatusAsync(Req(HttpMethod.Patch,
            $"/api/v1/contratos/{contratoId}/metodo-pago",
            new { metodoPagoConfigurado = "BIZUM_PROPIETARIO" }, token));

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal("BIZUM_PROPIETARIO", body.GetProperty("data").GetProperty("metodoPagoConfigurado").GetString());
    }

    [Fact]
    public async Task UpdateMetodoPago_NuevoPagoHeredaNuevoMetodo()
    {
        var token = await LoginSuperAdminAsync();
        var (plazaId, _) = await CreatePlazaWithPropietarioAsync(Guid.NewGuid().ToString("N")[..8]);
        var (contratoId, _) = await CreateContratoAsync(plazaId, "EFECTIVO");

        // Cambiar método
        await Client.SendAsync(Req(HttpMethod.Patch,
            $"/api/v1/contratos/{contratoId}/metodo-pago",
            new { metodoPagoConfigurado = "BIZUM_PARKING" }, token));

        // Crear pago → debe heredar BIZUM_PARKING
        var (_, pagoBody) = await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/pagos",
            new { contratoId, periodo = "2026-12" }, token));

        Assert.Equal("BIZUM_PARKING", pagoBody.GetProperty("data").GetProperty("metodo").GetString());
    }

    // -------------------------------------------------------------------------
    // Helper
    // -------------------------------------------------------------------------

    private async Task<string> GetInquilinoEmailAsync(string userId)
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<ParkingHub.Infrastructure.Auth.ApplicationUser>>();
        var user = await db.FindByIdAsync(userId);
        return user!.Email!;
    }
}
