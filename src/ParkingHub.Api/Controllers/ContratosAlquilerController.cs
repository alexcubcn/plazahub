using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingHub.Api.Models;
using ParkingHub.Application.Contracts;
using ParkingHub.Domain.Spots;
using ParkingHub.Infrastructure.Auth;
using ParkingHub.Infrastructure.Persistence;
using System.Security.Claims;

namespace ParkingHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/contratos")]
public class ContratosAlquilerController(
    AppDbContext dbContext,
    ICurrentParkingContext parkingContext,
    UserManager<ApplicationUser> userManager) : ControllerBase
{
    // POST /api/v1/contratos  [SUPER_ADMIN, ADMIN, PROPIETARIO, GESTOR]
    [Authorize(Roles = "SUPER_ADMIN,ADMIN,PROPIETARIO,GESTOR")]
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ContratoAlquilerResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create([FromBody] CreateContratoRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var plaza = await dbContext.PlazasParking
            .Include(p => p.Propietario)
            .FirstOrDefaultAsync(p => p.Id == request.PlazaId && p.ParkingId == parkingId.Value, ct);

        if (plaza is null)
            return NotFound(ApiResponse.Fail("Plaza no encontrada."));

        if (plaza.Estado != EstadoPlaza.Disponible)
            return UnprocessableEntity(ApiResponse.Fail("La plaza no está disponible para alquilar."));

        var userRole = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        if (!await CanManage(plaza, userRole, userId, parkingId.Value, ct))
            return Forbid();

        // Validar inquilino
        var inquilino = await userManager.FindByIdAsync(request.InquilinoId);
        if (inquilino is null || inquilino.ParkingId != parkingId.Value)
            return UnprocessableEntity(ApiResponse.Fail("El inquilino especificado no pertenece a este parking."));

        var rolesInquilino = await userManager.GetRolesAsync(inquilino);
        if (!rolesInquilino.Contains("INQUILINO"))
            return UnprocessableEntity(ApiResponse.Fail("El usuario especificado no tiene rol de inquilino."));

        // Validar solicitud si se aporta
        if (request.SolicitudId.HasValue)
        {
            var solicitud = await dbContext.SolicitudesAlquiler
                .FirstOrDefaultAsync(s => s.Id == request.SolicitudId.Value
                                       && s.PlazaId == plaza.Id
                                       && s.ParkingId == parkingId.Value, ct);
            if (solicitud is null)
                return UnprocessableEntity(ApiResponse.Fail("La solicitud indicada no pertenece a esta plaza."));
            if (solicitud.Estado != EstadoSolicitud.Aprobada)
                return UnprocessableEntity(ApiResponse.Fail("La solicitud indicada no está en estado APROBADA."));
        }

        // Verificar que no hay contrato activo
        var hayContratoActivo = await dbContext.ContratosAlquiler
            .AnyAsync(c => c.PlazaId == plaza.Id && c.Estado == EstadoContrato.Activo, ct);
        if (hayContratoActivo)
            return UnprocessableEntity(ApiResponse.Fail("Esta plaza ya tiene un contrato de alquiler activo."));

        var contrato = new ContratoAlquiler(Guid.NewGuid())
        {
            ParkingId = parkingId.Value,
            PlazaId = plaza.Id,
            InquilinoId = request.InquilinoId,
            SolicitudId = request.SolicitudId,
            FechaInicio = request.FechaInicio.ToUniversalTime(),
            FechaFin = request.FechaFin?.ToUniversalTime(),
            PrecioMensual = request.PrecioMensual,
            Estado = EstadoContrato.Activo,
            NotasInternas = request.NotasInternas
        };

        plaza.Estado = EstadoPlaza.Alquilada;
        dbContext.ContratosAlquiler.Add(contrato);
        await dbContext.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById),
            new { id = contrato.Id, version = "1" },
            ApiResponse<ContratoAlquilerResponse>.Ok(MapToResponse(contrato, plaza.NumeroPlaza, inquilino.FullName)));
    }

    // GET /api/v1/contratos  [Authorize]
    [Authorize]
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<ContratoAlquilerResponse>>), StatusCodes.Status200OK)]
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

        var query = dbContext.ContratosAlquiler
            .AsNoTracking()
            .Include(c => c.Plaza)
            .Where(c => c.ParkingId == parkingId.Value);

        if (userRole == "PROPIETARIO")
        {
            var perfil = await dbContext.Propietarios
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.UserId == userId && p.ParkingId == parkingId.Value, ct);
            if (perfil is null)
                return Ok(ApiResponse<List<ContratoAlquilerResponse>>.Ok([]));
            query = query.Where(c => c.Plaza.PropietarioId == perfil.Id);
        }
        else if (userRole == "GESTOR")
        {
            query = query.Where(c => c.Plaza.DelegadaAGestor);
        }

        if (!string.IsNullOrWhiteSpace(estado))
            query = query.Where(c => c.Estado == estado.ToUpperInvariant());
        if (plazaId.HasValue)
            query = query.Where(c => c.PlazaId == plazaId.Value);

        var contratos = await query.OrderByDescending(c => c.FechaInicio).ToListAsync(ct);

        var inquilinoIds = contratos.Select(c => c.InquilinoId).Distinct().ToList();
        var inquilinos = new Dictionary<string, string>();
        foreach (var iId in inquilinoIds)
        {
            var u = await userManager.FindByIdAsync(iId);
            if (u is not null) inquilinos[iId] = u.FullName;
        }

        var result = contratos
            .Select(c => MapToResponse(c, c.Plaza.NumeroPlaza, inquilinos.GetValueOrDefault(c.InquilinoId, "—")))
            .ToList();

        return Ok(ApiResponse<List<ContratoAlquilerResponse>>.Ok(result));
    }

    // GET /api/v1/contratos/mio  [INQUILINO]
    [Authorize(Roles = "INQUILINO")]
    [HttpGet("mio")]
    [ProducesResponseType(typeof(ApiResponse<ContratoAlquilerResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMio(CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        var contrato = await dbContext.ContratosAlquiler
            .AsNoTracking()
            .Include(c => c.Plaza)
            .FirstOrDefaultAsync(c => c.InquilinoId == userId
                                   && c.ParkingId == parkingId.Value
                                   && c.Estado == EstadoContrato.Activo, ct);

        if (contrato is null)
            return NotFound(ApiResponse.Fail("No tienes un contrato de alquiler activo."));

        var user = await userManager.FindByIdAsync(userId);
        return Ok(ApiResponse<ContratoAlquilerResponse>.Ok(
            MapToResponse(contrato, contrato.Plaza.NumeroPlaza, user?.FullName ?? "—")));
    }

    // GET /api/v1/contratos/{id}  [Authorize]
    [Authorize]
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ContratoAlquilerResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var userRole = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        var contrato = await dbContext.ContratosAlquiler
            .AsNoTracking()
            .Include(c => c.Plaza)
            .FirstOrDefaultAsync(c => c.Id == id && c.ParkingId == parkingId.Value, ct);

        if (contrato is null)
            return NotFound(ApiResponse.Fail("Contrato no encontrado."));

        if (!await CanAccess(contrato, userRole, userId, parkingId.Value, ct))
            return NotFound(ApiResponse.Fail("Contrato no encontrado."));

        var inquilino = await userManager.FindByIdAsync(contrato.InquilinoId);
        return Ok(ApiResponse<ContratoAlquilerResponse>.Ok(
            MapToResponse(contrato, contrato.Plaza.NumeroPlaza, inquilino?.FullName ?? "—")));
    }

    // PATCH /api/v1/contratos/{id}  [Authorize]
    [Authorize]
    [HttpPatch("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ContratoAlquilerResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateContratoRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var userRole = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        var contrato = await dbContext.ContratosAlquiler
            .Include(c => c.Plaza)
            .FirstOrDefaultAsync(c => c.Id == id && c.ParkingId == parkingId.Value, ct);

        if (contrato is null)
            return NotFound(ApiResponse.Fail("Contrato no encontrado."));

        if (contrato.Estado != EstadoContrato.Activo)
            return UnprocessableEntity(ApiResponse.Fail("Solo se pueden modificar contratos activos."));

        if (!await CanManage(contrato.Plaza, userRole, userId, parkingId.Value, ct))
            return Forbid();

        if (request.PrecioMensual.HasValue)
            contrato.PrecioMensual = request.PrecioMensual.Value;
        if (request.FechaFin.HasValue)
            contrato.FechaFin = request.FechaFin.Value.ToUniversalTime();
        if (request.NotasInternas is not null)
            contrato.NotasInternas = request.NotasInternas;

        await dbContext.SaveChangesAsync(ct);

        var inquilino = await userManager.FindByIdAsync(contrato.InquilinoId);
        return Ok(ApiResponse<ContratoAlquilerResponse>.Ok(
            MapToResponse(contrato, contrato.Plaza.NumeroPlaza, inquilino?.FullName ?? "—")));
    }

    // PATCH /api/v1/contratos/{id}/estado  [Authorize]
    [Authorize]
    [HttpPatch("{id:guid}/estado")]
    [ProducesResponseType(typeof(ApiResponse<ContratoAlquilerResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateEstado(
        Guid id,
        [FromBody] UpdateContratoEstadoRequest request,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var userRole = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        var contrato = await dbContext.ContratosAlquiler
            .Include(c => c.Plaza)
                .ThenInclude(p => p.Propietario)
            .FirstOrDefaultAsync(c => c.Id == id && c.ParkingId == parkingId.Value, ct);

        if (contrato is null)
            return NotFound(ApiResponse.Fail("Contrato no encontrado."));

        if (!await CanManage(contrato.Plaza, userRole, userId, parkingId.Value, ct))
            return Forbid();

        var nuevoEstado = request.Estado.ToUpperInvariant();

        if (contrato.Estado != EstadoContrato.Activo)
            return UnprocessableEntity(ApiResponse.Fail(
                $"No se puede cambiar el estado de un contrato '{contrato.Estado}'."));

        if (nuevoEstado is not (EstadoContrato.Finalizado or EstadoContrato.Cancelado))
            return UnprocessableEntity(ApiResponse.Fail(
                "Las transiciones permitidas son: ACTIVO → FINALIZADO o ACTIVO → CANCELADO."));

        contrato.Estado = nuevoEstado;
        contrato.Plaza.Estado = EstadoPlaza.Disponible;
        await dbContext.SaveChangesAsync(ct);

        var inquilino = await userManager.FindByIdAsync(contrato.InquilinoId);
        return Ok(ApiResponse<ContratoAlquilerResponse>.Ok(
            MapToResponse(contrato, contrato.Plaza.NumeroPlaza, inquilino?.FullName ?? "—")));
    }

    // PATCH /api/v1/contratos/{id}/metodo-pago  [PROPIETARIO, ADMIN, SUPER_ADMIN]
    [Authorize(Roles = "PROPIETARIO,ADMIN,SUPER_ADMIN")]
    [HttpPatch("{id:guid}/metodo-pago")]
    [ProducesResponseType(typeof(ApiResponse<ContratoAlquilerResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateMetodoPago(
        Guid id,
        [FromBody] ActualizarMetodoPagoRequest request,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var userRole = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        var contrato = await dbContext.ContratosAlquiler
            .Include(c => c.Plaza)
                .ThenInclude(p => p.Propietario)
            .FirstOrDefaultAsync(c => c.Id == id && c.ParkingId == parkingId.Value, ct);

        if (contrato is null)
            return NotFound(ApiResponse.Fail("Contrato no encontrado."));

        if (contrato.Estado != EstadoContrato.Activo)
            return UnprocessableEntity(ApiResponse.Fail("Solo se puede modificar el método de pago de contratos activos."));

        if (!await CanManage(contrato.Plaza, userRole, userId, parkingId.Value, ct))
            return Forbid();

        var metodo = request.MetodoPagoConfigurado.ToUpperInvariant();
        if (metodo is not ("EFECTIVO" or "BIZUM_PROPIETARIO" or "BIZUM_PARKING"))
            return UnprocessableEntity(ApiResponse.Fail("Método de pago no válido. Valores permitidos: EFECTIVO, BIZUM_PROPIETARIO, BIZUM_PARKING."));

        contrato.MetodoPagoConfigurado = metodo;
        await dbContext.SaveChangesAsync(ct);

        var inquilino = await userManager.FindByIdAsync(contrato.InquilinoId);
        return Ok(ApiResponse<ContratoAlquilerResponse>.Ok(
            MapToResponse(contrato, contrato.Plaza.NumeroPlaza, inquilino?.FullName ?? "—")));
    }

    // --- Helpers ---

    private async Task<bool> CanManage(
        PlazaParking plaza,
        string userRole,
        string userId,
        Guid parkingId,
        CancellationToken ct)
    {
        if (userRole is "SUPER_ADMIN" or "ADMIN") return true;

        if (userRole == "GESTOR") return plaza.DelegadaAGestor;

        if (userRole == "PROPIETARIO")
        {
            var perfil = await dbContext.Propietarios
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.UserId == userId && p.ParkingId == parkingId, ct);
            return perfil is not null && plaza.PropietarioId == perfil.Id;
        }

        return false;
    }

    private async Task<bool> CanAccess(
        ContratoAlquiler contrato,
        string userRole,
        string userId,
        Guid parkingId,
        CancellationToken ct)
    {
        if (userRole is "SUPER_ADMIN" or "ADMIN") return true;

        if (userRole == "INQUILINO") return contrato.InquilinoId == userId;

        if (userRole == "GESTOR") return contrato.Plaza.DelegadaAGestor;

        if (userRole == "PROPIETARIO")
        {
            var perfil = await dbContext.Propietarios
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.UserId == userId && p.ParkingId == parkingId, ct);
            return perfil is not null && contrato.Plaza.PropietarioId == perfil.Id;
        }

        return false;
    }

    private static ContratoAlquilerResponse MapToResponse(
        ContratoAlquiler c, string numeroPlaza, string nombreInquilino) =>
        new(c.Id, c.PlazaId, numeroPlaza, c.InquilinoId, nombreInquilino,
            c.SolicitudId, c.FechaInicio, c.FechaFin, c.PrecioMensual,
            c.Estado, c.MetodoPagoConfigurado, c.NotasInternas, c.CreatedAt);
}
