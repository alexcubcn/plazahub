using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingHub.Api.Models;
using ParkingHub.Application.Contracts;
using ParkingHub.Domain.Community;
using ParkingHub.Infrastructure.Auth;
using ParkingHub.Infrastructure.Persistence;
using ParkingHub.Infrastructure.Reporting;
using System.Security.Claims;

namespace ParkingHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/comunidad/gastos")]
[Authorize(Roles = "ADMIN,GESTOR,SUPER_ADMIN")]
public class GastosComunidadController(
    AppDbContext db,
    ICurrentParkingContext parkingContext,
    ExcelExportService excelService,
    UserManager<ApplicationUser> userManager) : ControllerBase
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private string UserRole => User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
    private bool EsAdmin => UserRole is "ADMIN" or "SUPER_ADMIN";

    private const string ExcelContentType =
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    // ─── Categorías ─────────────────────────────────────────────────────────

    // GET /comunidad/gastos/categorias [ADMIN, GESTOR]
    [HttpGet("categorias")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CategoriaGastoResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCategorias(CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var categorias = await db.CategoriasGasto
            .AsNoTracking()
            .Where(c => c.ParkingId == parkingId)
            .OrderBy(c => c.Nombre)
            .Select(c => new CategoriaGastoResponse(c.Id, c.Nombre, c.Descripcion, c.Activa, c.CreatedAt))
            .ToListAsync(ct);

        return Ok(ApiResponse<IEnumerable<CategoriaGastoResponse>>.Ok(categorias));
    }

    // POST /comunidad/gastos/categorias [ADMIN]
    [HttpPost("categorias")]
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [ProducesResponseType(typeof(ApiResponse<CategoriaGastoResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateCategoria([FromBody] CreateCategoriaRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var existe = await db.CategoriasGasto
            .AnyAsync(c => c.ParkingId == parkingId && c.Nombre == request.Nombre, ct);
        if (existe)
            return UnprocessableEntity(ApiResponse.Fail("Ya existe una categoría con ese nombre en este parking."));

        var categoria = new CategoriaGasto(Guid.NewGuid())
        {
            ParkingId = parkingId.Value,
            Nombre = request.Nombre,
            Descripcion = request.Descripcion,
            Activa = true
        };

        db.CategoriasGasto.Add(categoria);
        await db.SaveChangesAsync(ct);

        var response = new CategoriaGastoResponse(
            categoria.Id, categoria.Nombre, categoria.Descripcion, categoria.Activa, categoria.CreatedAt);
        return CreatedAtAction(nameof(GetCategorias), null,
            ApiResponse<CategoriaGastoResponse>.Ok(response));
    }

    // PATCH /comunidad/gastos/categorias/{id} [ADMIN]
    [HttpPatch("categorias/{id:guid}")]
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [ProducesResponseType(typeof(ApiResponse<CategoriaGastoResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateCategoria(Guid id, [FromBody] UpdateCategoriaRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var categoria = await db.CategoriasGasto
            .FirstOrDefaultAsync(c => c.Id == id && c.ParkingId == parkingId, ct);
        if (categoria is null) return NotFound(ApiResponse.Fail("Categoría no encontrada."));

        if (request.Nombre is not null && request.Nombre != categoria.Nombre)
        {
            var duplicada = await db.CategoriasGasto
                .AnyAsync(c => c.ParkingId == parkingId && c.Nombre == request.Nombre && c.Id != id, ct);
            if (duplicada)
                return UnprocessableEntity(ApiResponse.Fail("Ya existe una categoría con ese nombre en este parking."));
            categoria.Nombre = request.Nombre;
        }

        if (request.Descripcion is not null) categoria.Descripcion = request.Descripcion;
        if (request.Activa is not null) categoria.Activa = request.Activa.Value;

        await db.SaveChangesAsync(ct);

        var response = new CategoriaGastoResponse(
            categoria.Id, categoria.Nombre, categoria.Descripcion, categoria.Activa, categoria.CreatedAt);
        return Ok(ApiResponse<CategoriaGastoResponse>.Ok(response));
    }

    // ─── Gastos ──────────────────────────────────────────────────────────────

    // GET /comunidad/gastos [ADMIN, GESTOR]
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<GastoComunidadResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetGastos(
        [FromQuery] DateTime? desde,
        [FromQuery] DateTime? hasta,
        [FromQuery] Guid? categoriaId,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var query = db.GastosComunidad
            .AsNoTracking()
            .Include(g => g.Categoria)
            .Where(g => g.ParkingId == parkingId);

        if (desde.HasValue) query = query.Where(g => g.Fecha >= desde.Value);
        if (hasta.HasValue) query = query.Where(g => g.Fecha <= hasta.Value);
        if (categoriaId.HasValue) query = query.Where(g => g.CategoriaId == categoriaId.Value);

        var gastos = await query.OrderByDescending(g => g.Fecha).ToListAsync(ct);

        var creadorIds = gastos.Where(g => g.CreadoPorId != null)
            .Select(g => g.CreadoPorId!).Distinct().ToList();
        var creadores = new Dictionary<string, string>();
        foreach (var uid in creadorIds)
        {
            var user = await userManager.FindByIdAsync(uid);
            if (user is not null)
                creadores[uid] = !string.IsNullOrWhiteSpace(user.FullName) ? user.FullName : user.Email ?? uid;
        }

        var response = gastos.Select(g => ToResponse(g, creadores));
        return Ok(ApiResponse<IEnumerable<GastoComunidadResponse>>.Ok(response));
    }

    // POST /comunidad/gastos [ADMIN, GESTOR]
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<GastoComunidadResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateGasto([FromBody] CreateGastoRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var categoria = await db.CategoriasGasto
            .FirstOrDefaultAsync(c => c.Id == request.CategoriaId && c.ParkingId == parkingId, ct);
        if (categoria is null || !categoria.Activa)
            return UnprocessableEntity(ApiResponse.Fail("La categoría no es válida o está inactiva."));

        var gasto = new GastoComunidad(Guid.NewGuid())
        {
            ParkingId = parkingId.Value,
            CategoriaId = request.CategoriaId,
            Importe = request.Importe,
            Fecha = request.Fecha,
            Descripcion = request.Descripcion,
            Proveedor = request.Proveedor,
            EsRecurrente = request.EsRecurrente,
            DocumentoUrl = request.DocumentoUrl,
            CreadoPorId = UserId,
            Categoria = categoria
        };

        db.GastosComunidad.Add(gasto);
        await db.SaveChangesAsync(ct);

        var nombreCreador = await GetDisplayNameAsync(UserId);
        return CreatedAtAction(nameof(GetGastos), new { },
            ApiResponse<GastoComunidadResponse>.Ok(ToResponse(gasto, new() { [UserId] = nombreCreador })));
    }

    // PATCH /comunidad/gastos/{id} [ADMIN, GESTOR]
    [HttpPatch("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<GastoComunidadResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateGasto(Guid id, [FromBody] UpdateGastoRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var gasto = await db.GastosComunidad
            .Include(g => g.Categoria)
            .FirstOrDefaultAsync(g => g.Id == id && g.ParkingId == parkingId, ct);
        if (gasto is null) return NotFound(ApiResponse.Fail("Gasto no encontrado."));

        if (!EsAdmin && gasto.CreadoPorId != UserId)
            return Forbid();

        var now = DateTime.UtcNow;
        if (gasto.Fecha.Year != now.Year || gasto.Fecha.Month != now.Month)
            return UnprocessableEntity(ApiResponse.Fail("Solo se pueden modificar gastos del mes en curso."));

        if (request.CategoriaId.HasValue && request.CategoriaId.Value != gasto.CategoriaId)
        {
            var cat = await db.CategoriasGasto
                .FirstOrDefaultAsync(c => c.Id == request.CategoriaId.Value && c.ParkingId == parkingId, ct);
            if (cat is null || !cat.Activa)
                return UnprocessableEntity(ApiResponse.Fail("La categoría no es válida o está inactiva."));
            gasto.CategoriaId = request.CategoriaId.Value;
            gasto.Categoria = cat;
        }

        if (request.Importe.HasValue) gasto.Importe = request.Importe.Value;
        if (request.Fecha.HasValue) gasto.Fecha = request.Fecha.Value;
        if (request.Descripcion is not null) gasto.Descripcion = request.Descripcion;
        if (request.Proveedor is not null) gasto.Proveedor = request.Proveedor;
        if (request.EsRecurrente.HasValue) gasto.EsRecurrente = request.EsRecurrente.Value;
        if (request.DocumentoUrl is not null) gasto.DocumentoUrl = request.DocumentoUrl;

        await db.SaveChangesAsync(ct);

        var nombreCreador = gasto.CreadoPorId != null ? await GetDisplayNameAsync(gasto.CreadoPorId) : null;
        var creadores = gasto.CreadoPorId != null && nombreCreador != null
            ? new Dictionary<string, string> { [gasto.CreadoPorId] = nombreCreador }
            : new Dictionary<string, string>();
        return Ok(ApiResponse<GastoComunidadResponse>.Ok(ToResponse(gasto, creadores)));
    }

    // DELETE /comunidad/gastos/{id} [ADMIN, GESTOR]
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteGasto(Guid id, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var gasto = await db.GastosComunidad
            .FirstOrDefaultAsync(g => g.Id == id && g.ParkingId == parkingId, ct);
        if (gasto is null) return NotFound(ApiResponse.Fail("Gasto no encontrado."));

        if (!EsAdmin && gasto.CreadoPorId != UserId)
            return Forbid();

        var now = DateTime.UtcNow;
        if (gasto.Fecha.Year != now.Year || gasto.Fecha.Month != now.Month)
            return UnprocessableEntity(ApiResponse.Fail("Solo se pueden eliminar gastos del mes en curso."));

        db.GastosComunidad.Remove(gasto);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    // GET /comunidad/gastos/resumen [ADMIN, SUPER_ADMIN]
    [HttpGet("resumen")]
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [ProducesResponseType(typeof(ApiResponse<ResumenGastosResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetResumen(
        [FromQuery] DateTime? desde,
        [FromQuery] DateTime? hasta,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var now = DateTime.UtcNow;
        var desdeReal = desde ?? new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var hastaReal = hasta ?? new DateTime(now.Year, now.Month,
            DateTime.DaysInMonth(now.Year, now.Month), 23, 59, 59, DateTimeKind.Utc);

        var gastos = await db.GastosComunidad
            .AsNoTracking()
            .Include(g => g.Categoria)
            .Where(g => g.ParkingId == parkingId && g.Fecha >= desdeReal && g.Fecha <= hastaReal)
            .ToListAsync(ct);

        var total = gastos.Sum(g => g.Importe);

        var porCategoria = gastos
            .GroupBy(g => new { g.CategoriaId, Nombre = g.Categoria?.Nombre ?? "" })
            .Select(grp => new GastosPorCategoriaItem(
                grp.Key.CategoriaId,
                grp.Key.Nombre,
                grp.Sum(g => g.Importe),
                total > 0 ? Math.Round(grp.Sum(g => g.Importe) / total * 100, 2) : 0))
            .OrderByDescending(x => x.Total)
            .ToList();

        return Ok(ApiResponse<ResumenGastosResponse>.Ok(new ResumenGastosResponse(total, porCategoria)));
    }

    // GET /comunidad/gastos/export [ADMIN, SUPER_ADMIN]
    [HttpGet("export")]
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    public async Task<IActionResult> ExportGastos(
        [FromQuery] DateTime? desde,
        [FromQuery] DateTime? hasta,
        [FromQuery] Guid? categoriaId,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var slug = await db.Parkings
            .Where(p => p.Id == parkingId.Value)
            .Select(p => p.Slug)
            .FirstOrDefaultAsync(ct) ?? parkingId.Value.ToString();

        var stream = await excelService.ExportGastosAsync(parkingId.Value, desde, hasta, categoriaId, ct);
        var filename = $"gastos-{slug}-{DateTime.UtcNow:yyyyMMdd}.xlsx";
        return File(stream, ExcelContentType, filename);
    }

    // ─── Helpers ─────────────────────────────────────────────────────────────

    private static GastoComunidadResponse ToResponse(GastoComunidad g, Dictionary<string, string> creadores) =>
        new(g.Id, g.CategoriaId, g.Categoria?.Nombre ?? "", g.Importe, g.Fecha, g.Descripcion,
            g.Proveedor, g.EsRecurrente, g.DocumentoUrl, g.CreadoPorId,
            g.CreadoPorId != null ? creadores.GetValueOrDefault(g.CreadoPorId) : null,
            g.CreatedAt);

    private async Task<string> GetDisplayNameAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null) return string.Empty;
        return !string.IsNullOrWhiteSpace(user.FullName) ? user.FullName : user.Email ?? string.Empty;
    }
}
