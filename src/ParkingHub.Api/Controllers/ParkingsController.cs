using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using ParkingHub.Api.Models;
using ParkingHub.Application.Contracts;
using ParkingHub.Domain.Parkings;
using ParkingHub.Domain.Spots;
using ParkingHub.Infrastructure.Persistence;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace ParkingHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/parkings")]
[Authorize(Roles = "SUPER_ADMIN")]
public partial class ParkingsController(
    AppDbContext dbContext,
    IMemoryCache cache,
    ICurrentParkingContext parkingContext) : ControllerBase
{
    [GeneratedRegex(@"^[a-z0-9][a-z0-9\-]*[a-z0-9]$|^[a-z0-9]$")]
    private static partial Regex SlugRegex();

    // GET /api/v1/parkings/current
    [HttpGet("current")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<ParkingCurrentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCurrent()
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var parking = await dbContext.Parkings
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == parkingId);

        if (parking is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var modulos = await dbContext.ModulosParking
            .AsNoTracking()
            .Where(m => m.ParkingId == parking.Id && m.Activo)
            .Select(m => m.Modulo)
            .ToListAsync();

        return Ok(ApiResponse<ParkingCurrentResponse>.Ok(
            new ParkingCurrentResponse(parking.Id, parking.Slug, modulos.ToArray(), parking.Plantas.ToArray())));
    }

    // POST /api/v1/parkings
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ParkingResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateParking([FromBody] CreateParkingRequest request)
    {
        var slug = request.Slug.ToLowerInvariant();

        if (!SlugRegex().IsMatch(slug))
            return UnprocessableEntity(ApiResponse.Fail("El subdominio solo puede contener letras minúsculas, números y guiones, y no puede empezar ni terminar en guion."));

        if (await dbContext.Parkings.AnyAsync(p => p.Slug == slug))
            return UnprocessableEntity(ApiResponse.Fail("Ya existe un parking con ese subdominio."));

        var parking = new Parking(Guid.NewGuid())
        {
            Slug = slug,
            DominioCustom = request.DominioCustom,
            Plan = request.Plan,
            AdminId = request.AdminId
        };

        dbContext.Parkings.Add(parking);
        await dbContext.SaveChangesAsync();

        cache.Remove($"parking_slug_{slug}");

        return CreatedAtAction(nameof(GetParkings), null, ApiResponse<ParkingResponse>.Ok(MapToResponse(parking)));
    }

    // GET /api/v1/parkings
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<ParkingResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetParkings()
    {
        var parkings = await dbContext.Parkings
            .AsNoTracking()
            .OrderBy(p => p.CreatedAt)
            .Select(p => MapToResponse(p))
            .ToListAsync();

        return Ok(ApiResponse<List<ParkingResponse>>.Ok(parkings));
    }

    // POST /api/v1/parkings/{parkingId}/modulos/{modulo}
    [HttpPost("{parkingId:guid}/modulos/{modulo}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ActivarModulo(Guid parkingId, string modulo)
    {
        if (!await dbContext.Parkings.AnyAsync(p => p.Id == parkingId))
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var moduloUpper = modulo.ToUpperInvariant();
        var existing = await dbContext.ModulosParking
            .FirstOrDefaultAsync(m => m.ParkingId == parkingId && m.Modulo == moduloUpper);

        if (existing is null)
        {
            dbContext.ModulosParking.Add(new ModuloParking(Guid.NewGuid())
            {
                ParkingId = parkingId,
                Modulo = moduloUpper,
                Activo = true
            });
        }
        else
        {
            existing.Activo = true;
        }

        await dbContext.SaveChangesAsync();
        return Ok(ApiResponse.Ok());
    }

    // DELETE /api/v1/parkings/{parkingId}/modulos/{modulo}
    [HttpDelete("{parkingId:guid}/modulos/{modulo}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DesactivarModulo(Guid parkingId, string modulo)
    {
        if (!await dbContext.Parkings.AnyAsync(p => p.Id == parkingId))
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var moduloUpper = modulo.ToUpperInvariant();
        var existing = await dbContext.ModulosParking
            .FirstOrDefaultAsync(m => m.ParkingId == parkingId && m.Modulo == moduloUpper);

        if (existing is not null)
        {
            existing.Activo = false;
            await dbContext.SaveChangesAsync();
        }

        return Ok(ApiResponse.Ok());
    }

    // POST /api/v1/parkings/{parkingId}/planos
    [HttpPost("{parkingId:guid}/planos")]
    [ProducesResponseType(typeof(ApiResponse<PlanoResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreatePlano(Guid parkingId, [FromBody] CreatePlanoRequest request)
    {
        if (!await dbContext.Parkings.AnyAsync(p => p.Id == parkingId))
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var existing = await dbContext.PlanosParking
            .FirstOrDefaultAsync(pl => pl.ParkingId == parkingId && pl.Planta == request.Planta);

        if (existing is not null)
            dbContext.PlanosParking.Remove(existing);

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var plano = new PlanoParking(Guid.NewGuid())
        {
            ParkingId = parkingId,
            Planta = request.Planta,
            UrlImagen = request.UrlImagen,
            SubidoPorId = userId
        };

        dbContext.PlanosParking.Add(plano);
        await dbContext.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPlanos), new { parkingId, version = "1" },
            ApiResponse<PlanoResponse>.Ok(MapPlano(plano)));
    }

    // GET /api/v1/parkings/{parkingId}/planos
    [HttpGet("{parkingId:guid}/planos")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<List<PlanoResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPlanos(Guid parkingId)
    {
        var planos = await dbContext.PlanosParking
            .AsNoTracking()
            .Where(pl => pl.ParkingId == parkingId)
            .OrderBy(pl => pl.Planta)
            .Select(pl => MapPlano(pl))
            .ToListAsync();

        return Ok(ApiResponse<List<PlanoResponse>>.Ok(planos));
    }

    // DELETE /api/v1/parkings/{parkingId}/planos/{planoId}
    [HttpDelete("{parkingId:guid}/planos/{planoId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePlano(Guid parkingId, Guid planoId)
    {
        var plano = await dbContext.PlanosParking
            .FirstOrDefaultAsync(pl => pl.Id == planoId && pl.ParkingId == parkingId);

        if (plano is null)
            return NotFound(ApiResponse.Fail("Plano no encontrado."));

        dbContext.PlanosParking.Remove(plano);
        await dbContext.SaveChangesAsync();
        return NoContent();
    }

    private static ParkingResponse MapToResponse(Parking p) =>
        new(p.Id, p.Slug, p.DominioCustom, p.Plan, p.AdminId, p.CreatedAt, p.UpdatedAt);

    private static PlanoResponse MapPlano(PlanoParking pl) =>
        new(pl.Id, pl.ParkingId, pl.Planta, pl.UrlImagen, pl.SubidoPorId, pl.CreatedAt);
}
