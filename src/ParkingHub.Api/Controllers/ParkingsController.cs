using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using ParkingHub.Api.Models;
using ParkingHub.Application.Contracts;
using ParkingHub.Domain.Auth;
using ParkingHub.Domain.Parkings;
using ParkingHub.Domain.Spots;
using ParkingHub.Infrastructure.Email;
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
    ICurrentParkingContext parkingContext,
    IEmailService emailService,
    IConfiguration configuration,
    ILogger<ParkingsController> logger) : ControllerBase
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
            new ParkingCurrentResponse(parking.Id, parking.Slug, modulos.ToArray(), parking.Plantas.ToArray(),
                parking.AlturaMaximaMetros, parking.AnchoMaximoMetros,
                parking.PrefijoPlaza, parking.SeparadorPlaza, parking.DigitosPlaza)));
    }

    // PATCH /api/v1/parkings/current  [ADMIN]
    [HttpPatch("current")]
    [Authorize(Roles = "ADMIN")]
    [ProducesResponseType(typeof(ApiResponse<ParkingCurrentResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateCurrentParking(
        [FromBody] UpdateParkingFisicaRequest request,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var parking = await dbContext.Parkings.FirstOrDefaultAsync(p => p.Id == parkingId, ct);
        if (parking is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        if (request.AlturaMaximaMetros.HasValue) parking.AlturaMaximaMetros = request.AlturaMaximaMetros;
        if (request.AnchoMaximoMetros.HasValue) parking.AnchoMaximoMetros = request.AnchoMaximoMetros;
        if (request.Plantas is not null && request.Plantas.Count > 0) parking.Plantas = request.Plantas;
        if (request.PrefijoPlaza is not null) parking.PrefijoPlaza = request.PrefijoPlaza == "" ? null : request.PrefijoPlaza;
        if (request.SeparadorPlaza is not null) parking.SeparadorPlaza = request.SeparadorPlaza == "" ? null : request.SeparadorPlaza;
        if (request.DigitosPlaza.HasValue) parking.DigitosPlaza = request.DigitosPlaza.Value;

        await dbContext.SaveChangesAsync(ct);
        cache.Remove($"parking_slug_{parking.Slug}");

        var modulos = await dbContext.ModulosParking
            .Where(m => m.ParkingId == parking.Id && m.Activo)
            .Select(m => m.Modulo)
            .ToListAsync(ct);

        return Ok(ApiResponse<ParkingCurrentResponse>.Ok(
            new ParkingCurrentResponse(parking.Id, parking.Slug, modulos.ToArray(), parking.Plantas.ToArray(),
                parking.AlturaMaximaMetros, parking.AnchoMaximoMetros,
                parking.PrefijoPlaza, parking.SeparadorPlaza, parking.DigitosPlaza)));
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
            AdminId = null
        };

        dbContext.Parkings.Add(parking);

        // Create admin invitation
        var inviterId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        var token = Guid.NewGuid();
        var invitation = new InvitacionRegistro(Guid.NewGuid())
        {
            EmailDestino = request.AdminEmail,
            RolDestino = "ADMIN",
            ParkingId = parking.Id,
            InvitadoPorId = inviterId,
            Token = token,
            ExpiraEn = DateTime.UtcNow.AddHours(72)
        };
        dbContext.InvitacionesRegistro.Add(invitation);
        await dbContext.SaveChangesAsync();

        cache.Remove($"parking_slug_{slug}");

        var frontendUrl = configuration["Frontend:BaseUrl"] ?? "https://aparkio.com";
        var email = InvitationEmailBuilder.Build(
            request.AdminEmail,
            "ADMIN",
            "Aparkio",
            invitation.ExpiraEn,
            frontendUrl,
            token);
        try { await emailService.SendAsync(email, HttpContext.RequestAborted); }
        catch (Exception ex) { logger.LogWarning(ex, "Email de invitación de admin no enviado — continuando."); }

        var response = new ParkingResponse(
            parking.Id, parking.Slug, parking.DominioCustom, parking.Plan,
            parking.Estado, request.AdminEmail, true, [], parking.CreatedAt, parking.UpdatedAt);

        return CreatedAtAction(nameof(GetParkings), null, ApiResponse<ParkingResponse>.Ok(response));
    }

    // GET /api/v1/parkings
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<ParkingResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetParkings()
    {
        var parkings = await dbContext.Parkings
            .AsNoTracking()
            .OrderBy(p => p.CreatedAt)
            .ToListAsync();

        var parkingIds = parkings.Select(p => p.Id).ToList();
        var adminUserIds = parkings.Where(p => p.AdminId != null).Select(p => p.AdminId!).Distinct().ToList();

        // Active modules per parking
        var modulosByParking = await dbContext.ModulosParking
            .AsNoTracking()
            .Where(m => parkingIds.Contains(m.ParkingId) && m.Activo)
            .GroupBy(m => m.ParkingId)
            .ToDictionaryAsync(g => g.Key, g => g.Select(m => m.Modulo).ToArray());

        // Pending ADMIN invitations
        var pendingInvitations = await dbContext.InvitacionesRegistro
            .AsNoTracking()
            .Where(i => parkingIds.Contains(i.ParkingId)
                     && i.RolDestino == "ADMIN"
                     && i.UsadoEn == null
                     && i.ExpiraEn > DateTime.UtcNow)
            .Select(i => new { i.ParkingId, i.EmailDestino })
            .ToListAsync();

        // Admin emails for parkings with active admin
        var adminEmails = adminUserIds.Any()
            ? await dbContext.Users
                .AsNoTracking()
                .Where(u => adminUserIds.Contains(u.Id))
                .Select(u => new { u.Id, u.Email })
                .ToDictionaryAsync(u => u.Id, u => u.Email)
            : new Dictionary<string, string?>();

        var pendingByParking = pendingInvitations
            .GroupBy(i => i.ParkingId)
            .ToDictionary(g => g.Key, g => g.First().EmailDestino);

        var responses = parkings.Select(p =>
        {
            string? adminEmail = null;
            bool pendiente = false;

            if (p.AdminId != null && adminEmails.TryGetValue(p.AdminId, out var ae))
                adminEmail = ae;
            else if (pendingByParking.TryGetValue(p.Id, out var pe))
            {
                adminEmail = pe;
                pendiente = true;
            }

            var modulos = modulosByParking.TryGetValue(p.Id, out var m) ? m : [];

            return new ParkingResponse(
                p.Id, p.Slug, p.DominioCustom, p.Plan,
                p.Estado, adminEmail, pendiente, modulos, p.CreatedAt, p.UpdatedAt);
        }).ToList();

        return Ok(ApiResponse<List<ParkingResponse>>.Ok(responses));
    }

    // PATCH /api/v1/parkings/{parkingId}/estado
    [HttpPatch("{parkingId:guid}/estado")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateEstado(Guid parkingId, [FromBody] UpdateParkingEstadoRequest request)
    {
        var estado = request.Estado.ToUpperInvariant();
        if (estado != "ACTIVO" && estado != "INACTIVO")
            return UnprocessableEntity(ApiResponse.Fail("Estado no válido. Usa ACTIVO o INACTIVO."));

        var parking = await dbContext.Parkings.FirstOrDefaultAsync(p => p.Id == parkingId);
        if (parking is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        parking.Estado = estado;
        await dbContext.SaveChangesAsync();

        cache.Remove($"parking_slug_{parking.Slug}");

        return Ok(ApiResponse.Ok());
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

    private static PlanoResponse MapPlano(PlanoParking pl) =>
        new(pl.Id, pl.ParkingId, pl.Planta, pl.UrlImagen, pl.SubidoPorId, pl.CreatedAt);
}
