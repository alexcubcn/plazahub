using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using ParkingHub.Tests.Integration.Infrastructure;

namespace ParkingHub.Tests.Integration.Modules;

[Collection("Integration")]
public class IncidenciasTests(ParkingHubWebAppFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Propietario_Puede_Crear_Incidencia()
    {
        var token = await AuthHelper.GetPropietarioTokenAsync(_client);
        AuthHelper.SetBearerToken(_client, token);

        var response = await _client.PostAsJsonAsync("/api/v1/incidencias", new
        {
            titulo = "Test incidencia integración",
            descripcion = "Descripción de prueba para test de integración",
            categoria = "MANTENIMIENTO",
            urgencia = "NORMAL",
            zona = (string?)null
        });

        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.Created);

        var json = await response.Content.ReadAsStringAsync();
        var root = JsonDocument.Parse(json).RootElement;
        root.GetProperty("success").GetBoolean().Should().BeTrue();
        root.GetProperty("data").GetProperty("titulo").GetString().Should().Be("Test incidencia integración");
        root.GetProperty("data").GetProperty("estado").GetString().Should().Be("ABIERTA");

        _client.DefaultRequestHeaders.Authorization = null;
    }

    [Fact]
    public async Task Admin_Ve_Todas_Las_Incidencias_Del_Parking()
    {
        // Create an incidencia as propietario first
        var propietarioToken = await AuthHelper.GetPropietarioTokenAsync(_client);
        AuthHelper.SetBearerToken(_client, propietarioToken);

        await _client.PostAsJsonAsync("/api/v1/incidencias", new
        {
            titulo = "Incidencia para listar",
            descripcion = "Descripción para test de listado admin",
            categoria = "LIMPIEZA",
            urgencia = "BAJA",
            zona = (string?)null
        });

        _client.DefaultRequestHeaders.Authorization = null;

        // Admin lists all incidencias
        var adminToken = await AuthHelper.GetAdminTokenAsync(_client);
        AuthHelper.SetBearerToken(_client, adminToken);

        var listResp = await _client.GetAsync("/api/v1/incidencias");
        listResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var listJson = await listResp.Content.ReadAsStringAsync();
        var root = JsonDocument.Parse(listJson).RootElement;
        root.GetProperty("success").GetBoolean().Should().BeTrue();
        // data is a direct array (not paged), not {items: [...]}
        var data = root.GetProperty("data");
        data.GetArrayLength().Should().BeGreaterThan(0, "debería haber al menos una incidencia creada en este test");

        _client.DefaultRequestHeaders.Authorization = null;
    }

    [Fact]
    public async Task Inquilino_Solo_Ve_Sus_Propias_Incidencias()
    {
        // Create an incidencia as propietario
        var propietarioToken = await AuthHelper.GetPropietarioTokenAsync(_client);
        AuthHelper.SetBearerToken(_client, propietarioToken);

        await _client.PostAsJsonAsync("/api/v1/incidencias", new
        {
            titulo = "Incidencia de propietario (no debe ver inquilino)",
            descripcion = "Esta incidencia la crea el propietario",
            categoria = "MANTENIMIENTO",
            urgencia = "NORMAL",
            zona = (string?)null
        });

        _client.DefaultRequestHeaders.Authorization = null;

        // Create an incidencia as inquilino
        var inquilinoToken = await AuthHelper.GetInquilinoTokenAsync(_client);
        AuthHelper.SetBearerToken(_client, inquilinoToken);

        await _client.PostAsJsonAsync("/api/v1/incidencias", new
        {
            titulo = "Incidencia del inquilino",
            descripcion = "Esta incidencia la crea el inquilino",
            categoria = "RUIDO",
            urgencia = "ALTA",
            zona = (string?)null
        });

        // List incidencias as inquilino
        var listResp = await _client.GetAsync("/api/v1/incidencias");
        listResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var listJson = await listResp.Content.ReadAsStringAsync();
        var root = JsonDocument.Parse(listJson).RootElement;
        // data is a direct array
        var items = root.GetProperty("data");

        // Inquilino should only see their own incidencias — not the propietario's
        foreach (var item in items.EnumerateArray())
        {
            item.GetProperty("titulo").GetString()
                .Should().NotBe("Incidencia de propietario (no debe ver inquilino)");
        }

        _client.DefaultRequestHeaders.Authorization = null;
    }
}
