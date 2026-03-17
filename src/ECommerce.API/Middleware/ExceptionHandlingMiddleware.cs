using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ECommerce.API.Middleware;

/// <summary>
/// Global exception handling middleware.
/// Catches unhandled exceptions from the entire request pipeline and converts them
/// to structured JSON error responses, preventing stack traces from leaking to clients.
/// </summary>
/// <remarks>
/// Error response format follows RFC 7807 (Problem Details for HTTP APIs).
/// <list type="bullet">
///   <item><see cref="FluentValidation.ValidationException"/> → 400 Bad Request</item>
///   <item><see cref="Domain.Exceptions.NotFoundException"/> → 404 Not Found</item>
///   <item><see cref="Domain.Exceptions.DomainException"/> → 422 Unprocessable Entity</item>
///   <item>All other exceptions → 500 Internal Server Error</item>
/// </list>
/// </remarks>
public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    /// <summary>
    /// Initializes a new instance of <see cref="ExceptionHandlingMiddleware"/>.
    /// </summary>
    /// <param name="next">The next middleware in the pipeline.</param>
    /// <param name="logger">Logger for recording exception details.</param>
    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next   = next;
        _logger = logger;
    }

    /// <summary>
    /// Processes the HTTP request. On unhandled exceptions, writes a ProblemDetails response.
    /// </summary>
    /// <param name="context">The current HTTP context.</param>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/problem+json";

        var (statusCode, title, details) = exception switch
        {
            ValidationException validationEx => (
                StatusCodes.Status400BadRequest,
                "Validation Failed",
                (object)validationEx.Errors.Select(e => new { e.PropertyName, e.ErrorMessage })),

            Domain.Exceptions.NotFoundException notFoundEx => (
                StatusCodes.Status404NotFound,
                "Resource Not Found",
                (object)notFoundEx.Message),

            Domain.Exceptions.DomainException domainEx => (
                StatusCodes.Status422UnprocessableEntity,
                "Business Rule Violation",
                (object)domainEx.Message),

            _ => (
                StatusCodes.Status500InternalServerError,
                "Internal Server Error",
                (object)"An unexpected error occurred. Please try again later.")
        };

        context.Response.StatusCode = statusCode;

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title  = title,
            Detail = details?.ToString()
        };

        // Add validation errors as an extension so clients can display field-level messages.
        if (exception is ValidationException ve)
        {
            problem.Extensions["errors"] = ve.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray());
        }

        await context.Response.WriteAsJsonAsync(problem);
    }
}
