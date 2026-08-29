using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ParkingHub.Domain.Community;
using ParkingHub.IntegrationTests.Infrastructure;
using ParkingHub.Infrastructure.Persistence;

namespace ParkingHub.IntegrationTests.Community;

[Collection("Integration")]
public class GastosTests(ParkingHubWebApplicationFactory factory)
    : IntegrationTestBase(factory)
{
    // ─── Helpers ──────────────────────────────────────────────────────────────

    private async Task<(Guid CategoriaId, string Token)> CreateCategoriaAndGetTokenAsync()
    {
        var adminToken = await CreateUserAndLoginAsync(
            $"admin-gastos-{Guid.NewGuid():N}@test.com", "Admin123!", "ADMIN");

        var body = new { nombre = $"Cat-{Guid.NewGuid():N}"[..20], descripcion = "Test cat" };
        var (status, resp) = await SendWithStatusAsync(
            Req(HttpMethod.Post, "/api/v1/comunidad/gastos/categorias", body, adminToken));

        Assert.Equal(HttpStatusCode.Created, status);
        var id = Guid.Parse(resp.GetProperty("data").GetProperty("id").GetString()!);
        return (id, adminToken);
    }

    // 8.1 ─ POST /categorias crea correctamente (ADMIN)
    [Fact]
    public async Task PostCategoria_Admin_ReturnsCreated()
    {
        var token = await CreateUserAndLoginAsync(
            $"admin-cat-{Guid.NewGuid():N}@test.com", "Admin123!", "ADMIN");

        var (status, resp) = await SendWithStatusAsync(
            Req(HttpMethod.Post, "/api/v1/comunidad/gastos/categorias",
                new { nombre = $"Cat-{Guid.NewGuid():N}"[..20] }, token));

        Assert.Equal(HttpStatusCode.Created, status);
        Assert.True(resp.GetProperty("data").GetProperty("activa").GetBoolean());
    }

    // 8.2 ─ Nombre duplicado en el mismo parking → 422
    [Fact]
    public async Task PostCategoria_DuplicateNombre_Returns422()
    {
        var (catId, token) = await CreateCategoriaAndGetTokenAsync();

        var parkingId = await GetBarcelonaParkingIdAsync();
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var cat = await db.CategoriasGasto.FindAsync(catId);

        var (status, _) = await SendWithStatusAsync(
            Req(HttpMethod.Post, "/api/v1/comunidad/gastos/categorias",
                new { nombre = cat!.Nombre }, token));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, status);
    }

    // 8.3 ─ POST /gastos registra gasto con categoría válida
    [Fact]
    public async Task PostGasto_ValidCategoria_ReturnsCreated()
    {
        var (categoriaId, token) = await CreateCategoriaAndGetTokenAsync();

        var (status, resp) = await SendWithStatusAsync(
            Req(HttpMethod.Post, "/api/v1/comunidad/gastos",
                new
                {
                    categoriaId,
                    importe = 150.50m,
                    fecha = DateTime.UtcNow.ToString("O"),
                    descripcion = "Mantenimiento ascensor",
                    esRecurrente = false,
                }, token));

        Assert.Equal(HttpStatusCode.Created, status);
        Assert.Equal(150.50m, resp.GetProperty("data").GetProperty("importe").GetDecimal());
    }

    // 8.4 ─ DELETE por GESTOR que no es autor → 403
    [Fact]
    public async Task DeleteGasto_GestorNotAuthor_Returns403()
    {
        var (categoriaId, adminToken) = await CreateCategoriaAndGetTokenAsync();

        // Admin crea el gasto
        var (createStatus, createResp) = await SendWithStatusAsync(
            Req(HttpMethod.Post, "/api/v1/comunidad/gastos",
                new
                {
                    categoriaId,
                    importe = 50m,
                    fecha = DateTime.UtcNow.ToString("O"),
                    descripcion = "Gasto admin",
                    esRecurrente = false,
                }, adminToken));
        Assert.Equal(HttpStatusCode.Created, createStatus);
        var gastoId = createResp.GetProperty("data").GetProperty("id").GetString()!;

        // Gestor intenta eliminarlo
        var gestorToken = await CreateUserAndLoginAsync(
            $"gestor-{Guid.NewGuid():N}@test.com", "Gestor123!", "GESTOR");

        var (status, _) = await SendWithStatusAsync(
            Req(HttpMethod.Delete, $"/api/v1/comunidad/gastos/{gastoId}", token: gestorToken));

        Assert.Equal(HttpStatusCode.Forbidden, status);
    }

    // 8.5 ─ GET /resumen devuelve totales agrupados
    [Fact]
    public async Task GetResumen_WithGastos_ReturnsTotals()
    {
        var (categoriaId, token) = await CreateCategoriaAndGetTokenAsync();

        // Crear dos gastos en la misma categoría
        foreach (var importe in new[] { 100m, 200m })
        {
            await SendWithStatusAsync(Req(HttpMethod.Post, "/api/v1/comunidad/gastos",
                new { categoriaId, importe, fecha = DateTime.UtcNow.ToString("O"), descripcion = "Test", esRecurrente = false },
                token));
        }

        var (status, resp) = await SendWithStatusAsync(
            Req(HttpMethod.Get, "/api/v1/comunidad/gastos/resumen", token: token));

        Assert.Equal(HttpStatusCode.OK, status);
        var total = resp.GetProperty("data").GetProperty("totalGastos").GetDecimal();
        Assert.True(total >= 300m);
    }

    // 8.6 ─ GET /reporting/financiero incluye totalGastosMesActual y saldoFondoMesActual
    [Fact]
    public async Task GetFinanciero_IncludesGastosKpis()
    {
        var token = await LoginSuperAdminAsync();
        var (status, resp) = await SendWithStatusAsync(
            Req(HttpMethod.Get, "/api/v1/reporting/financiero", token: token));

        Assert.Equal(HttpStatusCode.OK, status);
        var data = resp.GetProperty("data");
        Assert.True(data.TryGetProperty("totalGastosMesActual", out _));
        Assert.True(data.TryGetProperty("saldoFondoMesActual", out _));
    }
}
