using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingHub.Api.Models;
using ParkingHub.Application.Contracts;
using ParkingHub.Domain.Community;
using ParkingHub.Infrastructure.Community;
using ParkingHub.Infrastructure.Persistence;
using System.Security.Claims;

namespace ParkingHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/comunidad")]
public class ComunidadFinanzasController(
    AppDbContext db,
    ICurrentParkingContext parkingContext,
    ComunidadFinanzasService finanzasService) : ControllerBase
{
    // GET /comunidad/configuracion [ADMIN, SUPER_ADMIN]
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [HttpGet("configuracion")]
    [ProducesResponseType(typeof(ApiResponse<ConfiguracionComunidadResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetConfiguracion(CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var config = await db.ConfiguracionesComunidad
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.ParkingId == parkingId.Value, ct);

        if (config is null)
        {
            config = new ConfiguracionComunidad(Guid.NewGuid()) { ParkingId = parkingId.Value };
            db.ConfiguracionesComunidad.Add(config);
            await db.SaveChangesAsync(ct);
        }

        return Ok(ApiResponse<ConfiguracionComunidadResponse>.Ok(
            new ConfiguracionComunidadResponse(config.DiasGraciaMoroso, config.IbanComunidad)));
    }

    // PUT /comunidad/configuracion [ADMIN, SUPER_ADMIN]
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [HttpPut("configuracion")]
    [ProducesResponseType(typeof(ApiResponse<ConfiguracionComunidadResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateConfiguracion(
        [FromBody] ActualizarConfiguracionComunidadRequest request,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var config = await db.ConfiguracionesComunidad
            .FirstOrDefaultAsync(c => c.ParkingId == parkingId.Value, ct);

        if (config is null)
        {
            config = new ConfiguracionComunidad(Guid.NewGuid()) { ParkingId = parkingId.Value };
            db.ConfiguracionesComunidad.Add(config);
        }

        config.DiasGraciaMoroso = request.DiasGraciaMoroso;
        config.IbanComunidad = request.IbanComunidad;
        await db.SaveChangesAsync(ct);

        return Ok(ApiResponse<ConfiguracionComunidadResponse>.Ok(
            new ConfiguracionComunidadResponse(config.DiasGraciaMoroso, config.IbanComunidad)));
    }

    // POST /comunidad/conceptos [ADMIN, SUPER_ADMIN]
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [HttpPost("conceptos")]
    [ProducesResponseType(typeof(ApiResponse<ConceptoComunidadResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateConcepto(
        [FromBody] CrearConceptoRequest request,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        if (request.Tipo == TipoConcepto.CuotaPeriodica && string.IsNullOrWhiteSpace(request.Periodicidad))
            return UnprocessableEntity(ApiResponse.Fail("La periodicidad es obligatoria para una cuota periódica."));

        if (request.Tipo == TipoConcepto.CuotaPeriodica &&
            !new[] { PeriodicidadConcepto.Mensual, PeriodicidadConcepto.Trimestral, PeriodicidadConcepto.Anual }
                .Contains(request.Periodicidad))
            return UnprocessableEntity(ApiResponse.Fail("Periodicidad inválida. Use MENSUAL, TRIMESTRAL o ANUAL."));

        if (!new[] { TipoConcepto.CuotaPeriodica, TipoConcepto.Derrama }.Contains(request.Tipo))
            return UnprocessableEntity(ApiResponse.Fail("Tipo inválido. Use CUOTA_PERIODICA o DERRAMA."));

        var concepto = new ConceptoComunidad(Guid.NewGuid())
        {
            ParkingId = parkingId.Value,
            Titulo = request.Titulo,
            Descripcion = request.Descripcion,
            Tipo = request.Tipo,
            Periodicidad = request.Tipo == TipoConcepto.CuotaPeriodica ? request.Periodicidad : null,
            Importe = request.Importe,
            FechaInicio = DateTime.SpecifyKind(request.FechaInicio, DateTimeKind.Utc),
            FechaFin = request.FechaFin.HasValue
                ? DateTime.SpecifyKind(request.FechaFin.Value, DateTimeKind.Utc)
                : null,
            Estado = EstadoConcepto.Activo
        };

        db.ConceptosComunidad.Add(concepto);
        await db.SaveChangesAsync(ct);

        var propietarios = await db.Propietarios
            .Where(p => p.ParkingId == parkingId.Value)
            .ToListAsync(ct);

        var pagosGenerados = finanzasService.GenerarPagosParaConcepto(concepto, propietarios, db);
        await db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetConceptos),
            new { version = "1" },
            ApiResponse<ConceptoComunidadResponse>.Ok(MapConcepto(concepto, pagosGenerados.Count)));
    }

    // GET /comunidad/conceptos [ADMIN, SUPER_ADMIN]
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [HttpGet("conceptos")]
    [ProducesResponseType(typeof(ApiResponse<List<ConceptoComunidadResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetConceptos(CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var conceptos = await db.ConceptosComunidad
            .AsNoTracking()
            .Where(c => c.ParkingId == parkingId.Value)
            .OrderByDescending(c => c.FechaInicio)
            .ToListAsync(ct);

        var conceptoIds = conceptos.Select(c => c.Id).ToList();
        var conteos = await db.PagosComunidad
            .Where(p => conceptoIds.Contains(p.ConceptoId))
            .GroupBy(p => p.ConceptoId)
            .Select(g => new { ConceptoId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(g => g.ConceptoId, g => g.Count, ct);

        var result = conceptos
            .Select(c => MapConcepto(c, conteos.GetValueOrDefault(c.Id, 0)))
            .ToList();

        return Ok(ApiResponse<List<ConceptoComunidadResponse>>.Ok(result));
    }

    // GET /comunidad/pagos [Authorize]
    [Authorize]
    [HttpGet("pagos")]
    [ProducesResponseType(typeof(ApiResponse<List<PagoComunidadResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPagos(
        [FromQuery] Guid? conceptoId,
        [FromQuery] string? estado,
        [FromQuery] Guid? propietarioId,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var userRole = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        var query = db.PagosComunidad
            .AsNoTracking()
            .Include(p => p.Concepto)
            .Include(p => p.Propietario)
            .Where(p => p.ParkingId == parkingId.Value);

        if (userRole == "PROPIETARIO")
        {
            query = query.Where(p => db.Propietarios
                .Any(pr => pr.UserId == userId && pr.ParkingId == parkingId.Value && pr.Id == p.PropietarioId));
        }
        else if (propietarioId.HasValue)
        {
            query = query.Where(p => p.PropietarioId == propietarioId.Value);
        }

        if (conceptoId.HasValue)
            query = query.Where(p => p.ConceptoId == conceptoId.Value);
        if (!string.IsNullOrWhiteSpace(estado))
            query = query.Where(p => p.Estado == estado.ToUpperInvariant());

        var pagos = await query
            .OrderBy(p => p.FechaVencimiento)
            .ToListAsync(ct);

        return Ok(ApiResponse<List<PagoComunidadResponse>>.Ok(pagos.Select(MapPago).ToList()));
    }

    // PATCH /comunidad/pagos/{id}/estado [ADMIN, SUPER_ADMIN, GESTOR]
    [Authorize(Roles = "ADMIN,SUPER_ADMIN,GESTOR")]
    [HttpPatch("pagos/{id:guid}/estado")]
    [ProducesResponseType(typeof(ApiResponse<PagoComunidadResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateEstadoPago(
        Guid id,
        [FromBody] ActualizarEstadoPagoComunidadRequest request,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var pago = await db.PagosComunidad
            .Include(p => p.Concepto)
            .Include(p => p.Propietario)
            .FirstOrDefaultAsync(p => p.Id == id && p.ParkingId == parkingId.Value, ct);

        if (pago is null)
            return NotFound(ApiResponse.Fail("Pago no encontrado."));

        if (request.Estado != EstadoPagoComunidad.Pagada)
            return UnprocessableEntity(ApiResponse.Fail("Solo se puede transicionar manualmente a PAGADA."));

        if (pago.Estado == EstadoPagoComunidad.Pagada)
            return UnprocessableEntity(ApiResponse.Fail("El pago ya está marcado como PAGADA."));

        pago.Estado = EstadoPagoComunidad.Pagada;
        pago.FechaPago = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);

        return Ok(ApiResponse<PagoComunidadResponse>.Ok(MapPago(pago)));
    }

    // GET /comunidad/morosos [ADMIN, SUPER_ADMIN]
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [HttpGet("morosos")]
    [ProducesResponseType(typeof(ApiResponse<List<MorosoResumenResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMorosos(CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var pagosMorosos = await db.PagosComunidad
            .AsNoTracking()
            .Include(p => p.Concepto)
            .Include(p => p.Propietario)
            .Where(p => p.ParkingId == parkingId.Value && p.Estado == EstadoPagoComunidad.Moroso)
            .ToListAsync(ct);

        var agrupados = pagosMorosos
            .GroupBy(p => p.PropietarioId)
            .Select(g => new MorosoResumenResponse(
                PropietarioId: g.Key,
                NombrePropietario: g.First().Propietario.NombreCompleto,
                TotalAdeudado: g.Sum(p => p.Importe),
                Pagos: g.Select(MapPago).ToList()))
            .OrderByDescending(m => m.TotalAdeudado)
            .ToList();

        return Ok(ApiResponse<List<MorosoResumenResponse>>.Ok(agrupados));
    }

    private static ConceptoComunidadResponse MapConcepto(ConceptoComunidad c, int pagosGenerados) =>
        new(c.Id, c.ParkingId, c.Titulo, c.Descripcion, c.Tipo, c.Periodicidad,
            c.Importe, c.FechaInicio, c.FechaFin, c.Estado, pagosGenerados, c.CreatedAt);

    private static PagoComunidadResponse MapPago(PagoComunidad p) =>
        new(p.Id, p.ParkingId, p.ConceptoId, p.Concepto.Titulo, p.PropietarioId,
            p.Propietario.NombreCompleto, p.Periodo, p.Importe, p.Estado,
            p.FechaVencimiento, p.FechaPago, p.CreatedAt);
}
