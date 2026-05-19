using System.Net;
using System.Text.Json;
using CleanArchitecture.Domain.Exceptions;

namespace CleanArchitecture.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, response) = exception switch
        {
            NotFoundException ex => (HttpStatusCode.NotFound, new ErrorResponse(ex.Message)),
            ValidationException ex => (HttpStatusCode.BadRequest, new ErrorResponse("Validation failed", ex.Data)),
            ApplicationException ex => (HttpStatusCode.BadRequest, new ErrorResponse(ex.Message)),
            _ => (HttpStatusCode.InternalServerError, new ErrorResponse("An unexpected error occurred"))
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}

public record ErrorResponse(string Message, object? Errors = null);