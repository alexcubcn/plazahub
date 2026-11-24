using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingHub.Api.Models;
using ParkingHub.Application.Contracts;
using ParkingHub.Domain.Spots;
using ParkingHub.Infrastructure.Auth;
using ParkingHub.Infrastructure.Garita;
using ParkingHub.Infrastructure.Persistence;
using System.Security.Claims;

namespace ParkingHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/turnos")]
public class TurnosController(
    AppDbContext dbContext,
    ICurrentParkingContext parkingContext,
    UserManager<ApplicationUser> userManager,
    GaritaService garitaService) : ControllerBase
{
    // POST /api/v1/turnos  [GESTOR, VIGILANTE, ADMIN, SUPER_ADMIN]
    [Authorize(Roles = "GESTOR,VIGILANTE,ADMIN,SUPER_ADMIN")]
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<TurnoResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Abrir(CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var hayActivo = await dbContext.Turnos
            .AnyAsync(t => t.ParkingId == parkingId.Value && t.Estado == EstadoTurno.Activo, ct);
        if (hayActivo)
            return UnprocessableEntity(ApiResponse.Fail("Ya existe un turno activo para este parking."));

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        var userRole = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;

        var turno = new Turno(Guid.NewGuid())
        {
            ParkingId = parkingId.Value,
            GestorId = userId,
            FechaInicio = DateTime.UtcNow,
            Estado = EstadoTurno.Activo,
            TipoTurno = userRole == "VIGILANTE" ? TipoTurnoEnum.Vigilancia : TipoTurnoEnum.Gestion
        };

        dbContext.Turnos.Add(turno);
        await dbContext.SaveChangesAsync(ct);

        var gestor = await userManager.FindByIdAsync(userId);
        var hayDisponibilidadApertura = await garitaService.HayDisponibilidadProximos7DiasAsync(turno.ParkingId, ct);
        return CreatedAtAction(nameof(GetById),
            new { id = turno.Id, version = "1" },
            ApiResponse<TurnoResponse>.Ok(MapToResponse(turno, gestor?.FullName ?? "—", !hayDisponibilidadApertura)));
    }

    // GET /api/v1/turnos/activo  [GESTOR, VIGILANTE, ADMIN, SUPER_ADMIN]
    [Authorize(Roles = "GESTOR,VIGILANTE,ADMIN,SUPER_ADMIN")]
    [HttpGet("activo")]
    [ProducesResponseType(typeof(ApiResponse<TurnoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetActivo(CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var turno = await dbContext.Turnos
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.ParkingId == parkingId.Value && t.Estado == EstadoTurno.Activo, ct);

        if (turno is null)
            return NotFound(ApiResponse.Fail("No hay ningún turno activo."));

        var gestor = await userManager.FindByIdAsync(turno.GestorId);
        var hayDisponibilidad = await garitaService.HayDisponibilidadProximos7DiasAsync(parkingId.Value, ct);
        return Ok(ApiResponse<TurnoResponse>.Ok(MapToResponse(turno, gestor?.FullName ?? "—", !hayDisponibilidad)));
    }

    // GET /api/v1/turnos  [Authorize]
    [Authorize]
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<TurnoResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? estado,
        [FromQuery] string? gestorId,
        [FromQuery] DateTime? desde,
        [FromQuery] DateTime? hasta,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var userRole = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        var query = dbContext.Turnos
            .AsNoTracking()
            .Where(t => t.ParkingId == parkingId.Value);

        if (userRole == "GESTOR" || userRole == "VIGILANTE")
            query = query.Where(t => t.GestorId == userId);
        else if (!string.IsNullOrWhiteSpace(gestorId))
            query = query.Where(t => t.GestorId == gestorId);

        if (!string.IsNullOrWhiteSpace(estado))
            query = query.Where(t => t.Estado == estado.ToUpperInvariant());
        if (desde.HasValue)
            query = query.Where(t => t.FechaInicio >= desde.Value.ToUniversalTime());
        if (hasta.HasValue)
            query = query.Where(t => t.FechaInicio <= hasta.Value.ToUniversalTime());

        var turnos = await query.OrderByDescending(t => t.FechaInicio).ToListAsync(ct);

        var gestorIds = turnos.Select(t => t.GestorId).Distinct().ToList();
        var gestores = new Dictionary<string, string>();
        foreach (var gId in gestorIds)
        {
            var u = await userManager.FindByIdAsync(gId);
            if (u is not null) gestores[gId] = u.FullName;
        }

        var result = turnos
            .Select(t => MapToResponse(t, gestores.GetValueOrDefault(t.GestorId, "—")))
            .ToList();

        return Ok(ApiResponse<List<TurnoResponse>>.Ok(result));
    }

    // GET /api/v1/turnos/{id}  [Authorize]
    [Authorize]
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<TurnoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var userRole = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        var turno = await dbContext.Turnos
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id && t.ParkingId == parkingId.Value, ct);

        if (turno is null)
            return NotFound(ApiResponse.Fail("Turno no encontrado."));

        if ((userRole == "GESTOR" || userRole == "VIGILANTE") && turno.GestorId != userId)
            return NotFound(ApiResponse.Fail("Turno no encontrado."));

        var gestor = await userManager.FindByIdAsync(turno.GestorId);
        return Ok(ApiResponse<TurnoResponse>.Ok(MapToResponse(turno, gestor?.FullName ?? "—")));
    }

    // PATCH /api/v1/turnos/{id}/cierre  [GESTOR, VIGILANTE, ADMIN, SUPER_ADMIN]
    [Authorize(Roles = "GESTOR,VIGILANTE,ADMIN,SUPER_ADMIN")]
    [HttpPatch("{id:guid}/cierre")]
    [ProducesResponseType(typeof(ApiResponse<TurnoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cerrar(Guid id, [FromBody] CerrarTurnoRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var userRole = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        var turno = await dbContext.Turnos
            .FirstOrDefaultAsync(t => t.Id == id && t.ParkingId == parkingId.Value, ct);

        if (turno is null)
            return NotFound(ApiResponse.Fail("Turno no encontrado."));

        if (!turno.PuedeCerrarse())
            return UnprocessableEntity(ApiResponse.Fail("El turno ya está cerrado."));

        if ((userRole == "GESTOR" || userRole == "VIGILANTE") && turno.GestorId != userId)
            return Forbid();

        turno.Estado = EstadoTurno.Cerrado;
        turno.FechaFin = DateTime.UtcNow;
        turno.NotasCierre = request.NotasCierre;

        if (userRole == "VIGILANTE")
        {
            turno.EfectivoCobrado = 0m;
            turno.EfectivoEntregadoPropietarios = 0m;
            turno.EfectivoEnCajaCierre = 0m;
        }
        else
        {
            turno.EfectivoCobrado = request.EfectivoCobrado ?? 0m;
            turno.EfectivoEntregadoPropietarios = request.EfectivoEntregadoPropietarios ?? 0m;
            turno.EfectivoEnCajaCierre = turno.CalcularEfectivoEnCaja(
                request.EfectivoCobrado ?? 0m,
                request.EfectivoEntregadoPropietarios ?? 0m);
        }

        await dbContext.SaveChangesAsync(ct);

        var gestor = await userManager.FindByIdAsync(turno.GestorId);
        return Ok(ApiResponse<TurnoResponse>.Ok(MapToResponse(turno, gestor?.FullName ?? "—")));
    }

    private static TurnoResponse MapToResponse(Turno t, string nombreGestor, bool sinDisponibilidad = false) =>
        new(t.Id, t.ParkingId, t.GestorId, nombreGestor,
            t.FechaInicio, t.FechaFin, t.Estado, t.TipoTurno,
            t.EfectivoCobrado, t.EfectivoEntregadoPropietarios, t.EfectivoEnCajaCierre,
            t.NotasCierre, t.CreatedAt, sinDisponibilidad);
}
