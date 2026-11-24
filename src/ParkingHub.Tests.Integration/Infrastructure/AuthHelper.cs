using System.Net.Http.Json;
using System.Text.Json;

namespace ParkingHub.Tests.Integration.Infrastructure;

public static class AuthHelper
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static async Task<string> GetTokenAsync(HttpClient client, string email, string password)
    {
        var response = await client.PostAsJsonAsync("/api/v1/auth/login", new { email, password });
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var root = JsonDocument.Parse(json).RootElement;
        return root.GetProperty("data").GetProperty("accessToken").GetString()
               ?? throw new InvalidOperationException($"No access token in login response for {email}");
    }

    // Convenience shortcuts using the seeded credentials
    public static Task<string> GetSuperAdminTokenAsync(HttpClient client)
        => GetTokenAsync(client, "superadmin@parkinghub.com", "SuperAdmin123!");

    public static Task<string> GetAdminTokenAsync(HttpClient client)
        => GetTokenAsync(client, "admin1@example.com", "Admin123!");

    public static Task<string> GetGestorTokenAsync(HttpClient client)
        => GetTokenAsync(client, "gestor1@example.com", "Gestor123!");

    public static Task<string> GetPropietarioTokenAsync(HttpClient client)
        => GetTokenAsync(client, "joan.puig@example.com", "Propietario123!");

    public static Task<string> GetInquilinoTokenAsync(HttpClient client)
        => GetTokenAsync(client, "inquilino1@example.com", "Inquilino123!");

    public static void SetBearerToken(HttpClient client, string token)
        => client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
}
