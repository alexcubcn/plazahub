using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using ParkingHub.Application.Contracts;
using ParkingHub.Infrastructure.Auth;
using ParkingHub.Infrastructure.Community;
using ParkingHub.Infrastructure.Garita;
using ParkingHub.Infrastructure.Reporting;
using ParkingHub.Infrastructure.Email;
using ParkingHub.Infrastructure.Persistence;
using ParkingHub.Infrastructure.Storage;
using ParkingHub.Infrastructure.Tenancy;

namespace ParkingHub.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException(
                "La cadena de conexión 'ConnectionStrings:Default' no está configurada.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString,
                npgsql => npgsql.MigrationsAssembly(typeof(AppDbContext).Assembly.GetName().Name)));

        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            options.Password.RequiredLength = 8;
            options.Password.RequireUppercase = true;
            options.Password.RequireDigit = true;
            options.Password.RequireNonAlphanumeric = false;
            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();

        var jwtSecret = configuration["Jwt:Secret"]
            ?? throw new InvalidOperationException(
                "La clave 'Jwt:Secret' no está configurada.");

        var key = Encoding.UTF8.GetBytes(jwtSecret);

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = configuration["Jwt:Issuer"],
                ValidAudience = configuration["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ClockSkew = TimeSpan.Zero
            };
        });

        services.AddMemoryCache();
        services.AddScoped<CurrentParkingContext>();
        services.AddScoped<ICurrentParkingContext>(sp => sp.GetRequiredService<CurrentParkingContext>());
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<DatabaseSeeder>();
        services.AddScoped<ComunidadFinanzasService>();
        services.AddScoped<ReportingService>();
        services.AddScoped<ExcelExportService>();
        services.AddScoped<IFileStorageService, LocalFileStorageService>();
        services.AddScoped<ComunicadosService>();
        services.AddScoped<ReunionesService>();
        services.AddScoped<DocumentosService>();
        services.AddScoped<DirectorioService>();
        services.AddScoped<IncidenciasService>();
        services.AddScoped<SugerenciasService>();
        services.AddScoped<GaritaService>();
        services.AddHostedService<ComunidadFinanzasBackgroundService>();

        var sendGridApiKey = configuration["Email:SendGridApiKey"];
        if (!string.IsNullOrWhiteSpace(sendGridApiKey))
        {
            services.AddScoped<IEmailService, SendGridEmailService>();
        }
        else
        {
            services.AddScoped<IEmailService, NullEmailService>();
        }

        return services;
    }
}
