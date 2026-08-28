using System.Net;
using System.Text.Json;
using ParkingHub.IntegrationTests.Infrastructure;

namespace ParkingHub.IntegrationTests.Reporting;

[Collection("Integration")]
public class ReportingTests(ParkingHubWebApplicationFactory factory)
    : IntegrationTestBase(factory)
{
    private const string ExcelContentType =
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    // -------------------------------------------------------------------------
    // GET /reporting/financiero
    // -------------------------------------------------------------------------

    [Fact]
    public async Task GetFinanciero_Admin_Returns200ConEstructuraCorrecta()
    {
        var token = await LoginSuperAdminAsync();
        var (status, body) = await SendWithStatusAsync(
            Req(HttpMethod.Get, "/api/v1/reporting/financiero", token: token));

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.True(body.GetProperty("success").GetBoolean());

        var data = body.GetProperty("data");
        Assert.True(data.TryGetProperty("ingresosAlquilerMesActual", out _));
        Assert.True(data.TryGetProperty("cuotasRecaudadasMesActual", out _));
        Assert.True(data.TryGetProperty("totalMorosos", out _));
        Assert.True(data.TryGetProperty("importeMorosos", out _));
        Assert.True(data.TryGetProperty("contratosActivos", out _));
        Assert.True(data.TryGetProperty("pagosComunidadPendientes", out _));
        Assert.True(data.TryGetProperty("pagosComunidadPagados", out _));
        Assert.True(data.TryGetProperty("pagosComunidadMorosos", out _));
    }

    // -------------------------------------------------------------------------
    // GET /reporting/turnos/resumen
    // -------------------------------------------------------------------------

    [Fact]
    public async Task GetUltimosTurnos_Admin_Returns200ConArray()
    {
        var token = await LoginSuperAdminAsync();
        var (status, body) = await SendWithStatusAsync(
            Req(HttpMethod.Get, "/api/v1/reporting/turnos/resumen", token: token));

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.True(body.GetProperty("success").GetBoolean());
        // Devuelve un array (puede estar vacío si no hay turnos cerrados en seed)
        var data = body.GetProperty("data");
        Assert.Equal(JsonValueKind.Array, data.ValueKind);
    }

    [Fact]
    public async Task GetFinanciero_PropietarioRole_Returns403()
    {
        var (_, propToken) = await CreatePlazaWithPropietarioAsync(
            Guid.NewGuid().ToString("N")[..6]);
        var token = await ParkingHubWebApplicationFactory.LoginAsync(
            Client, "superadmin@parkinghub.com", "SuperAdmin123!", Host);

        // Usar token de propietario (creamos uno manualmente)
        var propEmail = $"prop-report-{Guid.NewGuid():N}@test.com";
        var parkingId = await GetBarcelonaParkingIdAsync();
        var propToken2 = await Factory.CreateUserAndGetTokenAsync(
            Client, propEmail, "Test123!", "PROPIETARIO", parkingId, Host);

        var (status, _) = await SendWithStatusAsync(
            Req(HttpMethod.Get, "/api/v1/reporting/financiero", token: propToken2));

        Assert.Equal(HttpStatusCode.Forbidden, status);
    }

    // -------------------------------------------------------------------------
    // GET /reporting/ocupacion
    // -------------------------------------------------------------------------

    [Fact]
    public async Task GetOcupacion_Admin_Returns200ConConteosCorrectos()
    {
        var token = await LoginSuperAdminAsync();
        var (status, body) = await SendWithStatusAsync(
            Req(HttpMethod.Get, "/api/v1/reporting/ocupacion", token: token));

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.True(body.GetProperty("success").GetBoolean());

        var data = body.GetProperty("data");
        var total = data.GetProperty("total").GetInt32();
        var disponibles = data.GetProperty("disponibles").GetInt32();
        var alquiladas = data.GetProperty("alquiladas").GetInt32();
        var enVenta = data.GetProperty("enVenta").GetInt32();
        var usoPropio = data.GetProperty("usoPropio").GetInt32();
        var mantenimiento = data.GetProperty("mantenimiento").GetInt32();

        Assert.Equal(total, disponibles + alquiladas + enVenta + usoPropio + mantenimiento);
        Assert.True(data.TryGetProperty("porcentajeOcupacion", out _));
    }

    // -------------------------------------------------------------------------
    // GET /reporting/series
    // -------------------------------------------------------------------------

    [Fact]
    public async Task GetSeries_IngresosAlquiler_Returns3Puntos()
    {
        var token = await LoginSuperAdminAsync();
        var (status, body) = await SendWithStatusAsync(
            Req(HttpMethod.Get, "/api/v1/reporting/series?tipo=INGRESOS_ALQUILER&meses=3", token: token));

        Assert.Equal(HttpStatusCode.OK, status);
        var puntos = body.GetProperty("data").GetProperty("puntos");
        Assert.Equal(3, puntos.GetArrayLength());
    }

    [Fact]
    public async Task GetSeries_TipoInvalido_Returns422()
    {
        var token = await LoginSuperAdminAsync();
        var (status, _) = await SendWithStatusAsync(
            Req(HttpMethod.Get, "/api/v1/reporting/series?tipo=INVENTADO&meses=3", token: token));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, status);
    }

    [Fact]
    public async Task GetSeries_CuotasRecaudadas_Returns200()
    {
        var token = await LoginSuperAdminAsync();
        var (status, body) = await SendWithStatusAsync(
            Req(HttpMethod.Get, "/api/v1/reporting/series?tipo=CUOTAS_RECAUDADAS&meses=6", token: token));

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal(6, body.GetProperty("data").GetProperty("puntos").GetArrayLength());
    }

    // -------------------------------------------------------------------------
    // Exports Excel
    // -------------------------------------------------------------------------

    [Fact]
    public async Task ExportMorosos_Returns200ConContentTypeExcel()
    {
        var token = await LoginSuperAdminAsync();
        var req = Req(HttpMethod.Get, "/api/v1/reporting/morosos/export", token: token);
        var resp = await Client.SendAsync(req);

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        Assert.Equal(ExcelContentType, resp.Content.Headers.ContentType?.MediaType);
        Assert.NotNull(resp.Content.Headers.ContentDisposition?.FileName);
        Assert.Contains(".xlsx", resp.Content.Headers.ContentDisposition?.FileName ?? "");

        var bytes = await resp.Content.ReadAsByteArrayAsync();
        Assert.True(bytes.Length > 0);
    }

    [Fact]
    public async Task ExportPagosAlquiler_Returns200ConExcelValido()
    {
        var token = await LoginSuperAdminAsync();
        var req = Req(HttpMethod.Get, "/api/v1/reporting/pagos-alquiler/export?mes=2026-08", token: token);
        var resp = await Client.SendAsync(req);

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        Assert.Equal(ExcelContentType, resp.Content.Headers.ContentType?.MediaType);

        var bytes = await resp.Content.ReadAsByteArrayAsync();
        Assert.True(bytes.Length > 0);
    }

    [Fact]
    public async Task ExportTurnos_Returns200ConExcelValido()
    {
        var token = await LoginSuperAdminAsync();
        var req = Req(HttpMethod.Get, "/api/v1/reporting/turnos/export", token: token);
        var resp = await Client.SendAsync(req);

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        Assert.Equal(ExcelContentType, resp.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task ExportCuotas_Returns200ConExcelValido()
    {
        var token = await LoginSuperAdminAsync();
        var req = Req(HttpMethod.Get, "/api/v1/reporting/cuotas/export", token: token);
        var resp = await Client.SendAsync(req);

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        Assert.Equal(ExcelContentType, resp.Content.Headers.ContentType?.MediaType);
    }
}
