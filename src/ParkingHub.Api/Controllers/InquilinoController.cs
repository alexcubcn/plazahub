using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingHub.Api.Models;
using ParkingHub.Application.Contracts;
using ParkingHub.Domain.Spots;
using ParkingHub.Infrastructure.Persistence;
using System.Security.Claims;

namespace ParkingHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inquilino")]
[Authorize(Roles = "INQUILINO,ADMIN,SUPER_ADMIN")]
public class InquilinoController(AppDbContext dbContext, ICurrentParkingContext parkingContext) : ControllerBase
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    // GET /api/v1/inquilino/mi-contrato
    [HttpGet("mi-contrato")]
    [ProducesResponseType(typeof(ApiResponse<MiContratoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMiContrato(CancellationToken ct)
    {
        var contrato = await dbContext.ContratosAlquiler
            .Include(c => c.Plaza)
                .ThenInclude(p => p.Propietario)
            .Include(c => c.Plaza)
                .ThenInclude(p => p.Caracteristicas)
            .FirstOrDefaultAsync(c =>
                c.ParkingId == parkingContext.ParkingId &&
                c.InquilinoId == UserId &&
                c.Estado == EstadoContrato.Activo, ct);

        if (contrato is null)
            return NotFound(ApiResponse<object>.Fail("No tienes un contrato activo."));

        var dto = new MiContratoDto(
            Id: contrato.Id,
            PlazaNumero: contrato.Plaza.NumeroPlaza,
            Planta: contrato.Plaza.Caracteristicas?.Planta,
            PropietarioNombre: contrato.Plaza.Propietario.NombreCompleto,
            FechaInicio: contrato.FechaInicio,
            FechaFin: contrato.FechaFin,
            ImporteMensual: contrato.PrecioMensual,
            MetodoPago: contrato.MetodoPagoConfigurado,
            Estado: contrato.Estado
        );

        return Ok(ApiResponse<MiContratoDto>.Ok(dto));
    }
}

public record MiContratoDto(
    Guid Id,
    string PlazaNumero,
    int? Planta,
    string PropietarioNombre,
    DateTime FechaInicio,
    DateTime? FechaFin,
    decimal ImporteMensual,
    string MetodoPago,
    string Estado
);
