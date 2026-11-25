using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ParkingHub.Domain.Community;
using ParkingHub.Domain.Parkings;
using ParkingHub.Domain.Spots;
using ParkingHub.Infrastructure.Auth;

namespace ParkingHub.Infrastructure.Persistence;

public class DatabaseSeeder(
    RoleManager<IdentityRole> roleManager,
    UserManager<ApplicationUser> userManager,
    AppDbContext dbContext,
    IConfiguration configuration,
    ILogger<DatabaseSeeder> logger)
{
    private static readonly string[] Roles =
        ["SUPER_ADMIN", "ADMIN", "GESTOR", "VIGILANTE", "PROPIETARIO", "INQUILINO"];

    public async Task SeedAsync()
    {
        await SeedRolesAsync();
        await SeedSuperAdminAsync();
        await SeedDefaultParkingAsync();
        await SeedDefaultPropietariosAsync();
        await SeedConfiguracionComunidadAsync();
        await SeedCategoriasGastoAsync();
        await SeedInquilinoContratoAsync();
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
            AdminId = adminId,
            Plantas = [-2, -1, 0]
        });

        await dbContext.SaveChangesAsync();
        logger.LogInformation("Parking por defecto 'barcelona' sembrado.");
    }

    private async Task SeedDefaultPropietariosAsync()
    {
        var parking = await dbContext.Parkings.FirstOrDefaultAsync(p => p.Slug == "barcelona");
        if (parking is null) return;

        // Usuarios de propietario — siempre idempotente (EnsurePropietarioUserAsync lo gestiona)
        var userProp1 = await EnsurePropietarioUserAsync("joan.puig@example.com", "Joan Puig Roca", parking.Id);
        var userProp2 = await EnsurePropietarioUserAsync("marta.sola@example.com", "Marta Solà Ferrer", parking.Id);
        var userProp3 = await EnsurePropietarioUserAsync("carles.vidal@example.com", "Carles Vidal Mas", parking.Id);

        // Usuario inquilino de prueba — idempotente
        var userInquilino = await EnsureUserWithRoleAsync("inquilino1@example.com", "Pere Garriga Font", parking.Id, "INQUILINO", "Inquilino123!");

        // Usuario gestor de prueba — idempotente
        await EnsureUserWithRoleAsync("gestor1@example.com", "Marc Fonts Riera", parking.Id, "GESTOR", "Gestor123!");

        // Usuario admin de prueba — idempotente
        await EnsureUserWithRoleAsync("admin1@example.com", "Núria Camps Vila", parking.Id, "ADMIN", "Admin123!");

        // Idempotency: skip plazas/perfiles si ya están sembrados
        if (await dbContext.PlazasParking.AnyAsync(p => p.ParkingId == parking.Id))
            return;

        var superAdmin = (await userManager.GetUsersInRoleAsync("SUPER_ADMIN")).First();

        // ── Propietarios ────────────────────────────────────────────────────────
        var prop1 = CreatePropietario(parking.Id,
            "Joan Puig Roca", "B12345678", "+34 600 000 001", "joan.puig@example.com",
            "Propietario principal. Planta -1.", userProp1.Id);

        var prop2 = CreatePropietario(parking.Id,
            "Marta Solà Ferrer", "47312456C", "+34 600 000 002", "marta.sola@example.com",
            "Propietaria planta -2.", userProp2.Id);

        var prop3 = CreatePropietario(parking.Id,
            "Carles Vidal Mas", "38765432X", "+34 600 000 003", "carles.vidal@example.com",
            "Propietario planta baja.", userProp3.Id);

        await dbContext.SaveChangesAsync();

        // ── Planos (uno por planta) ─────────────────────────────────────────────
        dbContext.PlanosParking.AddRange(
            new PlanoParking(Guid.NewGuid()) { ParkingId = parking.Id, Planta = -2, UrlImagen = "https://placehold.co/1200x800/e8e8e8/999?text=Planta+-2", SubidoPorId = superAdmin.Id },
            new PlanoParking(Guid.NewGuid()) { ParkingId = parking.Id, Planta = -1, UrlImagen = "https://placehold.co/1200x800/e8e8e8/999?text=Planta+-1", SubidoPorId = superAdmin.Id },
            new PlanoParking(Guid.NewGuid()) { ParkingId = parking.Id, Planta = 0,  UrlImagen = "https://placehold.co/1200x800/e8e8e8/999?text=Planta+0",  SubidoPorId = superAdmin.Id }
        );

        // ── Plazas ─────────────────────────────────────────────────────────────
        // Planta -1 (prop1): 4 plazas — DISPONIBLE×2, EN_VENTA, ALQUILADA
        var a01 = AddPlaza(parking.Id, prop1.Id, "A-01", EstadoPlaza.Disponible, flex: true);
        var a02 = AddPlaza(parking.Id, prop1.Id, "A-02", EstadoPlaza.Disponible, flex: true);
        var a03 = AddPlaza(parking.Id, prop1.Id, "A-03", EstadoPlaza.EnVenta, flex: false);
        var a04 = AddPlaza(parking.Id, prop1.Id, "A-04", EstadoPlaza.Alquilada, flex: true);

        // Planta -2 (prop2): 4 plazas — DISPONIBLE×2, EN_VENTA, USO_PROPIO
        var b01 = AddPlaza(parking.Id, prop2.Id, "B-01", EstadoPlaza.Disponible, flex: false);
        var b02 = AddPlaza(parking.Id, prop2.Id, "B-02", EstadoPlaza.Disponible, flex: true);
        var b03 = AddPlaza(parking.Id, prop2.Id, "B-03", EstadoPlaza.EnVenta, flex: false);
        var b04 = AddPlaza(parking.Id, prop2.Id, "B-04", EstadoPlaza.UsoPropio, flex: false);

        // Planta 0 (prop3): 4 plazas — DISPONIBLE, EN_VENTA, MANTENIMIENTO, DISPONIBLE
        var c01 = AddPlaza(parking.Id, prop3.Id, "C-01", EstadoPlaza.Disponible, flex: true);
        var c02 = AddPlaza(parking.Id, prop3.Id, "C-02", EstadoPlaza.Disponible, flex: false);
        var c03 = AddPlaza(parking.Id, prop3.Id, "C-03", EstadoPlaza.EnVenta, flex: false);
        var c04 = AddPlaza(parking.Id, prop3.Id, "C-04", EstadoPlaza.Mantenimiento, flex: false);

        await dbContext.SaveChangesAsync();

        // ── Características ────────────────────────────────────────────────────
        dbContext.CaracteristicasPlaza.AddRange(
            Caract(a01.Id, -1, 480, 230, 200, "PEQUEÑO|MEDIANO|GRANDE", "INTERIOR", "Plaza amplia. Ideal para turismo grande.", "Primera rampa a la derecha."),
            Caract(a02.Id, -1, 460, 210, 190, "PEQUEÑO|MEDIANO",        "INTERIOR", "Plaza estándar.", null),
            Caract(a03.Id, -1, 480, 230, 200, "PEQUEÑO|MEDIANO|GRANDE", "INTERIOR", "Plaza en venta.", null),
            Caract(a04.Id, -1, 460, 210, 190, "PEQUEÑO|MEDIANO",        "INTERIOR", "Plaza alquilada actualmente.", null),
            Caract(b01.Id, -2, 500, 250, 200, "MEDIANO|GRANDE|FURGONETA","INTERIOR", "Plaza extra grande. Furgoneta pequeña cabe.", "Planta -2, sector izquierdo."),
            Caract(b02.Id, -2, 480, 230, 200, "PEQUEÑO|MEDIANO|GRANDE", "INTERIOR", "Buena plaza para SUV.", null),
            Caract(b03.Id, -2, 460, 210, 190, "PEQUEÑO|MEDIANO",        "INTERIOR", "En venta. Precio negociable.", null),
            Caract(b04.Id, -2, 480, 230, 200, "MOTO|PEQUEÑO",           "INTERIOR", "Uso propio del propietario.", null),
            Caract(c01.Id,  0, 460, 210, 210, "PEQUEÑO|MEDIANO",        "EXTERIOR", "Plaza exterior planta baja. Fácil acceso.", "Entrada principal, sector norte."),
            Caract(c02.Id,  0, 460, 210, 210, "PEQUEÑO|MEDIANO",        "EXTERIOR", "Plaza exterior.", null),
            Caract(c03.Id,  0, 480, 230, 210, "PEQUEÑO|MEDIANO|GRANDE", "EXTERIOR", "En venta. Vista a la calle.", null),
            Caract(c04.Id,  0, 400, 200, 200, "MOTO",                   "EXTERIOR", "Plaza para moto. En mantenimiento.", null)
        );

        // ── AnuncioVenta para plazas EN_VENTA ─────────────────────────────────
        dbContext.AnunciosVenta.AddRange(
            new AnuncioVenta(Guid.NewGuid())
            {
                PlazaId = a03.Id,
                PrecioVenta = 18500m,
                VisibilidadPrecio = EstadoAnuncio.VisibilidadPublico,
                DescripcionVenta = "Plaza interior planta -1. Ideal para SUV. Precio negociable.",
                Estado = EstadoAnuncio.Activo
            },
            new AnuncioVenta(Guid.NewGuid())
            {
                PlazaId = b03.Id,
                PrecioVenta = null,
                VisibilidadPrecio = EstadoAnuncio.VisibilidadConsultar,
                DescripcionVenta = "Plaza planta -2. Consultar precio al propietario.",
                Estado = EstadoAnuncio.Activo
            },
            new AnuncioVenta(Guid.NewGuid())
            {
                PlazaId = c03.Id,
                PrecioVenta = 16000m,
                VisibilidadPrecio = EstadoAnuncio.VisibilidadPublico,
                DescripcionVenta = "Plaza exterior planta baja. Muy accesible.",
                Estado = EstadoAnuncio.Activo
            }
        );

        await dbContext.SaveChangesAsync();
        logger.LogInformation("Seed completo: 3 propietarios, 12 plazas, 3 planos, 3 anuncios para 'barcelona'.");
    }

    private async Task SeedConfiguracionComunidadAsync()
    {
        var parking = await dbContext.Parkings.FirstOrDefaultAsync(p => p.Slug == "barcelona");
        if (parking is null) return;

        if (await dbContext.ConfiguracionesComunidad.AnyAsync(c => c.ParkingId == parking.Id))
            return;

        dbContext.ConfiguracionesComunidad.Add(new ConfiguracionComunidad(Guid.NewGuid())
        {
            ParkingId = parking.Id,
            DiasGraciaMoroso = 5,
            IbanComunidad = null
        });

        await dbContext.SaveChangesAsync();
        logger.LogInformation("ConfiguracionComunidad sembrada para 'barcelona'.");
    }

    private async Task SeedCategoriasGastoAsync()
    {
        var parking = await dbContext.Parkings.FirstOrDefaultAsync(p => p.Slug == "barcelona");
        if (parking is null) return;

        if (await dbContext.CategoriasGasto.AnyAsync(c => c.ParkingId == parking.Id))
            return;

        var categorias = new[]
        {
            ("Electricidad",         "Suministro eléctrico del parking"),
            ("Agua y saneamiento",   "Suministro de agua y alcantarillado"),
            ("Mantenimiento",        "Trabajos de mantenimiento general"),
            ("Limpieza",             "Servicio de limpieza de instalaciones"),
            ("Seguros",              "Primas de seguro del parking"),
            ("Reparaciones",         "Reparaciones y obras puntuales"),
        };

        foreach (var (nombre, descripcion) in categorias)
        {
            dbContext.CategoriasGasto.Add(new CategoriaGasto(Guid.NewGuid())
            {
                ParkingId = parking.Id,
                Nombre = nombre,
                Descripcion = descripcion,
                Activa = true
            });
        }

        await dbContext.SaveChangesAsync();
        logger.LogInformation("Categorías de gasto sembradas para 'barcelona'.");
    }

    private async Task SeedInquilinoContratoAsync()
    {
        var parking = await dbContext.Parkings.FirstOrDefaultAsync(p => p.Slug == "barcelona");
        if (parking is null) return;

        // Idempotente: solo si no existe ya un contrato activo para el parking
        if (await dbContext.ContratosAlquiler.AnyAsync(c => c.ParkingId == parking.Id))
            return;

        var a04 = await dbContext.PlazasParking
            .FirstOrDefaultAsync(p => p.ParkingId == parking.Id && p.NumeroPlaza == "A-04");
        if (a04 is null) return;

        var userInquilino = await userManager.FindByEmailAsync("inquilino1@example.com");
        if (userInquilino is null) return;

        dbContext.ContratosAlquiler.Add(new ContratoAlquiler(Guid.NewGuid())
        {
            ParkingId = parking.Id,
            PlazaId = a04.Id,
            InquilinoId = userInquilino.Id,
            FechaInicio = new DateTime(2025, 9, 1, 0, 0, 0, DateTimeKind.Utc),
            FechaFin = null,
            PrecioMensual = 120m,
            Estado = EstadoContrato.Activo,
            MetodoPagoConfigurado = MetodoPago.BizumPropietario
        });
        await dbContext.SaveChangesAsync();
        logger.LogInformation("ContratoAlquiler sembrado para A-04 con inquilino '{Email}'.", "inquilino1@example.com");
    }

    private Task<ApplicationUser> EnsurePropietarioUserAsync(string email, string fullName, Guid parkingId) =>
        EnsureUserWithRoleAsync(email, fullName, parkingId, "PROPIETARIO", "Propietario123!");

    private async Task<ApplicationUser> EnsureUserWithRoleAsync(
        string email, string fullName, Guid parkingId, string role, string password)
    {
        var existing = await userManager.FindByEmailAsync(email);
        if (existing is not null) return existing;

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = fullName,
            ParkingId = parkingId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            logger.LogError("Error creando usuario '{Email}': {Errors}", email, errors);
        }
        else
        {
            await userManager.AddToRoleAsync(user, role);
            logger.LogInformation("Usuario {Role} '{Email}' creado.", role, email);
        }

        return user;
    }

    private PropietarioProfile CreatePropietario(
        Guid parkingId, string nombre, string nif, string telefono, string email, string? notas, string? userId = null)
    {
        var propietario = new PropietarioProfile(Guid.NewGuid())
        {
            ParkingId = parkingId,
            NombreCompleto = nombre,
            Nif = nif,
            Telefono = telefono,
            Email = email,
            Notas = notas,
            UserId = userId
        };
        dbContext.Propietarios.Add(propietario);
        return propietario;
    }

    private PlazaParking AddPlaza(Guid parkingId, Guid propietarioId, string numero, string estado, bool flex)
    {
        var plaza = new PlazaParking(Guid.NewGuid())
        {
            ParkingId = parkingId,
            PropietarioId = propietarioId,
            NumeroPlaza = numero,
            Estado = estado,
            FlexHabilitada = flex,
            DelegadaAGestor = false
        };
        dbContext.PlazasParking.Add(plaza);
        return plaza;
    }

    private static CaracteristicasPlaza Caract(
        Guid plazaId, int planta, int largo, int ancho, int alto,
        string tipos, string acceso, string? descripcion, string? indicaciones) =>
        new(Guid.NewGuid())
        {
            PlazaId = plazaId,
            Planta = planta,
            LargoCm = largo,
            AnchoCm = ancho,
            AltoCm = alto,
            TiposVehiculoAceptados = tipos,
            TipoAcceso = acceso,
            DescripcionAdicional = descripcion,
            IndicacionesUbicacion = indicaciones
        };

}
