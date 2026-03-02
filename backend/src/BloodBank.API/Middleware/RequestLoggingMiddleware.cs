namespace BloodBank.API.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = context.TraceIdentifier;
        var start = DateTime.UtcNow;

        _logger.LogInformation("→ {Method} {Path} [{CorrelationId}]",
            context.Request.Method, context.Request.Path, correlationId);

        await _next(context);

        var elapsed = (DateTime.UtcNow - start).TotalMilliseconds;
        _logger.LogInformation("← {StatusCode} {Method} {Path} [{CorrelationId}] {ElapsedMs}ms",
            context.Response.StatusCode, context.Request.Method,
            context.Request.Path, correlationId, elapsed);
    }
}
