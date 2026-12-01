using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingHub.Api.Models;
using ParkingHub.Application.Contracts;
using ParkingHub.Domain.Auth;
using ParkingHub.Domain.Spots;
using ParkingHub.Infrastructure.Auth;
using ParkingHub.Infrastructure.Email;
using ParkingHub.Infrastructure.Persistence;
using System.Security.Claims;

namespace ParkingHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
public class SolicitudesAlquilerController(
    AppDbContext dbContext,
    ICurrentParkingContext parkingContext,
    UserManager<ApplicationUser> userManager,
    IEmailService emailService,
    IConfiguration configuration,
    ILogger<SolicitudesAlquilerController> logger) : ControllerBase
{
    // POST /api/v1/spots/{spotId}/solicitudes-alquiler  [AllowAnonymous]
    [AllowAnonymous]
    [HttpPost("spots/{spotId:guid}/solicitudes-alquiler")]
    [ProducesResponseType(typeof(ApiResponse<SolicitudAlquilerResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreatePublica(
        Guid spotId,
        [FromBody] CreateSolicitudPublicaRequest request,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var plaza = await dbContext.PlazasParking
            .Include(p => p.Propietario)
            .FirstOrDefaultAsync(p => p.Id == spotId && p.ParkingId == parkingId.Value, ct);

        if (plaza is null)
            return NotFound(ApiResponse.Fail("Plaza no encontrada."));

        if (plaza.Estado != EstadoPlaza.Disponible)
            return UnprocessableEntity(ApiResponse.Fail("Esta plaza no está disponible para alquiler."));

        var solicitud = new SolicitudAlquiler(Guid.NewGuid())
        {
            ParkingId = parkingId.Value,
            PlazaId = plaza.Id,
            Nombre = request.Nombre,
            Email = request.Email,
            Telefono = request.Telefono,
            Mensaje = request.Mensaje,
            Estado = EstadoSolicitud.Pendiente
        };

        dbContext.SolicitudesAlquiler.Add(solicitud);
        await dbContext.SaveChangesAsync(ct);

        var destinatario = await ResolveNotificacionDestinatario(plaza, ct);
        if (destinatario is not null)
        {
            var email = SolicitudAlquilerEmailBuilder.BuildNotificacionPropietario(
                destinatario, request.Nombre, request.Email, request.Telefono,
                request.Mensaje, plaza.NumeroPlaza);
            try { await emailService.SendAsync(email, ct); }
            catch (Exception ex) { logger.LogWarning(ex, "Email de notificación de solicitud de alquiler no enviado — continuando."); }
        }

        return CreatedAtAction(nameof(GetById),
            new { id = solicitud.Id, version = "1" },
            ApiResponse<SolicitudAlquilerResponse>.Ok(MapToResponse(solicitud, plaza.NumeroPlaza)));
    }

    // POST /api/v1/solicitudes-alquiler  [ADMIN,PROPIETARIO,GESTOR]
    [Authorize(Roles = "SUPER_ADMIN,ADMIN,PROPIETARIO,GESTOR")]
    [HttpPost("solicitudes-alquiler")]
    [ProducesResponseType(typeof(ApiResponse<SolicitudAlquilerResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateDirecta(
        [FromBody] CreateSolicitudDirectaRequest request,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var plaza = await dbContext.PlazasParking
            .Include(p => p.Propietario)
            .FirstOrDefaultAsync(p => p.Id == request.PlazaId && p.ParkingId == parkingId.Value, ct);

        if (plaza is null)
            return NotFound(ApiResponse.Fail("Plaza no encontrada."));

        var userRole = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        if (userRole == "GESTOR" && !plaza.DelegadaAGestor)
            return Forbid();

        if (userRole == "PROPIETARIO")
        {
            var perfil = await dbContext.Propietarios
                .FirstOrDefaultAsync(p => p.UserId == userId && p.ParkingId == parkingId.Value, ct);
            if (perfil is null || plaza.PropietarioId != perfil.Id)
                return Forbid();
        }

        var solicitud = new SolicitudAlquiler(Guid.NewGuid())
        {
            ParkingId = parkingId.Value,
            PlazaId = plaza.Id,
            Nombre = request.Nombre,
            Email = request.Email,
            Telefono = request.Telefono,
            Mensaje = request.Mensaje,
            Estado = EstadoSolicitud.Pendiente
        };

        dbContext.SolicitudesAlquiler.Add(solicitud);

        if (request.AprobacionInmediata)
        {
            var yaAprobada = await dbContext.SolicitudesAlquiler
                .AnyAsync(s => s.PlazaId == plaza.Id && s.Estado == EstadoSolicitud.Aprobada, ct);
            if (yaAprobada)
                return UnprocessableEntity(ApiResponse.Fail(
                    "Esta plaza ya tiene una solicitud aprobada pendiente de formalizar contrato."));

            solicitud.Estado = EstadoSolicitud.Aprobada;
            await dbContext.SaveChangesAsync(ct);

            var (invitacionId, enlace) = await CrearInvitacionSiNecesario(solicitud, userId, ct);
            solicitud.InvitacionId = invitacionId;
            await dbContext.SaveChangesAsync(ct);

            var confirmEmail = SolicitudAlquilerEmailBuilder.BuildConfirmacionSolicitante(
                solicitud.Email, solicitud.Nombre, plaza.NumeroPlaza,
                invitacionId.HasValue, enlace);
            try { await emailService.SendAsync(confirmEmail, ct); }
            catch (Exception ex) { logger.LogWarning(ex, "Email de confirmación de solicitud no enviado — continuando."); }
        }
        else
        {
            await dbContext.SaveChangesAsync(ct);
        }

        return CreatedAtAction(nameof(GetById),
            new { id = solicitud.Id, version = "1" },
            ApiResponse<SolicitudAlquilerResponse>.Ok(MapToResponse(solicitud, plaza.NumeroPlaza)));
    }

    // GET /api/v1/solicitudes-alquiler  [Authorize]
    [Authorize]
    [HttpGet("solicitudes-alquiler")]
    [ProducesResponseType(typeof(ApiResponse<List<SolicitudAlquilerResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? estado,
        [FromQuery] Guid? plazaId,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var userRole = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        var query = dbContext.SolicitudesAlquiler
            .AsNoTracking()
            .Include(s => s.Plaza)
            .Where(s => s.ParkingId == parkingId.Value);

        if (userRole == "PROPIETARIO")
        {
            var perfil = await dbContext.Propietarios
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.UserId == userId && p.ParkingId == parkingId.Value, ct);
            if (perfil is null)
                return Ok(ApiResponse<List<SolicitudAlquilerResponse>>.Ok([]));
            query = query.Where(s => s.Plaza.PropietarioId == perfil.Id);
        }
        else if (userRole == "GESTOR")
        {
            query = query.Where(s => s.Plaza.DelegadaAGestor);
        }

        if (!string.IsNullOrWhiteSpace(estado))
            query = query.Where(s => s.Estado == estado.ToUpperInvariant());
        if (plazaId.HasValue)
            query = query.Where(s => s.PlazaId == plazaId.Value);

        var solicitudes = await query.OrderByDescending(s => s.CreatedAt).ToListAsync(ct);
        var result = solicitudes.Select(s => MapToResponse(s, s.Plaza.NumeroPlaza)).ToList();
        return Ok(ApiResponse<List<SolicitudAlquilerResponse>>.Ok(result));
    }

    // GET /api/v1/solicitudes-alquiler/{id}  [Authorize]
    [Authorize]
    [HttpGet("solicitudes-alquiler/{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<SolicitudAlquilerResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var userRole = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        var solicitud = await dbContext.SolicitudesAlquiler
            .AsNoTracking()
            .Include(s => s.Plaza)
            .FirstOrDefaultAsync(s => s.Id == id && s.ParkingId == parkingId.Value, ct);

        if (solicitud is null)
            return NotFound(ApiResponse.Fail("Solicitud no encontrada."));

        if (!await CanAccess(solicitud, userRole, userId, parkingId.Value, ct))
            return NotFound(ApiResponse.Fail("Solicitud no encontrada."));

        return Ok(ApiResponse<SolicitudAlquilerResponse>.Ok(MapToResponse(solicitud, solicitud.Plaza.NumeroPlaza)));
    }

    // PATCH /api/v1/solicitudes-alquiler/{id}/estado  [Authorize]
    [Authorize]
    [HttpPatch("solicitudes-alquiler/{id:guid}/estado")]
    [ProducesResponseType(typeof(ApiResponse<SolicitudAlquilerResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateEstado(
        Guid id,
        [FromBody] UpdateSolicitudEstadoRequest request,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var userRole = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        var solicitud = await dbContext.SolicitudesAlquiler
            .Include(s => s.Plaza)
                .ThenInclude(p => p.Propietario)
            .FirstOrDefaultAsync(s => s.Id == id && s.ParkingId == parkingId.Value, ct);

        if (solicitud is null)
            return NotFound(ApiResponse.Fail("Solicitud no encontrada."));

        if (!await CanAccess(solicitud, userRole, userId, parkingId.Value, ct))
            return Forbid();

        var nuevoEstado = request.Estado.ToUpperInvariant();

        var transicionValida = (solicitud.Estado, nuevoEstado) switch
        {
            (var e, EstadoSolicitud.Aprobada) when e == EstadoSolicitud.Pendiente => true,
            (var e, EstadoSolicitud.Rechazada) when e == EstadoSolicitud.Pendiente => true,
            (var e, EstadoSolicitud.Cancelada) when e is EstadoSolicitud.Pendiente or EstadoSolicitud.Aprobada => true,
            _ => false
        };

        if (!transicionValida)
            return UnprocessableEntity(ApiResponse.Fail(
                $"No se puede cambiar el estado de '{solicitud.Estado}' a '{nuevoEstado}'."));

        if (nuevoEstado == EstadoSolicitud.Aprobada)
        {
            var yaAprobada = await dbContext.SolicitudesAlquiler
                .AnyAsync(s => s.PlazaId == solicitud.PlazaId
                            && s.Estado == EstadoSolicitud.Aprobada
                            && s.Id != solicitud.Id, ct);
            if (yaAprobada)
                return UnprocessableEntity(ApiResponse.Fail(
                    "Esta plaza ya tiene una solicitud aprobada pendiente de formalizar contrato."));

            solicitud.Estado = EstadoSolicitud.Aprobada;
            await dbContext.SaveChangesAsync(ct);

            var (invitacionId, enlace) = await CrearInvitacionSiNecesario(solicitud, userId, ct);
            solicitud.InvitacionId = invitacionId;
            await dbContext.SaveChangesAsync(ct);

            var confirmEmail = SolicitudAlquilerEmailBuilder.BuildConfirmacionSolicitante(
                solicitud.Email, solicitud.Nombre, solicitud.Plaza.NumeroPlaza,
                invitacionId.HasValue, enlace);
            try { await emailService.SendAsync(confirmEmail, ct); }
            catch (Exception ex) { logger.LogWarning(ex, "Email de confirmación de solicitud no enviado — continuando."); }
        }
        else if (nuevoEstado == EstadoSolicitud.Rechazada)
        {
            solicitud.Estado = EstadoSolicitud.Rechazada;
            await dbContext.SaveChangesAsync(ct);

            var rechazoEmail = SolicitudAlquilerEmailBuilder.BuildRechazoSolicitante(
                solicitud.Email, solicitud.Nombre, solicitud.Plaza.NumeroPlaza);
            try { await emailService.SendAsync(rechazoEmail, ct); }
            catch (Exception ex) { logger.LogWarning(ex, "Email de rechazo no enviado — continuando."); }
        }
        else
        {
            solicitud.Estado = nuevoEstado;
            await dbContext.SaveChangesAsync(ct);
        }

        return Ok(ApiResponse<SolicitudAlquilerResponse>.Ok(MapToResponse(solicitud, solicitud.Plaza.NumeroPlaza)));
    }

    // --- Helpers ---

    private async Task<string?> ResolveNotificacionDestinatario(PlazaParking plaza, CancellationToken ct)
    {
        if (!plaza.DelegadaAGestor && plaza.Propietario?.Email is { Length: > 0 } emailPropietario)
            return emailPropietario;

        if (plaza.DelegadaAGestor)
        {
            var gestor = await dbContext.Users
                .Join(dbContext.UserRoles, u => u.Id, ur => ur.UserId, (u, ur) => new { u, ur })
                .Join(dbContext.Roles, x => x.ur.RoleId, r => r.Id, (x, r) => new { x.u, r })
                .Where(x => x.r.Name == "GESTOR" && x.u.ParkingId == plaza.ParkingId)
                .Select(x => x.u.Email)
                .FirstOrDefaultAsync(ct);
            if (gestor is not null) return gestor;
        }

        var parking = await dbContext.Parkings.FindAsync([plaza.ParkingId], ct);
        if (parking is not null)
        {
            var admin = await userManager.FindByIdAsync(parking.AdminId);
            return admin?.Email;
        }

        return null;
    }

    private async Task<bool> CanAccess(
        SolicitudAlquiler solicitud,
        string userRole,
        string userId,
        Guid parkingId,
        CancellationToken ct)
    {
        if (userRole is "ADMIN" or "SUPER_ADMIN") return true;

        if (userRole == "GESTOR")
            return solicitud.Plaza.DelegadaAGestor;

        if (userRole == "PROPIETARIO")
        {
            var perfil = await dbContext.Propietarios
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.UserId == userId && p.ParkingId == parkingId, ct);
            return perfil is not null && solicitud.Plaza.PropietarioId == perfil.Id;
        }

        return false;
    }

    private async Task<(Guid? invitacionId, string? enlace)> CrearInvitacionSiNecesario(
        SolicitudAlquiler solicitud,
        string approverId,
        CancellationToken ct)
    {
        var existeUsuario = await userManager.FindByEmailAsync(solicitud.Email);
        if (existeUsuario is not null) return (null, null);

        var token = Guid.NewGuid();
        var invitacion = new InvitacionRegistro(Guid.NewGuid())
        {
            EmailDestino = solicitud.Email,
            RolDestino = "INQUILINO",
            ParkingId = solicitud.ParkingId,
            InvitadoPorId = approverId,
            Token = token,
            ExpiraEn = DateTime.UtcNow.AddHours(72)
        };

        dbContext.InvitacionesRegistro.Add(invitacion);
        await dbContext.SaveChangesAsync(ct);

        var frontendUrl = configuration["Frontend:BaseUrl"] ?? "https://aparkio.com";
        var enlace = $"{frontendUrl}/auth/invite/{token}";

        return (invitacion.Id, enlace);
    }

    private static SolicitudAlquilerResponse MapToResponse(SolicitudAlquiler s, string numeroPlaza) =>
        new(s.Id, s.PlazaId, numeroPlaza, s.Nombre, s.Email, s.Telefono, s.Mensaje,
            s.Estado, s.InvitacionId, s.CreatedAt);
}
