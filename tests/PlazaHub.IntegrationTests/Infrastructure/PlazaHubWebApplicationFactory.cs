using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PlazaHub.Infrastructure.Auth;
using PlazaHub.Infrastructure.Persistence;

namespace PlazaHub.IntegrationTests.Infrastructure;

public class PlazaHubWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string TestConnectionString =
        "Host=localhost;Database=plazahub_test;Username=plazahub;Password=plazahub_dev;Include Error Detail=true";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:DefaultConnection", TestConnectionString);
        builder.UseEnvironment("Development");
    }

    public async Task InitializeAsync()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();

        var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
        await seeder.SeedAsync();
    }

    public new async Task DisposeAsync()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.EnsureDeletedAsync();
        await base.DisposeAsync();
    }

    public async Task<string> CreateUserAndGetTokenAsync(
        HttpClient client,
        string email,
        string password,
        string role,
        Guid parkingId,
        string hostHeader = "barcelona.plazahub.com")
    {
        using var scope = Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var existing = await userManager.FindByEmailAsync(email);
        if (existing is null)
        {
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = $"Test {role}",
                ParkingId = parkingId
            };
            await userManager.CreateAsync(user, password);
            await userManager.AddToRoleAsync(user, role);
        }

        return await LoginAsync(client, email, password, hostHeader);
    }

    public static async Task<string> LoginAsync(
        HttpClient client,
        string email,
        string password,
        string hostHeader = "barcelona.plazahub.com")
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/login")
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new { email, password }),
                System.Text.Encoding.UTF8, "application/json"),
            Headers = { Host = hostHeader }
        };
        var resp = await client.SendAsync(request);
        resp.EnsureSuccessStatusCode();

        var json = await resp.Content.ReadAsStringAsync();
        var body = JsonSerializer.Deserialize<JsonElement>(json);
        return body.GetProperty("data").GetProperty("accessToken").GetString()!;
    }
}
