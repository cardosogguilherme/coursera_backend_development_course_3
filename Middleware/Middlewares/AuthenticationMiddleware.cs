using System.Net;
using System.Text.Json;

namespace Middleware.Middlewares;

/// <summary>
/// Validates Bearer tokens on every request.
/// Requests to Swagger UI / OpenAPI spec are exempt.
/// Returns 401 Unauthorized for missing or invalid tokens.
/// </summary>
public class AuthenticationMiddleware(
    RequestDelegate next,
    IConfiguration configuration,
    ILogger<AuthenticationMiddleware> logger)
{
    // Paths that are publicly accessible without a token
    private static readonly string[] _publicPaths =
    [
        "/swagger",
        "/swagger/v1/swagger.json",
        "/index.html",
        "/favicon.ico",
        "/api/auth"   // token endpoint is public — no chicken-and-egg problem
    ];

    public async Task InvokeAsync(HttpContext context)
    {
        // Skip auth for Swagger and other public paths
        if (_publicPaths.Any(p => context.Request.Path.StartsWithSegments(p,
                StringComparison.OrdinalIgnoreCase)))
        {
            await next(context);
            return;
        }

        var validToken = configuration["Auth:ValidToken"];

        if (!context.Request.Headers.TryGetValue("Authorization", out var authHeader) ||
            !authHeader.ToString().StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            logger.LogWarning("Missing or malformed Authorization header for {Path}",
                context.Request.Path);

            await WriteUnauthorizedAsync(context, "Authorization header is missing or malformed.");
            return;
        }

        var token = authHeader.ToString()["Bearer ".Length..].Trim();

        if (token != validToken)
        {
            logger.LogWarning("Invalid token supplied for {Path}", context.Request.Path);
            await WriteUnauthorizedAsync(context, "Invalid token.");
            return;
        }

        await next(context);
    }

    private static async Task WriteUnauthorizedAsync(HttpContext context, string message)
    {
        context.Response.StatusCode  = (int)HttpStatusCode.Unauthorized;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(JsonSerializer.Serialize(new { error = message }));
    }
}
