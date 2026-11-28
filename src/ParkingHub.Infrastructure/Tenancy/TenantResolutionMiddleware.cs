using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ParkingHub.Infrastructure.Persistence;

namespace ParkingHub.Infrastructure.Tenancy;

public class TenantResolutionMiddleware(
    RequestDelegate next,
    IMemoryCache cache,
    IHostEnvironment environment,
    IConfiguration configuration)
{
    private static readonly string[] TenantExcludedPrefixes =
        ["/api/v1/parkings", "/api/v1.0/parkings", "/api/v1/auth", "/api/v1.0/auth"];

    // Paths that start with an excluded prefix but still need tenant context
    private static readonly string[] TenantExcludedExceptions =
        ["/api/v1/parkings/current", "/api/v1.0/parkings/current"];

    public async Task InvokeAsync(HttpContext context)
    {
        if (!RequiresTenantResolution(context.Request.Path))
        {
            await next(context);
            return;
        }

        var tenantContext = context.RequestServices.GetRequiredService<CurrentParkingContext>();
        var slug = ResolveSlug(context);

        if (slug is not null)
        {
            var parking = await GetParkingBySlugAsync(context, slug);
            if (parking is not null)
            {
                if (parking.Estado == "INACTIVO")
                {
                    context.Response.StatusCode = 503;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync("""{"success":false,"error":"Parking no disponible.","code":"PARKING_INACTIVE"}""");
                    return;
                }

                tenantContext.ParkingId = parking.Id;
                tenantContext.Slug = parking.Slug;
                await next(context);
                return;
            }
        }

        // Fallback: resolve tenant from parking_id claim in the authenticated user's JWT.
        // This supports deployments where the host is not a parking-specific subdomain
        // (e.g., Render.com where the API is at aparkio-api.onrender.com).
        var parkingIdClaim = context.User.FindFirst("parking_id")?.Value;
        if (!string.IsNullOrEmpty(parkingIdClaim) && Guid.TryParse(parkingIdClaim, out var parkingId))
        {
            var parking = await GetParkingByIdAsync(context, parkingId);
            if (parking is not null)
            {
                if (parking.Estado == "INACTIVO")
                {
                    context.Response.StatusCode = 503;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync("""{"success":false,"error":"Parking no disponible.","code":"PARKING_INACTIVE"}""");
                    return;
                }

                tenantContext.ParkingId = parking.Id;
                tenantContext.Slug = parking.Slug;
                await next(context);
                return;
            }
        }

        // Last resort: use configured fallback slug (supports single-parking demo deployments
        // where the host is not a parking-specific subdomain, e.g. Render.com free tier).
        var fallbackSlug = environment.IsDevelopment()
            ? "barcelona"
            : configuration["Tenancy:FallbackSlug"];

        if (!string.IsNullOrWhiteSpace(fallbackSlug))
        {
            var parking = await GetParkingBySlugAsync(context, fallbackSlug);
            if (parking is not null)
            {
                if (parking.Estado == "INACTIVO")
                {
                    context.Response.StatusCode = 503;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync("""{"success":false,"error":"Parking no disponible.","code":"PARKING_INACTIVE"}""");
                    return;
                }

                tenantContext.ParkingId = parking.Id;
                tenantContext.Slug = parking.Slug;
                await next(context);
                return;
            }
        }

        context.Response.StatusCode = 404;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync("""{"success":false,"error":"Parking no encontrado."}""");
        return;
    }

    private string? ResolveSlug(HttpContext context)
    {
        var host = context.Request.Host.Host;
        var isDevelopmentHost = host == "localhost" || IsIpAddress(host);

        if (isDevelopmentHost && environment.IsDevelopment())
        {
            // Optional header takes precedence in dev
            if (context.Request.Headers.TryGetValue("X-Parking-Slug", out var headerSlug) &&
                !string.IsNullOrWhiteSpace(headerSlug))
                return headerSlug.ToString().ToLowerInvariant();

            return null; // will fall back to "barcelona"
        }

        // Production: extract first subdomain label, skip "www"
        var parts = host.Split('.');
        if (parts.Length >= 2)
        {
            var first = parts[0].ToLowerInvariant();
            if (first == "www" && parts.Length >= 3)
                return parts[1].ToLowerInvariant();
            return first;
        }

        return null;
    }

    private async Task<Domain.Parkings.Parking?> GetParkingByIdAsync(HttpContext context, Guid id)
    {
        var cacheKey = $"parking_id_{id}";
        if (cache.TryGetValue(cacheKey, out Domain.Parkings.Parking? cached))
            return cached;

        await using var scope = context.RequestServices.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var parking = await db.Parkings.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (parking is not null)
            cache.Set(cacheKey, parking, TimeSpan.FromSeconds(60));

        return parking;
    }

    private async Task<Domain.Parkings.Parking?> GetParkingBySlugAsync(HttpContext context, string slug)
    {
        var cacheKey = $"parking_slug_{slug}";
        if (cache.TryGetValue(cacheKey, out Domain.Parkings.Parking? cached))
            return cached;

        // Use an isolated scope so the middleware's DB query never shares the
        // same AppDbContext instance that the downstream request handler uses.
        await using var scope = context.RequestServices.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var parking = await db.Parkings.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Slug == slug);

        if (parking is not null)
            cache.Set(cacheKey, parking, TimeSpan.FromSeconds(60));

        return parking;
    }

    private static bool RequiresTenantResolution(PathString path)
    {
        foreach (var exception in TenantExcludedExceptions)
            if (path.StartsWithSegments(exception, StringComparison.OrdinalIgnoreCase))
                return true;

        foreach (var prefix in TenantExcludedPrefixes)
        {
            if (!path.StartsWithSegments(prefix, StringComparison.OrdinalIgnoreCase))
                continue;

            // Paths like /api/v1/parkings/{guid}/sub-resource still need tenant resolution
            var remaining = path.Value![prefix.Length..];
            if (remaining.StartsWith('/'))
            {
                var segment = remaining.TrimStart('/').Split('/')[0];
                if (Guid.TryParse(segment, out _))
                    return true;
            }

            return false;
        }

        return true;
    }

    private static bool IsIpAddress(string host)
    {
        return System.Net.IPAddress.TryParse(host, out _);
    }
}
