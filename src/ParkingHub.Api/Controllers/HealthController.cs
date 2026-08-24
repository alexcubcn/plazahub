using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingHub.Api.Models;
using ParkingHub.Infrastructure.Persistence;

namespace ParkingHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class HealthController(AppDbContext dbContext) : ControllerBase
{
    /// <summary>Verifica el estado de la API y la conectividad con la base de datos.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<HealthStatus>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<HealthStatus>), StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var dbConnected = await CheckDatabaseAsync(ct);
        var status = new HealthStatus(
            dbConnected ? "healthy" : "unhealthy",
            dbConnected ? "connected" : "disconnected");

        if (!dbConnected)
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                ApiResponse<HealthStatus>.Fail(null!));

        return Ok(ApiResponse<HealthStatus>.Ok(status));
    }

    private async Task<bool> CheckDatabaseAsync(CancellationToken ct)
    {
        try
        {
            return await dbContext.Database.CanConnectAsync(ct);
        }
        catch
        {
            return false;
        }
    }

    public record HealthStatus(string Status, string Database);
}
