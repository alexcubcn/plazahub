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
[Route("api/v{version:apiVersion}/auth")]
public class AuthController(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    ITokenService tokenService,
    IEmailService emailService,
    AppDbContext dbContext,
    IConfiguration configuration,
    ILogger<AuthController> logger) : ControllerBase
{
    private readonly int _refreshTokenExpiryDays =
        int.Parse(configuration["Jwt:RefreshTokenExpiryDays"] ?? "30");

    // POST /api/v1/auth/login
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null)
            return Unauthorized(ApiResponse<object>.Fail("Credenciales incorrectas."));

        if (!user.IsActive)
            return Unauthorized(ApiResponse<object>.Fail(
                "Tu cuenta está desactivada. Contacta con el administrador."));

        var result = await signInManager.CheckPasswordSignInAsync(user, request.Password, false);
        if (!result.Succeeded)
            return Unauthorized(ApiResponse<object>.Fail("Credenciales incorrectas."));

        var roles = await userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? string.Empty;

        return Ok(ApiResponse<LoginResponse>.Ok(
            await GenerateAuthResponseAsync(user, role, ct)));
    }

    // POST /api/v1/auth/refresh
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(ApiResponse<RefreshResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh(CancellationToken ct)
    {
        var rawToken = Request.Cookies["refresh_token"];
        if (string.IsNullOrEmpty(rawToken))
            return Unauthorized(ApiResponse<object>.Fail("Sesión expirada."));

        var tokenHash = tokenService.HashToken(rawToken);
        var stored = await dbContext.RefreshTokens
            .FirstOrDefaultAsync(t => t.TokenHash == tokenHash, ct);

        if (stored is null || stored.IsExpired)
        {
            ClearRefreshCookie();
            return Unauthorized(ApiResponse<object>.Fail("Sesión expirada."));
        }

        if (stored.IsRevoked)
        {
            // Token reuse detected — revoke all user tokens
            await RevokeAllUserTokensAsync(stored.UserId, ct);
            ClearRefreshCookie();
            return Unauthorized(ApiResponse<object>.Fail("Sesión inválida."));
        }

        var user = await userManager.FindByIdAsync(stored.UserId);
        if (user is null || !user.IsActive)
        {
            ClearRefreshCookie();
            return Unauthorized(ApiResponse<object>.Fail("Sesión expirada."));
        }

        var roles = await userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? string.Empty;

        // Rotate refresh token
        stored.RevokedAt = DateTime.UtcNow;
        var newRefreshRaw = tokenService.GenerateRefreshToken();
        var newRefresh = new RefreshToken(Guid.NewGuid())
        {
            UserId = user.Id,
            TokenHash = tokenService.HashToken(newRefreshRaw),
            ExpiresAt = DateTime.UtcNow.AddDays(_refreshTokenExpiryDays)
        };
        stored.ReplacedById = newRefresh.Id;
        dbContext.RefreshTokens.Add(newRefresh);
        await dbContext.SaveChangesAsync(ct);

        SetRefreshCookie(newRefreshRaw);

        var accessToken = tokenService.GenerateAccessToken(user.Id, user.Email!, role, user.ParkingId);
        return Ok(ApiResponse<RefreshResponse>.Ok(new RefreshResponse(accessToken, 15 * 60)));
    }

    // POST /api/v1/auth/logout
    [Authorize]
    [HttpPost("logout")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is not null)
        {
            var rawToken = Request.Cookies["refresh_token"];
            if (!string.IsNullOrEmpty(rawToken))
            {
                var hash = tokenService.HashToken(rawToken);
                var token = await dbContext.RefreshTokens
                    .FirstOrDefaultAsync(t => t.TokenHash == hash && t.UserId == userId, ct);
                if (token is not null)
                    token.RevokedAt = DateTime.UtcNow;
                await dbContext.SaveChangesAsync(ct);
            }
        }

        ClearRefreshCookie();
        return Ok(ApiResponse<object>.Ok(new { message = "Sesión cerrada correctamente." }));
    }

    private async Task<LoginResponse> GenerateAuthResponseAsync(
        ApplicationUser user, string role, CancellationToken ct)
    {
        var accessToken = tokenService.GenerateAccessToken(
            user.Id, user.Email!, role, user.ParkingId);

        var rawRefresh = tokenService.GenerateRefreshToken();
        var refreshToken = new RefreshToken(Guid.NewGuid())
        {
            UserId = user.Id,
            TokenHash = tokenService.HashToken(rawRefresh),
            ExpiresAt = DateTime.UtcNow.AddDays(_refreshTokenExpiryDays)
        };
        dbContext.RefreshTokens.Add(refreshToken);
        await dbContext.SaveChangesAsync(ct);

        SetRefreshCookie(rawRefresh);

        return new LoginResponse(
            accessToken,
            15 * 60,
            new UserInfo(user.Id, user.FullName, user.Email!, role, user.ParkingId));
    }

    private void SetRefreshCookie(string token)
    {
        Response.Cookies.Append("refresh_token", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddDays(_refreshTokenExpiryDays)
        });
    }

    private void ClearRefreshCookie()
        => Response.Cookies.Delete("refresh_token",
            new CookieOptions { HttpOnly = true, Secure = true, SameSite = SameSiteMode.Strict });

    // POST /api/v1/auth/forgot-password
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ForgotPassword(
        [FromBody] ForgotPasswordRequest request, CancellationToken ct)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is not null && user.IsActive)
        {
            // Invalidate previous tokens
            var previous = await dbContext.PasswordResetTokens
                .Where(t => t.UserId == user.Id && t.UsedAt == null)
                .ToListAsync(ct);
            var now = DateTime.UtcNow;
            foreach (var t in previous) t.UsedAt = now;

            var rawToken = tokenService.GenerateRefreshToken();
            var resetToken = new PasswordResetToken(Guid.NewGuid())
            {
                UserId = user.Id,
                TokenHash = tokenService.HashToken(rawToken),
                ExpiresAt = now.AddHours(1),
                CreatedAt = now
            };
            dbContext.PasswordResetTokens.Add(resetToken);
            await dbContext.SaveChangesAsync(ct);

            var frontendUrl = configuration["Frontend:BaseUrl"] ?? "https://aparkio.com";
            var email = PasswordResetEmailBuilder.Build(user.Email!, frontendUrl, rawToken);
            try { await emailService.SendAsync(email, ct); }
            catch (Exception ex) { logger.LogWarning(ex, "Email de recuperación de contraseña no enviado."); }
        }

        return Ok(ApiResponse<object>.Ok(new
        {
            message = "Si el email existe en el sistema, recibirás un enlace en breve."
        }));
    }

    // POST /api/v1/auth/reset-password
    [HttpPost("reset-password")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResetPassword(
        [FromBody] ResetPasswordRequest request, CancellationToken ct)
    {
        if (request.NewPassword != request.ConfirmPassword)
            return BadRequest(ApiResponse<object>.Fail("Las contraseñas no coinciden."));

        var tokenHash = tokenService.HashToken(request.Token);
        var stored = await dbContext.PasswordResetTokens
            .FirstOrDefaultAsync(t => t.TokenHash == tokenHash, ct);

        if (stored is null || !stored.IsValid)
            return BadRequest(ApiResponse<object>.Fail(
                stored?.IsUsed == true
                    ? "Este enlace ya ha sido utilizado."
                    : "El enlace ha expirado o no es válido."));

        var user = await userManager.FindByIdAsync(stored.UserId);
        if (user is null || !user.IsActive)
            return BadRequest(ApiResponse<object>.Fail("El enlace ha expirado o no es válido."));

        var identityToken = await userManager.GeneratePasswordResetTokenAsync(user);
        var result = await userManager.ResetPasswordAsync(user, identityToken, request.NewPassword);

        if (!result.Succeeded)
        {
            var errors = string.Join(" ", result.Errors.Select(e => TranslateIdentityError(e.Code)));
            return BadRequest(ApiResponse<object>.Fail(errors));
        }

        stored.UsedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(ct);

        return Ok(ApiResponse<object>.Ok(new
        {
            message = "Contraseña actualizada correctamente. Ya puedes iniciar sesión."
        }));
    }

    // POST /api/v1/auth/change-password
    [Authorize]
    [HttpPost("change-password")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ChangePassword(
        [FromBody] ChangePasswordRequest request, CancellationToken ct)
    {
        if (request.NewPassword != request.ConfirmPassword)
            return BadRequest(ApiResponse<object>.Fail("Las contraseñas no coinciden."));

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = await userManager.FindByIdAsync(userId!);
        if (user is null)
            return BadRequest(ApiResponse<object>.Fail("Usuario no encontrado."));

        var result = await userManager.ChangePasswordAsync(
            user, request.CurrentPassword, request.NewPassword);

        if (!result.Succeeded)
        {
            var errors = string.Join(" ", result.Errors.Select(e => TranslateIdentityError(e.Code)));
            return BadRequest(ApiResponse<object>.Fail(errors));
        }

        return Ok(ApiResponse<object>.Ok(new { message = "Contraseña actualizada correctamente." }));
    }

    private static string TranslateIdentityError(string code) => code switch
    {
        "PasswordTooShort" => "La contraseña debe tener al menos 8 caracteres.",
        "PasswordRequiresUpper" => "La contraseña debe contener al menos una mayúscula.",
        "PasswordRequiresDigit" => "La contraseña debe contener al menos un número.",
        "PasswordRequiresNonAlphanumeric" => "La contraseña debe contener al menos un carácter especial.",
        "PasswordMismatch" => "La contraseña actual es incorrecta.",
        _ => "Error al cambiar la contraseña."
    };

    private async Task RevokeAllUserTokensAsync(string userId, CancellationToken ct)
    {
        var tokens = await dbContext.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ToListAsync(ct);
        var now = DateTime.UtcNow;
        foreach (var t in tokens) t.RevokedAt = now;
        await dbContext.SaveChangesAsync(ct);
    }
}

public record LoginRequest(string Email, string Password);
public record LoginResponse(string AccessToken, int ExpiresIn, UserInfo User);
public record RefreshResponse(string AccessToken, int ExpiresIn);
public record UserInfo(string Id, string FullName, string Email, string Role, Guid? ParkingId);
public record ForgotPasswordRequest(string Email);
public record ResetPasswordRequest(string Token, string NewPassword, string ConfirmPassword);
public record ChangePasswordRequest(string CurrentPassword, string NewPassword, string ConfirmPassword);
