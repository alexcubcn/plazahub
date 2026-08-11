using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlazaHub.Api.Models;
using PlazaHub.Infrastructure.Persistence;
using System.Security.Claims;

namespace PlazaHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/spots")]
[Authorize]
public class SpotsController(AppDbContext dbContext) : ControllerBase
{
    // POST /api/v1/spots/{spotId}/delegate
    [Authorize(Roles = "PROPIETARIO,ADMIN,SUPER_ADMIN")]
    [HttpPost("{spotId:guid}/delegate")]
    [ProducesResponseType(typeof(ApiResponse<DelegationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delegate(Guid spotId, CancellationToken ct)
    {
        var spot = await dbContext.PlazasParking.FirstOrDefaultAsync(p => p.Id == spotId, ct);
        if (spot is null)
            return NotFound(ApiResponse<object>.Fail("Plaza no encontrada."));

        if (!CanManageSpot(spot.PropietarioId, spot.ParkingId))
            return StatusCode(403, ApiResponse<object>.Fail("No tienes permiso sobre esta plaza."));

        spot.DelegadaAGestor = true;
        await dbContext.SaveChangesAsync(ct);

        return Ok(ApiResponse<DelegationResponse>.Ok(new DelegationResponse(spotId, true)));
    }

    // DELETE /api/v1/spots/{spotId}/delegate
    [Authorize(Roles = "PROPIETARIO,ADMIN,SUPER_ADMIN")]
    [HttpDelete("{spotId:guid}/delegate")]
    [ProducesResponseType(typeof(ApiResponse<DelegationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Undelegate(Guid spotId, CancellationToken ct)
    {
        var spot = await dbContext.PlazasParking.FirstOrDefaultAsync(p => p.Id == spotId, ct);
        if (spot is null)
            return NotFound(ApiResponse<object>.Fail("Plaza no encontrada."));

        if (!CanManageSpot(spot.PropietarioId, spot.ParkingId))
            return StatusCode(403, ApiResponse<object>.Fail("No tienes permiso sobre esta plaza."));

        spot.DelegadaAGestor = false;
        await dbContext.SaveChangesAsync(ct);

        return Ok(ApiResponse<DelegationResponse>.Ok(new DelegationResponse(spotId, false)));
    }

    private bool CanManageSpot(string spotOwnerId, Guid spotParkingId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var role = User.FindFirstValue(ClaimTypes.Role);
        var parkingIdClaim = User.FindFirstValue("parking_id");

        if (role is "SUPER_ADMIN") return true;
        if (role is "ADMIN" && parkingIdClaim == spotParkingId.ToString()) return true;
        if (role is "PROPIETARIO" && userId == spotOwnerId) return true;

        return false;
    }
}

public record DelegationResponse(Guid SpotId, bool DelegadaAGestor);
