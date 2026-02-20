using System.Net;
using System.Text.Json;

namespace Middleware.Middlewares;

/// <summary>
/// Catches any unhandled exception in the pipeline and returns
/// a consistent JSON error response (500 Internal Server Error).
/// Must be registered first so it wraps all other middleware.
/// </summary>
public class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception for {Method} {Path}", 
                context.Request.Method, context.Request.Path);

            context.Response.StatusCode  = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            var body = JsonSerializer.Serialize(new { error = "Internal server error." });
            await context.Response.WriteAsync(body);
        }
    }
}
