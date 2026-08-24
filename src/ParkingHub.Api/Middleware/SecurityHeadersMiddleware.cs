namespace ParkingHub.Api.Middleware;

public class SecurityHeadersMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var headers = context.Response.Headers;

        // Prevents MIME-type sniffing — browser must respect declared Content-Type
        headers["X-Content-Type-Options"] = "nosniff";

        // Prevents the response from being embedded in an iframe (clickjacking protection)
        headers["X-Frame-Options"] = "DENY";

        // Controls how much referrer info is included in requests
        headers["Referrer-Policy"] = "strict-origin-when-cross-origin";

        // Disables access to Flash/PDF cross-domain policies
        headers["X-Permitted-Cross-Domain-Policies"] = "none";

        // Restricts browser features the API response can trigger
        headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";

        // HSTS — tell browsers to always use HTTPS (production only)
        if (!context.Request.IsHttps is false)
            headers["Strict-Transport-Security"] = "max-age=31536000; includeSubDomains";

        await next(context);
    }
}
