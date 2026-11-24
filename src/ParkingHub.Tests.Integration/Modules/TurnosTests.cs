using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using ParkingHub.Tests.Integration.Infrastructure;

namespace ParkingHub.Tests.Integration.Modules;

[Collection("Integration")]
public class TurnosTests(ParkingHubWebAppFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    private async Task CloseActiveTurnoIfExistsAsync()
    {
        var activoResp = await _client.GetAsync("/api/v1/turnos/activo");
        if (!activoResp.IsSuccessStatusCode) return;

        var activoJson = await activoResp.Content.ReadAsStringAsync();
        var activoRoot = JsonDocument.Parse(activoJson).RootElement;
        var data = activoRoot.GetProperty("data");
        if (data.ValueKind == JsonValueKind.Null) return;

        var activoId = data.GetProperty("id").GetGuid();
        await _client.PatchAsJsonAsync($"/api/v1/turnos/{activoId}/cierre",
            new { efectivoCobrado = 0m, efectivoEntregadoPropietarios = 0m, notasCierre = "cleanup" });
    }

    [Fact]
    public async Task Gestor_Puede_Abrir_Turno()
    {
        var token = await AuthHelper.GetGestorTokenAsync(_client);
        AuthHelper.SetBearerToken(_client, token);

        // Close any existing active turno from previous test
        await CloseActiveTurnoIfExistsAsync();

        var response = await _client.PostAsJsonAsync("/api/v1/turnos", new { });

        response.StatusCode.Should().BeOneOf(
            new[] { HttpStatusCode.OK, HttpStatusCode.Created },
            because: await response.Content.ReadAsStringAsync());

        var json = await response.Content.ReadAsStringAsync();
        var root = JsonDocument.Parse(json).RootElement;
        root.GetProperty("success").GetBoolean().Should().BeTrue();
        root.GetProperty("data").GetProperty("estado").GetString().Should().Be("ACTIVO");

        // Cleanup: close the turno we just opened
        await CloseActiveTurnoIfExistsAsync();

        _client.DefaultRequestHeaders.Authorization = null;
    }

    [Fact]
    public async Task Gestor_No_Puede_Abrir_Dos_Turnos_Simultaneos()
    {
        var token = await AuthHelper.GetGestorTokenAsync(_client);
        AuthHelper.SetBearerToken(_client, token);

        // Ensure clean state
        await CloseActiveTurnoIfExistsAsync();

        // Open first turno
        var first = await _client.PostAsJsonAsync("/api/v1/turnos", new { });
        first.IsSuccessStatusCode.Should().BeTrue(
            $"primera apertura debería ser exitosa, body: {await first.Content.ReadAsStringAsync()}");

        try
        {
            // Try to open a second turno while first is active
            // API returns 422 UnprocessableEntity (not 409) for duplicate active turno
            var second = await _client.PostAsJsonAsync("/api/v1/turnos", new { });
            second.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity,
                $"body: {await second.Content.ReadAsStringAsync()}");
        }
        finally
        {
            // Cleanup: close the opened turno
            await CloseActiveTurnoIfExistsAsync();
            _client.DefaultRequestHeaders.Authorization = null;
        }
    }

    [Fact]
    public async Task Gestor_Puede_Cerrar_Turno_Con_Cuadre_De_Caja()
    {
        var token = await AuthHelper.GetGestorTokenAsync(_client);
        AuthHelper.SetBearerToken(_client, token);

        // Ensure clean state
        await CloseActiveTurnoIfExistsAsync();

        // Open turno
        var openResp = await _client.PostAsJsonAsync("/api/v1/turnos", new { });
        openResp.IsSuccessStatusCode.Should().BeTrue(
            $"apertura de turno debe ser exitosa, body: {await openResp.Content.ReadAsStringAsync()}");
        var openJson = await openResp.Content.ReadAsStringAsync();
        var turnoId = JsonDocument.Parse(openJson).RootElement.GetProperty("data").GetProperty("id").GetGuid();

        // Close turno with cuadre
        var closeResp = await _client.PatchAsJsonAsync($"/api/v1/turnos/{turnoId}/cierre",
            new { efectivoCobrado = 350.0m, efectivoEntregadoPropietarios = 200.0m, notasCierre = "Test cierre" });

        closeResp.StatusCode.Should().Be(HttpStatusCode.OK,
            $"body: {await closeResp.Content.ReadAsStringAsync()}");

        var closeJson = await closeResp.Content.ReadAsStringAsync();
        var closeRoot = JsonDocument.Parse(closeJson).RootElement;
        closeRoot.GetProperty("success").GetBoolean().Should().BeTrue();
        var data = closeRoot.GetProperty("data");
        data.GetProperty("estado").GetString().Should().Be("CERRADO");
        data.GetProperty("efectivoCobrado").GetDecimal().Should().Be(350.0m);
        data.GetProperty("efectivoEntregadoPropietarios").GetDecimal().Should().Be(200.0m);
        data.GetProperty("efectivoEnCajaCierre").GetDecimal().Should().Be(150.0m);

        _client.DefaultRequestHeaders.Authorization = null;
    }

    [Fact]
    public async Task Inquilino_No_Puede_Abrir_Turno()
    {
        var token = await AuthHelper.GetInquilinoTokenAsync(_client);
        AuthHelper.SetBearerToken(_client, token);

        var response = await _client.PostAsJsonAsync("/api/v1/turnos", new { });

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden,
            $"body: {await response.Content.ReadAsStringAsync()}");

        _client.DefaultRequestHeaders.Authorization = null;
    }
}
