using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingHub.Api.Models;
using ParkingHub.Application.Contracts;
using ParkingHub.Domain.Auth;
using ParkingHub.Infrastructure.Auth;
using ParkingHub.Infrastructure.Email;
using ParkingHub.Infrastructure.Persistence;
using System.Security.Claims;

namespace ParkingHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/invitations")]
public class InvitationsController(
    AppDbContext dbContext,
    UserManager<ApplicationUser> userManager,
    ITokenService tokenService,
    IEmailService emailService,
    IConfiguration configuration,
    ILogger<InvitationsController> logger) : ControllerBase
{
    private static readonly string[] AllowedRoles = ["ADMIN", "GESTOR", "VIGILANTE", "PROPIETARIO", "INQUILINO"];
    private readonly int _refreshTokenExpiryDays =
        int.Parse(configuration["Jwt:RefreshTokenExpiryDays"] ?? "30");

    // GET /api/v1/invitations/validate/{token}
    [HttpGet("validate/{token:guid}")]
    [ProducesResponseType(typeof(ApiResponse<InvitationDetailsResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Validate(Guid token, CancellationToken ct)
    {
        var invitation = await dbContext.InvitacionesRegistro
            .FirstOrDefaultAsync(i => i.Token == token, ct);

        if (invitation is null)
            return BadRequest(ApiResponse<object>.Fail("La invitación no existe."));
        if (invitation.IsUsed)
            return BadRequest(ApiResponse<object>.Fail("Esta invitación ya ha sido utilizada."));
        if (invitation.IsExpired)
            return BadRequest(ApiResponse<object>.Fail("La invitación ha expirado."));

        var invitedBy = await userManager.FindByIdAsync(invitation.InvitadoPorId);

        return Ok(ApiResponse<InvitationDetailsResponse>.Ok(new InvitationDetailsResponse(
            invitation.EmailDestino,
            invitation.RolDestino,
            invitedBy?.FullName ?? "Administrador",
            invitation.ExpiraEn)));
    }

    // POST /api/v1/invitations
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<InvitationCreatedResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateInvitationRequest request, CancellationToken ct)
    {
        if (!AllowedRoles.Contains(request.RolDestino))
            return BadRequest(ApiResponse<object>.Fail("No se puede invitar con este rol."));

        // Invalidate previous active invitation for same email + parking
        var previous = await dbContext.InvitacionesRegistro
            .Where(i => i.EmailDestino == request.EmailDestino
                     && i.ParkingId == request.ParkingId
                     && i.UsadoEn == null
                     && i.ExpiraEn > DateTime.UtcNow)
            .ToListAsync(ct);
        foreach (var p in previous)
            p.ExpiraEn = DateTime.UtcNow.AddSeconds(-1);

        var inviterId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        var inviter = await userManager.FindByIdAsync(inviterId);

        var newToken = Guid.NewGuid();
        var newId = Guid.NewGuid();
        var invitation = new InvitacionRegistro(newId)
        {
            EmailDestino = request.EmailDestino,
            RolDestino = request.RolDestino,
            ParkingId = request.ParkingId,
            InvitadoPorId = inviterId,
            Token = newToken,
            ExpiraEn = DateTime.UtcNow.AddHours(72)
        };
        dbContext.InvitacionesRegistro.Add(invitation);
        await dbContext.SaveChangesAsync(ct);

        var frontendUrl = configuration["Frontend:BaseUrl"] ?? "https://aparkio.com";
        var email = InvitationEmailBuilder.Build(
            invitation.EmailDestino,
            invitation.RolDestino,
            inviter?.FullName ?? "Administrador",
            invitation.ExpiraEn,
            frontendUrl,
            newToken);
        try { await emailService.SendAsync(email, ct); }
        catch (Exception ex) { logger.LogWarning(ex, "Email de invitación no enviado — continuando."); }

        return CreatedAtAction(nameof(Validate), new { token = newToken, version = "1" },
            ApiResponse<InvitationCreatedResponse>.Ok(new InvitationCreatedResponse(
                invitation.Id,
                invitation.EmailDestino,
                invitation.RolDestino,
                invitation.ExpiraEn)));
    }

    // POST /api/v1/invitations/accept
    [HttpPost("accept")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Accept([FromBody] AcceptInvitationRequest request, CancellationToken ct)
    {
        if (request.Password != request.ConfirmPassword)
            return BadRequest(ApiResponse<object>.Fail("Las contraseñas no coinciden."));

        var invitation = await dbContext.InvitacionesRegistro
            .FirstOrDefaultAsync(i => i.Token == request.Token, ct);

        if (invitation is null || !invitation.IsValid)
            return BadRequest(ApiResponse<object>.Fail(
                invitation?.IsUsed == true
                    ? "Esta invitación ya ha sido utilizada."
                    : "La invitación ha expirado o no existe."));

        var user = new ApplicationUser
        {
            UserName = invitation.EmailDestino,
            Email = invitation.EmailDestino,
            FullName = request.FullName,
            ParkingId = invitation.ParkingId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            var error = createResult.Errors.FirstOrDefault()?.Description
                ?? "Error al crear la cuenta.";
            if (error.Contains("Password"))
                error = "La contraseña no cumple los requisitos mínimos de seguridad.";
            return BadRequest(ApiResponse<object>.Fail(error));
        }

        await userManager.AddToRoleAsync(user, invitation.RolDestino);

        invitation.UsadoEn = DateTime.UtcNow;

        // Si el rol es PROPIETARIO, vincular el PropietarioProfile que tiene el mismo email en este parking
        if (invitation.RolDestino == "PROPIETARIO")
        {
            var perfil = await dbContext.Propietarios
                .FirstOrDefaultAsync(p => p.ParkingId == invitation.ParkingId
                                       && p.Email == invitation.EmailDestino
                                       && p.UserId == null, ct);
            if (perfil is not null)
                perfil.UserId = user.Id;
        }

        // Si el rol es ADMIN, vincular como admin del parking
        if (invitation.RolDestino == "ADMIN" && invitation.ParkingId != Guid.Empty)
        {
            var parking = await dbContext.Parkings
                .FirstOrDefaultAsync(p => p.Id == invitation.ParkingId, ct);
            if (parking is not null)
                parking.AdminId = user.Id;
        }

        await dbContext.SaveChangesAsync(ct);

        // Auto-login after acceptance
        var accessToken = tokenService.GenerateAccessToken(
            user.Id, user.Email!, invitation.RolDestino, user.ParkingId);

        var rawRefresh = tokenService.GenerateRefreshToken();
        var refreshToken = new RefreshToken(Guid.NewGuid())
        {
            UserId = user.Id,
            TokenHash = tokenService.HashToken(rawRefresh),
            ExpiresAt = DateTime.UtcNow.AddDays(_refreshTokenExpiryDays)
        };
        dbContext.RefreshTokens.Add(refreshToken);
        await dbContext.SaveChangesAsync(ct);

        Response.Cookies.Append("refresh_token", rawRefresh, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddDays(_refreshTokenExpiryDays)
        });

        return Ok(ApiResponse<LoginResponse>.Ok(new LoginResponse(
            accessToken, 15 * 60,
            new UserInfo(user.Id, user.FullName, user.Email!, invitation.RolDestino, user.ParkingId))));
    }
}

public record CreateInvitationRequest(string EmailDestino, string RolDestino, Guid ParkingId);
public record AcceptInvitationRequest(Guid Token, string FullName, string Password, string ConfirmPassword);
public record InvitationDetailsResponse(string EmailDestino, string RolDestino, string InvitadoPorName, DateTime ExpiresAt);
public record InvitationCreatedResponse(Guid Id, string EmailDestino, string RolDestino, DateTime ExpiresAt);
