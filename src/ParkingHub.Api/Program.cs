using Asp.Versioning;
using Microsoft.Extensions.FileProviders;
using QuestPDF.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using ParkingHub.Api.Middleware;
using ParkingHub.Infrastructure.Extensions;
using ParkingHub.Infrastructure.Persistence;
using ParkingHub.Infrastructure.Tenancy;
using Serilog;
using System.Reflection;

QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

// Serilog
builder.Host.UseSerilog((ctx, cfg) => cfg.ReadFrom.Configuration(ctx.Configuration));

// Kestrel: aumentar límite para upload de documentos
var maxFileSizeMb = builder.Configuration.GetValue<int>("FileStorage:MaxFileSizeMb", 20);
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = maxFileSizeMb * 1024L * 1024L + 65536);

// Controllers + XML docs for Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// API Versioning
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
}).AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

// Swagger (development only — enabled conditionally below)
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ParkingHub API",
        Version = "v1",
        Description = "API de gestión de plazas de parking"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                    { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            []
        }
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        c.IncludeXmlComments(xmlPath);
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        if (builder.Environment.IsDevelopment())
        {
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials()
                  .WithExposedHeaders("Content-Disposition");
        }
        else
        {
            var allowedOrigins = builder.Configuration
                .GetSection("Cors:AllowedOrigins")
                .Get<string[]>() ?? [];

            policy.WithOrigins(allowedOrigins)
                  .WithHeaders("Content-Type", "Authorization", "Accept", "X-Requested-With")
                  .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE", "OPTIONS")
                  .AllowCredentials()
                  .WithExposedHeaders("Content-Disposition");
        }
    });
});

// Infrastructure (DbContext, Identity, JWT, etc.)
builder.Services.AddInfrastructure(builder.Configuration);

// 401/403 JSON responses
builder.Services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
{
    options.Events ??= new JwtBearerEvents();
    options.Events.OnChallenge = async context =>
    {
        context.HandleResponse();
        context.Response.StatusCode = 401;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync("""{"success":false,"error":"No autorizado."}""");
    };
    options.Events.OnForbidden = async context =>
    {
        context.Response.StatusCode = 403;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync("""{"success":false,"error":"No tienes permiso para realizar esta acción."}""");
    };
});

var app = builder.Build();

// Migrations + seed
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Diagnóstico: inspección directa del assembly
    var infraAssembly = typeof(ParkingHub.Infrastructure.Persistence.AppDbContext).Assembly;
    Console.WriteLine($"[STARTUP] Assembly: {infraAssembly.GetName().Name}");
    var migTypes = infraAssembly.GetTypes()
        .Where(t => typeof(Microsoft.EntityFrameworkCore.Migrations.Migration).IsAssignableFrom(t) && !t.IsAbstract)
        .ToList();
    Console.WriteLine($"[STARTUP] Migration types via reflection: {migTypes.Count}");

    var allMigrations = db.Database.GetMigrations().ToList();
    Console.WriteLine($"[STARTUP] Migrations in assembly: {allMigrations.Count}");
    var applied = (await db.Database.GetAppliedMigrationsAsync()).ToList();
    Console.WriteLine($"[STARTUP] Applied in DB: {applied.Count}");
    var pending = (await db.Database.GetPendingMigrationsAsync()).ToList();
    Console.WriteLine($"[STARTUP] Pending: {pending.Count}");

    if (pending.Count == 0 && applied.Count > 0)
    {
        // Verificar que las tablas realmente existen (detecta historial corrupto)
        var conn = db.Database.GetDbConnection();
        await conn.OpenAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT EXISTS(SELECT 1 FROM information_schema.tables WHERE table_name='AspNetRoles')";
        var tableExists = (bool)(await cmd.ExecuteScalarAsync() ?? false);
        await conn.CloseAsync();
        if (!tableExists)
        {
            Console.WriteLine("[STARTUP] Stale migration history — dropping and re-migrating");
            await db.Database.ExecuteSqlRawAsync("DROP TABLE \"__EFMigrationsHistory\"");
        }
    }

    await db.Database.MigrateAsync();
    Console.WriteLine("[STARTUP] Migrations complete");
    var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
    await seeder.SeedAsync();
    Console.WriteLine("[STARTUP] Seed complete");
}

// Security headers (must be before any response is written)
app.UseMiddleware<SecurityHeadersMiddleware>();

// Global exception handler
app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ParkingHub API v1");
        c.RoutePrefix = "swagger";
    });
}

// Static files: servir uploads (fotos de plazas, documentos, etc.)
var uploadsBasePath = Path.GetFullPath(app.Configuration["FileStorage:BasePath"] ?? "./uploads");
Directory.CreateDirectory(uploadsBasePath);
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsBasePath),
    RequestPath = "/uploads"
});

app.UseHttpsRedirection();
app.UseCors("AllowAngular");
app.UseAuthentication();
app.UseMiddleware<TenantResolutionMiddleware>();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program { }
