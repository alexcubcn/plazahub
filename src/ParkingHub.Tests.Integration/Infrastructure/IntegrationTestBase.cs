using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ParkingHub.Infrastructure.Persistence;
using Testcontainers.PostgreSql;

namespace ParkingHub.Tests.Integration.Infrastructure;

public class ParkingHubWebAppFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder()
        .WithDatabase("parkinghub_test")
        .WithUsername("test")
        .WithPassword("test123")
        .Build();

    public string ConnectionString => _postgres.GetConnectionString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        // UseSetting overrides config at the host level, taking precedence over appsettings.json
        // files even when both test assemblies run concurrently.
        builder.UseSetting("ConnectionStrings:Default", _postgres.GetConnectionString());
        builder.UseSetting("Frontend:BaseUrl", "http://localhost:4200");
        builder.UseSetting("FileStorage:BasePath", "./uploads-test");
        builder.UseSetting("FileStorage:MaxFileSizeMb", "20");
        // Jwt:Secret is NOT overridden — the app uses appsettings.Development.json's secret
        // so both token signing (TokenService) and JWT Bearer validation use the same key.
    }

    async Task IAsyncLifetime.InitializeAsync()
    {
        await _postgres.StartAsync();

        // Apply EF migrations to the test database
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();

        // Run the standard seed (creates roles, superadmin, barcelona parking, users, plazas, contrato)
        var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
        await seeder.SeedAsync();
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await _postgres.DisposeAsync();
    }
}

[CollectionDefinition("Integration")]
public class IntegrationCollection : ICollectionFixture<ParkingHubWebAppFactory> { }
