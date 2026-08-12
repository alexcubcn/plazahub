using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using PlazaHub.Api.Models;
using PlazaHub.Application.Contracts;
using PlazaHub.Domain.Parkings;
using PlazaHub.Infrastructure.Persistence;
using System.Text.RegularExpressions;

namespace PlazaHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/parkings")]
[Authorize(Roles = "SUPER_ADMIN")]
public partial class ParkingsController(AppDbContext dbContext, IMemoryCache cache) : ControllerBase
{
    [GeneratedRegex(@"^[a-z0-9][a-z0-9\-]*[a-z0-9]$|^[a-z0-9]$")]
    private static partial Regex SlugRegex();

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

    private static ParkingResponse MapToResponse(Parking p) =>
        new(p.Id, p.Slug, p.DominioCustom, p.Plan, p.AdminId, p.CreatedAt, p.UpdatedAt);
}
