using FluentValidation;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.Json;
using Equipment.API.DTOs;

namespace Equipment.API.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        IWebHostEnvironment env,
        ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _env = env;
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
        var correlationId = context.Items["X-Correlation-ID"]?.ToString() ?? "unknown";

        _logger.LogError(
            exception,
            "Unhandled exception occurred. CorrelationId: {CorrelationId}, Message: {Message}, StackTrace: {StackTrace}",
            correlationId,
            exception.Message,
            exception.StackTrace);

        var (statusCode, message) = GetErrorDetails(exception);

        var errorResponse = new ErrorResponse
        {
            StatusCode = statusCode,
            Message = message,
            Details = _env.IsDevelopment()
                ? $"{exception.Message}\n\nStack Trace:\n{exception.StackTrace}"
                : null,
            CorrelationId = correlationId,
            Timestamp = DateTime.UtcNow
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = _env.IsDevelopment()
        };

        var json = JsonSerializer.Serialize(errorResponse, jsonOptions);
        await context.Response.WriteAsync(json);
    }

    private (int statusCode, string message) GetErrorDetails(Exception exception)
    {
        return exception switch
        {
            ValidationException validationEx => (
                StatusCodes.Status400BadRequest,
                GetValidationErrorMessage(validationEx)),

            UnauthorizedAccessException => (
                StatusCodes.Status401Unauthorized,
                "You are not authorized to access this resource"),

            KeyNotFoundException => (
                StatusCodes.Status404NotFound,
                "The requested resource was not found"),

            DbUpdateException dbEx => (
                StatusCodes.Status500InternalServerError,
                _env.IsDevelopment()
                    ? $"Database error: {dbEx.InnerException?.Message ?? dbEx.Message}"
                    : "A database error occurred while processing your request"),

            _ => (
                StatusCodes.Status500InternalServerError,
                _env.IsDevelopment()
                    ? exception.Message
                    : "An unexpected error occurred. Please try again later")
        };
    }

    private string GetValidationErrorMessage(ValidationException validationException)
    {
        var errors = validationException.Errors
            .Select(e => $"{e.PropertyName}: {e.ErrorMessage}")
            .ToList();

        if (errors.Count == 1)
        {
            return errors[0];
        }

        return $"Validation failed: {string.Join("; ", errors)}";
    }
}
