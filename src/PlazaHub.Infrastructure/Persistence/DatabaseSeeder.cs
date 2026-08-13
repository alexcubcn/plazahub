using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PlazaHub.Domain.Parkings;
using PlazaHub.Domain.Spots;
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
        await SeedDefaultPropietarioAsync();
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

    private async Task SeedDefaultPropietarioAsync()
    {
        var parking = await dbContext.Parkings.FirstOrDefaultAsync(p => p.Slug == "barcelona");
        if (parking is null) return;

        if (await dbContext.Propietarios.AnyAsync(p => p.ParkingId == parking.Id && p.Nif == "B12345678"))
            return;

        var propietario = new PropietarioProfile(Guid.NewGuid())
        {
            ParkingId = parking.Id,
            NombreCompleto = "Joan Puig Roca",
            Nif = "B12345678",
            Telefono = "+34 600 000 001",
            Email = "propietario@example.com",
            Notas = "Propietario de prueba — seed inicial"
        };
        dbContext.Propietarios.Add(propietario);
        await dbContext.SaveChangesAsync();

        // Plaza 1 — DISPONIBLE con características completas
        var plaza1 = new PlazaParking(Guid.NewGuid())
        {
            ParkingId = parking.Id,
            PropietarioId = propietario.Id,
            NumeroPlaza = "A-01",
            Estado = EstadoPlaza.Disponible,
            FlexHabilitada = true,
            DelegadaAGestor = false
        };
        dbContext.PlazasParking.Add(plaza1);
        await dbContext.SaveChangesAsync();

        dbContext.CaracteristicasPlaza.Add(new CaracteristicasPlaza(Guid.NewGuid())
        {
            PlazaId = plaza1.Id,
            LargoCm = 480,
            AnchoCm = 230,
            AltoCm = 200,
            TiposVehiculoAceptados = "PEQUEÑO|MEDIANO|GRANDE",
            TipoAcceso = "INTERIOR",
            Planta = -1,
            DescripcionAdicional = "Plaza amplia, ideal para SUV.",
            IndicacionesUbicacion = "Acceso por rampa principal, primera a la derecha."
        });

        // Plaza 2 — EN_VENTA con AnuncioVenta activo
        var plaza2 = new PlazaParking(Guid.NewGuid())
        {
            ParkingId = parking.Id,
            PropietarioId = propietario.Id,
            NumeroPlaza = "A-02",
            Estado = EstadoPlaza.EnVenta,
            FlexHabilitada = false,
            DelegadaAGestor = false
        };
        dbContext.PlazasParking.Add(plaza2);
        await dbContext.SaveChangesAsync();

        dbContext.AnunciosVenta.Add(new AnuncioVenta(Guid.NewGuid())
        {
            PlazaId = plaza2.Id,
            PrecioVenta = 18000m,
            VisibilidadPrecio = EstadoAnuncio.VisibilidadPublico,
            DescripcionVenta = "Plaza en venta. Buen estado. Planta -1.",
            Estado = EstadoAnuncio.Activo
        });

        await dbContext.SaveChangesAsync();
        logger.LogInformation("Propietario de prueba y plazas sembrados para 'barcelona'.");
    }
}
