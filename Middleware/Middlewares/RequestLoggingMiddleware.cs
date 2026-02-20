namespace Middleware.Middlewares;

/// <summary>
/// Logs every incoming request and its outgoing response status code
/// for auditing purposes. Registered last so it captures the final
/// status code after all other middleware has processed the request.
/// </summary>
public class RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var method = context.Request.Method;
        var path   = context.Request.Path;

        logger.LogInformation("Incoming request: {Method} {Path}", method, path);

        await next(context);

        logger.LogInformation("Outgoing response: {Method} {Path} -> {StatusCode}",
            method, path, context.Response.StatusCode);
    }
}
