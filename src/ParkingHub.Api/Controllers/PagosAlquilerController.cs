using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingHub.Api.Models;
using ParkingHub.Application.Contracts;
using ParkingHub.Domain.Spots;
using ParkingHub.Infrastructure.Auth;
using ParkingHub.Infrastructure.Pdf;
using ParkingHub.Infrastructure.Persistence;
using QuestPDF.Fluent;
using System.Security.Claims;

namespace ParkingHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/pagos")]
public class PagosAlquilerController(
    AppDbContext dbContext,
    ICurrentParkingContext parkingContext,
    UserManager<ApplicationUser> userManager) : ControllerBase
{
    // POST /api/v1/pagos  [ADMIN, SUPER_ADMIN, GESTOR, PROPIETARIO]
    [Authorize(Roles = "ADMIN,SUPER_ADMIN,GESTOR,PROPIETARIO")]
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<PagoAlquilerResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create([FromBody] CrearPagoRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var contrato = await dbContext.ContratosAlquiler
            .Include(c => c.Plaza)
                .ThenInclude(p => p.Propietario)
            .FirstOrDefaultAsync(c => c.Id == request.ContratoId && c.ParkingId == parkingId.Value, ct);

        if (contrato is null)
            return NotFound(ApiResponse.Fail("Contrato no encontrado."));

        if (contrato.Estado != EstadoContrato.Activo)
            return UnprocessableEntity(ApiResponse.Fail("El contrato no está activo."));

        var userRole = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        if (!await CanCreatePago(contrato, userRole, userId, parkingId.Value, ct))
            return Forbid();

        var existe = await dbContext.PagosAlquiler
            .AnyAsync(p => p.ContratoId == request.ContratoId && p.Periodo == request.Periodo, ct);
        if (existe)
            return UnprocessableEntity(ApiResponse.Fail($"Ya existe un pago para el período {request.Periodo}."));

        var pago = new PagoAlquiler(Guid.NewGuid())
        {
            ParkingId = parkingId.Value,
            ContratoId = contrato.Id,
            InquilinoId = contrato.InquilinoId,
            Periodo = request.Periodo,
            Monto = contrato.PrecioMensual,
            Metodo = contrato.MetodoPagoConfigurado,
            Estado = EstadoPago.Pendiente,
            Notas = request.Notas
        };

        dbContext.PagosAlquiler.Add(pago);
        await dbContext.SaveChangesAsync(ct);

        var inquilino = await userManager.FindByIdAsync(contrato.InquilinoId);
        return CreatedAtAction(nameof(GetById),
            new { id = pago.Id, version = "1" },
            ApiResponse<PagoAlquilerResponse>.Ok(
                MapToResponse(pago, inquilino?.FullName ?? "—", contrato.Plaza.NumeroPlaza)));
    }

    // GET /api/v1/pagos  [Authorize]
    [Authorize]
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<PagoAlquilerResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] Guid? contratoId,
        [FromQuery] string? estado,
        [FromQuery] string? periodo,
        [FromQuery] string? metodo,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var userRole = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        var query = dbContext.PagosAlquiler
            .AsNoTracking()
            .Include(p => p.Contrato)
                .ThenInclude(c => c.Plaza)
            .Where(p => p.ParkingId == parkingId.Value);

        query = userRole switch
        {
            "INQUILINO" => query.Where(p => p.InquilinoId == userId),
            "PROPIETARIO" => query.Where(p => dbContext.Propietarios
                .Any(pr => pr.UserId == userId && pr.ParkingId == parkingId.Value && pr.Id == p.Contrato.Plaza.PropietarioId)),
            "GESTOR" => query.Where(p => p.Contrato.Plaza.DelegadaAGestor),
            _ => query
        };

        if (contratoId.HasValue)
            query = query.Where(p => p.ContratoId == contratoId.Value);
        if (!string.IsNullOrWhiteSpace(estado))
            query = query.Where(p => p.Estado == estado.ToUpperInvariant());
        if (!string.IsNullOrWhiteSpace(periodo))
            query = query.Where(p => p.Periodo == periodo);
        if (!string.IsNullOrWhiteSpace(metodo))
            query = query.Where(p => p.Metodo == metodo.ToUpperInvariant());

        var pagos = await query
            .OrderByDescending(p => p.Periodo)
            .ThenByDescending(p => p.CreatedAt)
            .ToListAsync(ct);

        var inquilinoIds = pagos.Select(p => p.InquilinoId).Distinct().ToList();
        var nombres = new Dictionary<string, string>();
        foreach (var iId in inquilinoIds)
        {
            var u = await userManager.FindByIdAsync(iId);
            if (u is not null) nombres[iId] = u.FullName;
        }

        var result = pagos
            .Select(p => MapToResponse(p, nombres.GetValueOrDefault(p.InquilinoId, "—"), p.Contrato.Plaza.NumeroPlaza))
            .ToList();

        return Ok(ApiResponse<List<PagoAlquilerResponse>>.Ok(result));
    }

    // GET /api/v1/pagos/{id}  [Authorize]
    [Authorize]
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<PagoAlquilerResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var userRole = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        var pago = await dbContext.PagosAlquiler
            .AsNoTracking()
            .Include(p => p.Contrato)
                .ThenInclude(c => c.Plaza)
                    .ThenInclude(pl => pl.Propietario)
            .FirstOrDefaultAsync(p => p.Id == id && p.ParkingId == parkingId.Value, ct);

        if (pago is null || !await CanAccessPago(pago, userRole, userId, parkingId.Value, ct))
            return NotFound(ApiResponse.Fail("Pago no encontrado."));

        var inquilino = await userManager.FindByIdAsync(pago.InquilinoId);
        return Ok(ApiResponse<PagoAlquilerResponse>.Ok(
            MapToResponse(pago, inquilino?.FullName ?? "—", pago.Contrato.Plaza.NumeroPlaza)));
    }

    // PATCH /api/v1/pagos/{id}/estado  [Authorize]
    [Authorize]
    [HttpPatch("{id:guid}/estado")]
    [ProducesResponseType(typeof(ApiResponse<PagoAlquilerResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateEstado(Guid id, [FromBody] ActualizarEstadoPagoRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var userRole = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        var pago = await dbContext.PagosAlquiler
            .Include(p => p.Contrato)
                .ThenInclude(c => c.Plaza)
                    .ThenInclude(pl => pl.Propietario)
            .FirstOrDefaultAsync(p => p.Id == id && p.ParkingId == parkingId.Value, ct);

        if (pago is null || !await CanAccessPago(pago, userRole, userId, parkingId.Value, ct))
            return NotFound(ApiResponse.Fail("Pago no encontrado."));

        var nuevoEstado = request.Estado.ToUpperInvariant();
        var (permitido, errorMsg) = ValidarTransicion(pago, nuevoEstado, userRole, userId, pago.Contrato.Plaza.Propietario?.UserId);

        if (!permitido)
        {
            if (errorMsg == "FORBIDDEN") return Forbid();
            return UnprocessableEntity(ApiResponse.Fail(errorMsg ?? "Transición no permitida."));
        }

        pago.Estado = nuevoEstado;

        if (nuevoEstado is EstadoPago.EntregadoPropietario or EstadoPago.Confirmado)
            pago.FechaPago = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(ct);

        var inquilino = await userManager.FindByIdAsync(pago.InquilinoId);
        return Ok(ApiResponse<PagoAlquilerResponse>.Ok(
            MapToResponse(pago, inquilino?.FullName ?? "—", pago.Contrato.Plaza.NumeroPlaza)));
    }

    // GET /api/v1/pagos/{id}/recibo  [Authorize]
    [Authorize]
    [HttpGet("{id:guid}/recibo")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GetRecibo(Guid id, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var userRole = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        var pago = await dbContext.PagosAlquiler
            .AsNoTracking()
            .Include(p => p.Contrato)
                .ThenInclude(c => c.Plaza)
                    .ThenInclude(pl => pl.Propietario)
            .Include(p => p.Contrato.Parking)
            .FirstOrDefaultAsync(p => p.Id == id && p.ParkingId == parkingId.Value, ct);

        if (pago is null || !await CanAccessPago(pago, userRole, userId, parkingId.Value, ct))
            return NotFound(ApiResponse.Fail("Pago no encontrado."));

        if (pago.Estado is not (EstadoPago.EnGarita or EstadoPago.EntregadoPropietario or EstadoPago.Confirmado))
            return UnprocessableEntity(ApiResponse.Fail("El recibo solo está disponible para pagos procesados (EN_GARITA, ENTREGADO_PROPIETARIO o CONFIRMADO)."));

        var inquilino = await userManager.FindByIdAsync(pago.InquilinoId);

        var document = new ReciboAlquilerDocument(new ReciboAlquilerData
        {
            NombreParking = pago.Contrato.Parking.Slug,
            NumeroPlaza = pago.Contrato.Plaza.NumeroPlaza,
            NombreInquilino = inquilino?.FullName ?? "—",
            Periodo = pago.Periodo,
            Monto = pago.Monto,
            Metodo = pago.Metodo,
            Estado = pago.Estado,
            FechaPago = pago.FechaPago,
            PagoId = pago.Id
        });

        var pdfBytes = document.GeneratePdf();
        return File(pdfBytes, "application/pdf", $"recibo-{pago.Id:N}.pdf");
    }

    // --- Helpers ---

    private (bool permitido, string? errorMsg) ValidarTransicion(
        PagoAlquiler pago, string nuevoEstado, string userRole, string userId, string? propietarioUserId)
    {
        return pago.Metodo switch
        {
            MetodoPago.Efectivo => nuevoEstado switch
            {
                EstadoPago.EnGarita when pago.Estado == EstadoPago.Pendiente =>
                    userRole is "GESTOR" or "ADMIN" or "SUPER_ADMIN"
                        ? (true, null)
                        : (false, "FORBIDDEN"),
                EstadoPago.EntregadoPropietario when pago.Estado == EstadoPago.EnGarita =>
                    userRole is "GESTOR" or "ADMIN" or "SUPER_ADMIN"
                        ? (true, null)
                        : (false, "FORBIDDEN"),
                _ => (false, $"Transición no permitida para EFECTIVO: {pago.Estado} → {nuevoEstado}.")
            },

            MetodoPago.BizumPropietario => nuevoEstado switch
            {
                EstadoPago.NotificadoPorInquilino when pago.Estado == EstadoPago.Pendiente =>
                    userRole == "INQUILINO" && pago.InquilinoId == userId
                        ? (true, null)
                        : (false, "FORBIDDEN"),
                EstadoPago.Confirmado when pago.Estado == EstadoPago.NotificadoPorInquilino =>
                    userRole is "ADMIN" or "SUPER_ADMIN" || (userRole == "PROPIETARIO" && userId == propietarioUserId)
                        ? (true, null)
                        : (false, "FORBIDDEN"),
                _ => (false, $"Transición no permitida para BIZUM_PROPIETARIO: {pago.Estado} → {nuevoEstado}.")
            },

            MetodoPago.BizumParking => nuevoEstado switch
            {
                EstadoPago.NotificadoPorInquilino when pago.Estado == EstadoPago.Pendiente =>
                    userRole == "INQUILINO" && pago.InquilinoId == userId
                        ? (true, null)
                        : (false, "FORBIDDEN"),
                EstadoPago.Confirmado when pago.Estado == EstadoPago.NotificadoPorInquilino =>
                    userRole is "GESTOR" or "ADMIN" or "SUPER_ADMIN"
                        ? (true, null)
                        : (false, "FORBIDDEN"),
                _ => (false, $"Transición no permitida para BIZUM_PARKING: {pago.Estado} → {nuevoEstado}.")
            },

            _ => (false, "Método de pago desconocido.")
        };
    }

    private async Task<bool> CanCreatePago(
        ContratoAlquiler contrato, string userRole, string userId, Guid parkingId, CancellationToken ct)
    {
        if (userRole is "SUPER_ADMIN" or "ADMIN") return true;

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

    private async Task<bool> CanAccessPago(
        PagoAlquiler pago, string userRole, string userId, Guid parkingId, CancellationToken ct)
    {
        if (userRole is "SUPER_ADMIN" or "ADMIN") return true;

        if (userRole == "INQUILINO") return pago.InquilinoId == userId;

        if (userRole == "GESTOR") return pago.Contrato.Plaza.DelegadaAGestor;

        if (userRole == "PROPIETARIO")
        {
            var perfil = await dbContext.Propietarios
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.UserId == userId && p.ParkingId == parkingId, ct);
            return perfil is not null && pago.Contrato.Plaza.PropietarioId == perfil.Id;
        }

        return false;
    }

    private static PagoAlquilerResponse MapToResponse(PagoAlquiler p, string nombreInquilino, string numeroPlaza) =>
        new(p.Id, p.ParkingId, p.ContratoId, p.InquilinoId, nombreInquilino, numeroPlaza,
            p.Periodo, p.Monto, p.Metodo, p.Estado, p.FechaPago, p.Notas, p.CreatedAt);
}
