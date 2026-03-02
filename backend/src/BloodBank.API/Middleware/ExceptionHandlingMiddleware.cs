using BloodBank.Application.Common.Exceptions;
using System.Net;
using System.Text.Json;

namespace BloodBank.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title, errors) = exception switch
        {
            ValidationException ve => (HttpStatusCode.BadRequest, "Validation Error", ve.Errors),
            NotFoundException nfe => (HttpStatusCode.NotFound, "Not Found",
                new Dictionary<string, string[]> { { "error", new[] { nfe.Message } } }),
            ForbiddenAccessException fae => (HttpStatusCode.Forbidden, "Access Denied",
                new Dictionary<string, string[]> { { "error", new[] { fae.Message } } }),
            _ => (HttpStatusCode.InternalServerError, "Server Error",
                new Dictionary<string, string[]> { { "error", new[] { "An unexpected error occurred." } } })
        };

        if (statusCode == HttpStatusCode.InternalServerError)
            _logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);

        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        var response = new
        {
            title,
            status = (int)statusCode,
            errors,
            traceId = context.TraceIdentifier
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
    }
}
