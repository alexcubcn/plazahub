using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingHub.Api.Models;
using ParkingHub.Application.Contracts;
using ParkingHub.Domain.Garita;
using ParkingHub.Domain.Spots;
using ParkingHub.Infrastructure.Auth;
using ParkingHub.Infrastructure.Garita;
using ParkingHub.Infrastructure.Persistence;
using ParkingHub.Infrastructure.Tenancy;
using System.Security.Claims;

namespace ParkingHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/garita")]
[Authorize]
public class GaritaController(
    CurrentParkingContext parkingContext,
    GaritaService garitaService,
    UserManager<ApplicationUser> userManager,
    AppDbContext db) : ControllerBase
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private string UserRole => User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
    private bool EsGestorOAdmin => UserRole is "ADMIN" or "GESTOR" or "SUPER_ADMIN";
    private bool EsAdmin => UserRole is "ADMIN" or "SUPER_ADMIN";

    // GET /api/v1/garita/disponibilidad
    [HttpGet("disponibilidad")]
    [ProducesResponseType(typeof(ApiResponse<DisponibilidadGaritaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDisponibilidad(CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var result = await garitaService.GetDisponibilidadAsync(parkingId.Value, EsGestorOAdmin, ct);
        return Ok(ApiResponse<DisponibilidadGaritaDto>.Ok(result));
    }

    // POST /api/v1/garita/dias  [ADMIN, GESTOR]
    [HttpPost("dias")]
    [Authorize(Roles = "ADMIN,GESTOR,SUPER_ADMIN")]
    [ProducesResponseType(typeof(ApiResponse<DiaGaritaDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CrearDia([FromBody] CrearDiaGaritaRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var (dia, error) = await garitaService.CrearDiaAsync(
            parkingId.Value, UserId, EsAdmin, request, ct);

        if (dia is null)
        {
            if (error.Contains("Ya existe")) return Conflict(ApiResponse.Fail(error));
            return UnprocessableEntity(ApiResponse.Fail(error));
        }

        var dto = MapDiaToDto(dia, true);
        return CreatedAtAction(nameof(GetDisponibilidad), new { version = "1" },
            ApiResponse<DiaGaritaDto>.Ok(dto));
    }

    // PUT /api/v1/garita/dias/{id}  [ADMIN, GESTOR]
    [HttpPut("dias/{id:guid}")]
    [Authorize(Roles = "ADMIN,GESTOR,SUPER_ADMIN")]
    [ProducesResponseType(typeof(ApiResponse<DiaGaritaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ActualizarFranjas(Guid id, [FromBody] ActualizarFranjasRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var (dia, error) = await garitaService.ActualizarFranjasAsync(
            id, parkingId.Value, request, EsAdmin, UserId, ct);

        if (dia is null) return NotFound(error.Contains("pasado")
            ? UnprocessableEntity(ApiResponse.Fail(error))
            : NotFound(ApiResponse.Fail(error)));

        return Ok(ApiResponse<DiaGaritaDto>.Ok(MapDiaToDto(dia, true)));
    }

    // DELETE /api/v1/garita/dias/{id}  [ADMIN, GESTOR]
    [HttpDelete("dias/{id:guid}")]
    [Authorize(Roles = "ADMIN,GESTOR,SUPER_ADMIN")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> EliminarDia(Guid id, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var (ok, error) = await garitaService.EliminarDiaAsync(id, parkingId.Value, EsAdmin, ct);
        if (!ok)
        {
            if (error.Contains("pasado")) return UnprocessableEntity(ApiResponse.Fail(error));
            return NotFound(ApiResponse.Fail(error));
        }

        return NoContent();
    }

    // POST /api/v1/garita/visitas  [INQUILINO]
    [HttpPost("visitas")]
    [Authorize(Roles = "INQUILINO")]
    [ProducesResponseType(typeof(ApiResponse<VisitaGaritaDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MarcarVisita([FromBody] CrearVisitaGaritaRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var (visita, error) = await garitaService.MarcarVisitaAsync(parkingId.Value, UserId, request, ct);
        if (visita is null)
        {
            if (error.Contains("Ya tienes")) return Conflict(ApiResponse.Fail(error));
            return UnprocessableEntity(ApiResponse.Fail(error));
        }

        var user = await userManager.FindByIdAsync(UserId);
        var dto = await MapVisitaToDto(visita, user?.FullName, ct);
        return CreatedAtAction(nameof(GetMisVisitas), new { version = "1" },
            ApiResponse<VisitaGaritaDto>.Ok(dto));
    }

    // DELETE /api/v1/garita/visitas/{id}  [INQUILINO]
    [HttpDelete("visitas/{id:guid}")]
    [Authorize(Roles = "INQUILINO")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CancelarVisita(Guid id, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var (ok, error) = await garitaService.CancelarVisitaAsync(id, parkingId.Value, UserId, ct);
        if (!ok)
        {
            if (error.Contains("permiso")) return Forbid();
            return UnprocessableEntity(ApiResponse.Fail(error));
        }

        return NoContent();
    }

    // GET /api/v1/garita/visitas  [ADMIN, GESTOR, VIGILANTE]
    [HttpGet("visitas")]
    [Authorize(Roles = "ADMIN,GESTOR,VIGILANTE,SUPER_ADMIN")]
    [ProducesResponseType(typeof(ApiResponse<List<VisitaGaritaDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetVisitas([FromQuery] string? fecha, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        DateOnly? fechaFiltro = null;
        if (!string.IsNullOrWhiteSpace(fecha) && DateOnly.TryParse(fecha, out var f))
            fechaFiltro = f;

        var visitas = await garitaService.GetVisitasAsync(parkingId.Value, fechaFiltro, ct);
        var dtos = new List<VisitaGaritaDto>();
        foreach (var v in visitas)
        {
            var user = await userManager.FindByIdAsync(v.InquilinoId);
            dtos.Add(await MapVisitaToDto(v, user?.FullName ?? user?.Email, ct));
        }

        return Ok(ApiResponse<List<VisitaGaritaDto>>.Ok(dtos));
    }

    // GET /api/v1/garita/visitas/mis-visitas  [INQUILINO]
    [HttpGet("visitas/mis-visitas")]
    [Authorize(Roles = "INQUILINO")]
    [ProducesResponseType(typeof(ApiResponse<List<VisitaGaritaDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMisVisitas(CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var user = await userManager.FindByIdAsync(UserId);
        var visitas = await garitaService.GetMisVisitasAsync(parkingId.Value, UserId, ct);
        var dtos = new List<VisitaGaritaDto>();
        foreach (var v in visitas)
            dtos.Add(await MapVisitaToDto(v, user?.FullName ?? user?.Email, ct));

        return Ok(ApiResponse<List<VisitaGaritaDto>>.Ok(dtos));
    }

    // ── Mappers ─────────────────────────────────────────────────────────────

    private static DiaGaritaDto MapDiaToDto(DiaGarita dia, bool habilitado) =>
        new(dia.Id,
            dia.Fecha.ToString("yyyy-MM-dd"),
            dia.Franjas.OrderBy(f => f.HoraInicio)
                .Select(f => new FranjaGaritaDto(
                    f.Id,
                    f.HoraInicio.ToString("HH:mm"),
                    f.HoraFin.ToString("HH:mm"),
                    f.Visitas.Count(v => v.Estado == EstadoVisitaGarita.Programada)))
                .ToList(),
            habilitado);

    private async Task<VisitaGaritaDto> MapVisitaToDto(VisitaGarita v, string? nombre, CancellationToken ct)
    {
        string? estadoPago = null;
        if (v.PagoAlquilerId.HasValue)
        {
            var pago = await db.PagosAlquiler
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == v.PagoAlquilerId.Value, ct);
            estadoPago = pago?.Estado;
        }

        return new VisitaGaritaDto(
            v.Id,
            v.FranjaGaritaId,
            v.FranjaGarita.DiaGarita.Fecha.ToString("yyyy-MM-dd"),
            v.FranjaGarita.HoraInicio.ToString("HH:mm"),
            v.FranjaGarita.HoraFin.ToString("HH:mm"),
            v.Estado,
            v.Nota,
            v.InquilinoId,
            nombre,
            v.PagoAlquilerId,
            estadoPago,
            v.CreadaEn);
    }
}
