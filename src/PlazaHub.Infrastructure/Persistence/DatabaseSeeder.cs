using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PlazaHub.Domain.Parkings;
using PlazaHub.Infrastructure.Auth;

namespace PlazaHub.Infrastructure.Persistence;

public class DatabaseSeeder(
    RoleManager<IdentityRole> roleManager,
    UserManager<ApplicationUser> userManager,
    AppDbContext dbContext,
    IConfiguration configuration,
    ILogger<DatabaseSeeder> logger)
{
    private static readonly string[] Roles =
        ["SUPER_ADMIN", "ADMIN", "GESTOR", "PROPIETARIO", "INQUILINO"];

    public async Task SeedAsync()
    {
        await SeedRolesAsync();
        await SeedSuperAdminAsync();
        await SeedDefaultParkingAsync();
    }

    private async Task SeedRolesAsync()
    {
        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(role));
                if (result.Succeeded)
                    logger.LogInformation("Rol '{Role}' creado.", role);
                else
                    logger.LogError("Error creando rol '{Role}': {Errors}", role,
                        string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }
    }

    private async Task SeedSuperAdminAsync()
    {
        var email = configuration["SuperAdmin:Email"];
        var password = configuration["SuperAdmin:Password"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException(
                "Las credenciales del SUPER_ADMIN deben configurarse en 'SuperAdmin:Email' y 'SuperAdmin:Password'.");

        var existing = await userManager.FindByEmailAsync(email);
        if (existing is not null)
            return;

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = "Super Admin",
            ParkingId = null,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Error creando SUPER_ADMIN: {errors}");
        }

        await userManager.AddToRoleAsync(user, "SUPER_ADMIN");
        logger.LogInformation("Usuario SUPER_ADMIN '{Email}' creado.", email);
    }

    private async Task SeedDefaultParkingAsync()
    {
        if (await dbContext.Parkings.AnyAsync(p => p.Slug == "barcelona"))
            return;

        var superAdmin = await userManager.GetUsersInRoleAsync("SUPER_ADMIN");
        var adminId = superAdmin.FirstOrDefault()?.Id ?? string.Empty;

        dbContext.Parkings.Add(new Parking(Guid.NewGuid())
        {
            Slug = "barcelona",
            Plan = "ESTANDAR",
            AdminId = adminId
        });

        await dbContext.SaveChangesAsync();
        logger.LogInformation("Parking por defecto 'barcelona' sembrado.");
    }
}
