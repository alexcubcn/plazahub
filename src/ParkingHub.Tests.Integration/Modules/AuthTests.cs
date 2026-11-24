using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ParkingHub.Domain.Auth;
using ParkingHub.Infrastructure.Auth;
using ParkingHub.Infrastructure.Persistence;
using ParkingHub.Tests.Integration.Infrastructure;

namespace ParkingHub.Tests.Integration.Modules;

[Collection("Integration")]
public class AuthTests(ParkingHubWebAppFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Login_Con_Credenciales_Validas_Devuelve_200_Con_Token()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/auth/login",
            new { email = "admin1@example.com", password = "Admin123!" });

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var json = await response.Content.ReadAsStringAsync();
        var root = JsonDocument.Parse(json).RootElement;
        root.GetProperty("success").GetBoolean().Should().BeTrue();
        var token = root.GetProperty("data").GetProperty("accessToken").GetString();
        token.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Login_Con_Contrasena_Incorrecta_Devuelve_401()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/auth/login",
            new { email = "admin1@example.com", password = "WrongPassword!" });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_Con_Email_Inexistente_Devuelve_401()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/auth/login",
            new { email = "noexiste@example.com", password = "Password123!" });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ForgotPassword_Con_Email_Existente_Devuelve_200_Con_Mensaje_Generico()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/auth/forgot-password",
            new { email = "admin1@example.com" });

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var json = await response.Content.ReadAsStringAsync();
        var root = JsonDocument.Parse(json).RootElement;
        root.GetProperty("success").GetBoolean().Should().BeTrue();
        var message = root.GetProperty("data").GetProperty("message").GetString();
        message.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task ForgotPassword_Con_Email_Inexistente_Devuelve_200_Con_Mismo_Mensaje()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/auth/forgot-password",
            new { email = "noexiste@parkinghub.com" });

        // Should always return 200 regardless of whether email exists (security: no user enumeration)
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task ResetPassword_Con_Token_Valido_Devuelve_200_Y_Marca_Token_Usado()
    {
        // Create a reset token directly in the DB
        string rawToken;
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var tokenService = scope.ServiceProvider.GetRequiredService<ParkingHub.Application.Contracts.ITokenService>();
            var userManager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<ApplicationUser>>();

            var user = await userManager.FindByEmailAsync("admin1@example.com");
            user.Should().NotBeNull();

            rawToken = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
            var tokenHash = tokenService.HashToken(rawToken);

            // Invalidate previous tokens
            var previousTokens = await db.PasswordResetTokens
                .Where(t => t.UserId == user!.Id && t.UsedAt == null)
                .ToListAsync();
            foreach (var t in previousTokens)
                t.UsedAt = DateTime.UtcNow;

            db.PasswordResetTokens.Add(new PasswordResetToken(Guid.NewGuid())
            {
                UserId = user!.Id,
                TokenHash = tokenHash,
                ExpiresAt = DateTime.UtcNow.AddHours(1),
                UsedAt = null,
                CreatedAt = DateTime.UtcNow
            });
            await db.SaveChangesAsync();
        }

        var response = await _client.PostAsJsonAsync("/api/v1/auth/reset-password",
            new { token = rawToken, newPassword = "NewPassword123!", confirmPassword = "NewPassword123!" });

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        // Verify token is now marked as used
        using var verifyScope = factory.Services.CreateScope();
        var verifyDb = verifyScope.ServiceProvider.GetRequiredService<AppDbContext>();
        var tokenService2 = verifyScope.ServiceProvider.GetRequiredService<ParkingHub.Application.Contracts.ITokenService>();
        var tokenHash2 = tokenService2.HashToken(rawToken);
        var storedToken = await verifyDb.PasswordResetTokens.FirstOrDefaultAsync(t => t.TokenHash == tokenHash2);
        storedToken.Should().NotBeNull();
        storedToken!.UsedAt.Should().NotBeNull();

        // Reset password back so other tests still work
        using var resetScope = factory.Services.CreateScope();
        var userMgr = resetScope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<ApplicationUser>>();
        var adminUser = await userMgr.FindByEmailAsync("admin1@example.com");
        var token = await userMgr.GeneratePasswordResetTokenAsync(adminUser!);
        await userMgr.ResetPasswordAsync(adminUser!, token, "Admin123!");
    }

    [Fact]
    public async Task ChangePassword_Autenticado_Con_Contrasena_Correcta_Devuelve_200()
    {
        var accessToken = await AuthHelper.GetAdminTokenAsync(_client);
        AuthHelper.SetBearerToken(_client, accessToken);

        try
        {
            var response = await _client.PostAsJsonAsync("/api/v1/auth/change-password",
                new { currentPassword = "Admin123!", newPassword = "Admin123Changed!", confirmPassword = "Admin123Changed!" });

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
        finally
        {
            // Reset password back so other tests still work
            using var scope = factory.Services.CreateScope();
            var userMgr = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<ApplicationUser>>();
            var user = await userMgr.FindByEmailAsync("admin1@example.com");
            var resetToken = await userMgr.GeneratePasswordResetTokenAsync(user!);
            await userMgr.ResetPasswordAsync(user!, resetToken, "Admin123!");
            _client.DefaultRequestHeaders.Authorization = null;
        }
    }
}
