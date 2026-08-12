using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlazaHub.Api.Models;
using PlazaHub.Application.Contracts;
using PlazaHub.Domain.Parkings;
using PlazaHub.Infrastructure.Persistence;

namespace PlazaHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/parkings/{parkingId:guid}/configuracion-turnos")]
[Authorize(Roles = "ADMIN,SUPER_ADMIN")]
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

        var existing = await dbContext.ConfiguracionesTurnos
            .FirstOrDefaultAsync(c => c.ParkingId == parkingId);

        if (existing is null)
        {
            existing = new ConfiguracionTurnos(Guid.NewGuid())
            {
                ParkingId = parkingId,
                NumTurnos = request.NumTurnos,
                HorariosJson = request.HorariosJson
            };
            dbContext.ConfiguracionesTurnos.Add(existing);
        }
        else
        {
            existing.NumTurnos = request.NumTurnos;
            existing.HorariosJson = request.HorariosJson;
        }

        await dbContext.SaveChangesAsync();
        return Ok(ApiResponse<ConfiguracionTurnosResponse>.Ok(MapToResponse(existing)));
    }

    private bool IsParkingAuthorized(Guid parkingId)
    {
        if (User.IsInRole("SUPER_ADMIN"))
            return true;

        return parkingContext.ParkingId == parkingId;
    }

    private static ConfiguracionTurnosResponse MapToResponse(ConfiguracionTurnos c) =>
        new(c.Id, c.ParkingId, c.NumTurnos, c.HorariosJson, c.CreatedAt, c.UpdatedAt);
}
