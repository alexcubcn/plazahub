using System.Security.Claims;
using System.Text.Json;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingHub.Api.Models;
using ParkingHub.Application.Contracts;
using ParkingHub.Domain.Parkings;
using ParkingHub.Infrastructure.Persistence;

namespace ParkingHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/parkings/{parkingId:guid}/configuracion-turnos")]
[Authorize(Roles = "ADMIN,GESTOR,SUPER_ADMIN")]
public class ConfiguracionTurnosController(
    AppDbContext dbContext,
    ICurrentParkingContext parkingContext) : ControllerBase
{
    // GET /api/v1/parkings/{parkingId}/configuracion-turnos
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<ConfiguracionTurnosResponse?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetConfiguracion(Guid parkingId)
    {
        if (!IsParkingAuthorized(parkingId))
            return Forbid();

        var config = await dbContext.ConfiguracionesTurnos
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.ParkingId == parkingId);

        return Ok(ApiResponse<ConfiguracionTurnosResponse?>.Ok(config is null ? null : MapToResponse(config)));
    }

    // PUT /api/v1/parkings/{parkingId}/configuracion-turnos
    [HttpPut]
    [ProducesResponseType(typeof(ApiResponse<ConfiguracionTurnosResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpsertConfiguracion(Guid parkingId, [FromBody] UpsertConfiguracionTurnosRequest request)
    {
        if (!IsParkingAuthorized(parkingId))
            return Forbid();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var existing = await dbContext.ConfiguracionesTurnos
            .FirstOrDefaultAsync(c => c.ParkingId == parkingId);

        var horariosJson = JsonSerializer.Serialize(request.Horarios);

        if (existing is null)
        {
            existing = new ConfiguracionTurnos(Guid.NewGuid())
            {
                ParkingId = parkingId,
                NumTurnos = request.NumTurnos,
                HorariosJson = horariosJson
            };
            if (request.MaxDiasAntelacion.HasValue)
            {
                existing.MaxDiasAntelacion = request.MaxDiasAntelacion.Value;
                existing.MaxDiasAntelacionActualizadoPorId = userId;
                existing.MaxDiasAntelacionActualizadoEn = DateTime.UtcNow;
            }
            dbContext.ConfiguracionesTurnos.Add(existing);
        }
        else
        {
            existing.NumTurnos = request.NumTurnos;
            existing.HorariosJson = horariosJson;
            if (request.MaxDiasAntelacion.HasValue &&
                request.MaxDiasAntelacion.Value != existing.MaxDiasAntelacion)
            {
                existing.MaxDiasAntelacion = request.MaxDiasAntelacion.Value;
                existing.MaxDiasAntelacionActualizadoPorId = userId;
                existing.MaxDiasAntelacionActualizadoEn = DateTime.UtcNow;
            }
        }

        await dbContext.SaveChangesAsync();
        return Ok(ApiResponse<ConfiguracionTurnosResponse>.Ok(MapToResponse(existing)));
    }

    private bool IsParkingAuthorized(Guid parkingId)
    {
        if (User.IsInRole("SUPER_ADMIN"))
            return true;

        if (parkingContext.ParkingId.HasValue)
            return parkingContext.ParkingId == parkingId;

        var claimVal = User.FindFirst("parking_id")?.Value;
        return claimVal != null && Guid.TryParse(claimVal, out var jwtParkingId) && jwtParkingId == parkingId;
    }

    private static ConfiguracionTurnosResponse MapToResponse(ConfiguracionTurnos c)
    {
        var horarios = string.IsNullOrWhiteSpace(c.HorariosJson)
            ? []
            : JsonSerializer.Deserialize<List<HorarioTurnoDto>>(c.HorariosJson) ?? [];
        return new(c.Id, c.ParkingId, c.NumTurnos, horarios,
            c.MaxDiasAntelacion,
            c.MaxDiasAntelacionActualizadoPorId,
            c.MaxDiasAntelacionActualizadoEn,
            c.CreatedAt, c.UpdatedAt);
    }
}
