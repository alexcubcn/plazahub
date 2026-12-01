using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingHub.Api.Models;
using ParkingHub.Application.Contracts;
using ParkingHub.Domain.Auth;
using ParkingHub.Domain.Spots;
using ParkingHub.Infrastructure.Auth;
using ParkingHub.Infrastructure.Email;
using ParkingHub.Infrastructure.Persistence;
using System.Security.Claims;

namespace ParkingHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/propietarios")]
[Authorize]
public class PropietariosController(
    AppDbContext dbContext,
    UserManager<ApplicationUser> userManager,
    IEmailService emailService,
    ICurrentParkingContext parkingContext,
    IConfiguration configuration,
    ILogger<PropietariosController> logger) : ControllerBase
{
    // POST /api/v1/propietarios
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<PropietarioResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create([FromBody] CreatePropietarioRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId!.Value;

        if (await dbContext.Propietarios.AnyAsync(p => p.ParkingId == parkingId && p.Nif == request.Nif, ct))
            return UnprocessableEntity(ApiResponse.Fail("Ya existe un propietario con ese NIF en este parking."));

        if (await dbContext.Propietarios.AnyAsync(p => p.ParkingId == parkingId && p.Email == request.Email, ct))
            return UnprocessableEntity(ApiResponse.Fail("Ya existe un propietario con ese email en este parking."));

        var existingUser = await userManager.FindByEmailAsync(request.Email);
        string? userId = existingUser?.Id;

        var propietario = new PropietarioProfile(Guid.NewGuid())
        {
            ParkingId = parkingId,
            UserId = userId,
            NombreCompleto = request.NombreCompleto,
            Nif = request.Nif,
            Telefono = request.Telefono,
            Email = request.Email,
            Iban = request.Iban,
            Direccion = request.Direccion,
            Notas = request.Notas
        };

        dbContext.Propietarios.Add(propietario);

        if (userId is null)
        {
            var inviterId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var token = Guid.NewGuid();
            var invitation = new InvitacionRegistro(Guid.NewGuid())
            {
                EmailDestino = request.Email,
                RolDestino = "PROPIETARIO",
                ParkingId = parkingId,
                InvitadoPorId = inviterId,
                Token = token,
                ExpiraEn = DateTime.UtcNow.AddHours(72)
            };
            dbContext.InvitacionesRegistro.Add(invitation);

            await dbContext.SaveChangesAsync(ct);

            var inviter = await userManager.FindByIdAsync(inviterId);
            var frontendUrl = configuration["Frontend:BaseUrl"] ?? "https://aparkio.com";
            var email = InvitationEmailBuilder.Build(
                request.Email, "PROPIETARIO", inviter?.FullName ?? "Administrador",
                invitation.ExpiraEn, frontendUrl, token);
            try { await emailService.SendAsync(email, ct); }
            catch (Exception ex) { logger.LogWarning(ex, "Email de invitación a propietario no enviado — continuando."); }
        }
        else
        {
            await dbContext.SaveChangesAsync(ct);
        }

        return CreatedAtAction(nameof(GetById), new { id = propietario.Id, version = "1" },
            ApiResponse<PropietarioResponse>.Ok(MapToResponse(propietario, 0)));
    }

    // GET /api/v1/propietarios
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<PropietarioSummaryResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId!.Value;

        var propietarios = await dbContext.Propietarios
            .AsNoTracking()
            .Where(p => p.ParkingId == parkingId)
            .OrderBy(p => p.NombreCompleto)
            .Select(p => new
            {
                p.Id, p.NombreCompleto, p.Nif, p.Email, p.Telefono, p.UserId,
                NumPlazas = dbContext.PlazasParking.Count(s => s.PropietarioId == p.Id)
            })
            .ToListAsync(ct);

        var result = propietarios.Select(p => new PropietarioSummaryResponse(
            p.Id, p.NombreCompleto, p.Nif, p.Email, p.Telefono,
            p.NumPlazas, p.UserId != null)).ToList();

        return Ok(ApiResponse<List<PropietarioSummaryResponse>>.Ok(result));
    }

    // GET /api/v1/propietarios/me
    [Authorize(Roles = "PROPIETARIO")]
    [HttpGet("me")]
    [ProducesResponseType(typeof(ApiResponse<PropietarioResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMe(CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var propietario = await dbContext.Propietarios
            .AsNoTracking()
            .Include(p => p.Plazas)
            .FirstOrDefaultAsync(p => p.UserId == userId, ct);

        if (propietario is null)
            return NotFound(ApiResponse.Fail("Perfil de propietario no encontrado."));

        var response = MapToResponse(propietario, propietario.Plazas.Count) with { Notas = null };
        return Ok(ApiResponse<PropietarioResponse>.Ok(response));
    }

    // GET /api/v1/propietarios/{id}
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<PropietarioResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId!.Value;
        var propietario = await dbContext.Propietarios
            .AsNoTracking()
            .Include(p => p.Plazas)
            .FirstOrDefaultAsync(p => p.Id == id && p.ParkingId == parkingId, ct);

        if (propietario is null)
            return NotFound(ApiResponse.Fail("Propietario no encontrado."));

        return Ok(ApiResponse<PropietarioResponse>.Ok(MapToResponse(propietario, propietario.Plazas.Count)));
    }

    // PUT /api/v1/propietarios/{id}
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<PropietarioResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePropietarioRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId!.Value;
        var propietario = await dbContext.Propietarios
            .Include(p => p.Plazas)
            .FirstOrDefaultAsync(p => p.Id == id && p.ParkingId == parkingId, ct);

        if (propietario is null)
            return NotFound(ApiResponse.Fail("Propietario no encontrado."));

        if (await dbContext.Propietarios.AnyAsync(
                p => p.ParkingId == parkingId && p.Nif == request.Nif && p.Id != id, ct))
            return UnprocessableEntity(ApiResponse.Fail("Ya existe un propietario con ese NIF en este parking."));

        propietario.NombreCompleto = request.NombreCompleto;
        propietario.Nif = request.Nif;
        propietario.Telefono = request.Telefono;
        propietario.Email = request.Email;
        propietario.Iban = request.Iban;
        propietario.Direccion = request.Direccion;
        propietario.Notas = request.Notas;

        await dbContext.SaveChangesAsync(ct);
        return Ok(ApiResponse<PropietarioResponse>.Ok(MapToResponse(propietario, propietario.Plazas.Count)));
    }

    // PUT /api/v1/propietarios/me
    [Authorize(Roles = "PROPIETARIO")]
    [HttpPut("me")]
    [ProducesResponseType(typeof(ApiResponse<PropietarioResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateMe([FromBody] UpdatePropietarioMeRequest request, CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var propietario = await dbContext.Propietarios
            .Include(p => p.Plazas)
            .FirstOrDefaultAsync(p => p.UserId == userId, ct);

        if (propietario is null)
            return NotFound(ApiResponse.Fail("Perfil de propietario no encontrado."));

        propietario.Telefono = request.Telefono;
        propietario.Iban = request.Iban;
        propietario.Direccion = request.Direccion;

        await dbContext.SaveChangesAsync(ct);
        var response = MapToResponse(propietario, propietario.Plazas.Count) with { Notas = null };
        return Ok(ApiResponse<PropietarioResponse>.Ok(response));
    }

    // DELETE /api/v1/propietarios/{id}
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId!.Value;
        var propietario = await dbContext.Propietarios
            .Include(p => p.Plazas)
            .FirstOrDefaultAsync(p => p.Id == id && p.ParkingId == parkingId, ct);

        if (propietario is null)
            return NotFound(ApiResponse.Fail("Propietario no encontrado."));

        if (propietario.Plazas.Count > 0)
            return UnprocessableEntity(ApiResponse.Fail("No se puede eliminar un propietario con plazas activas."));

        dbContext.Propietarios.Remove(propietario);
        await dbContext.SaveChangesAsync(ct);
        return NoContent();
    }

    private static PropietarioResponse MapToResponse(PropietarioProfile p, int numPlazas) =>
        new(p.Id, p.ParkingId, p.UserId, p.NombreCompleto, p.Nif, p.Telefono, p.Email,
            p.Iban, p.Direccion, p.Notas, numPlazas, p.UserId != null, p.CreatedAt, p.UpdatedAt);
}
