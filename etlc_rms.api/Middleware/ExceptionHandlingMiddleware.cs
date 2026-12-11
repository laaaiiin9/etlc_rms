using System.Text.Json;
using etlc_rms.contracts.Common;
using etlc_rms.domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace etlc_rms.api.Middleware;

public sealed class ExceptionHandlingMiddleware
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

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        var correlationId = context.Items[CorrelationIdMiddleware.ItemKey]?.ToString();

        int statusCode;
        string message;

        switch (ex)
        {
            case ArgumentException argEx:
                statusCode = StatusCodes.Status400BadRequest;
                message = argEx.Message;
                break;

            case UnauthorizedAccessException unauthEx:
                statusCode = StatusCodes.Status401Unauthorized;
                message = string.IsNullOrWhiteSpace(unauthEx.Message) ? "Authentication required." : unauthEx.Message;
                break;

            case KeyNotFoundException notFoundEx:
                statusCode = StatusCodes.Status404NotFound;
                message = string.IsNullOrWhiteSpace(notFoundEx.Message) ? "Resource not found." : notFoundEx.Message;
                break;

            case DomainException domainEx when string.Equals(domainEx.Code, "CONFLICT", StringComparison.OrdinalIgnoreCase):
                statusCode = StatusCodes.Status409Conflict;
                message = domainEx.Message;
                break;

            case DomainException domainEx:
                statusCode = StatusCodes.Status422UnprocessableEntity;
                message = domainEx.Message;
                break;

            case DbUpdateConcurrencyException:
                statusCode = StatusCodes.Status409Conflict;
                message = "The record was modified by another operation. Please reload and try again.";
                break;

            default:
                statusCode = StatusCodes.Status500InternalServerError;
                message = "An unexpected error occurred. Please try again or contact support.";
                _logger.LogError(ex, "Unhandled exception. CorrelationId={CorrelationId}", correlationId);
                break;
        }

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var response = ApiResponse<object>.Fail(message);
        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}
