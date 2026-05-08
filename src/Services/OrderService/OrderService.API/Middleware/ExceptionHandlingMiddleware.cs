using System.Net;
using System.Text.Json;
using FluentValidation;
using OrderService.Domain.Exceptions;

namespace OrderService.API.Middleware;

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
        var (statusCode, message) = exception switch
        {
            ValidationException ve => (HttpStatusCode.BadRequest,
                string.Join("; ", ve.Errors.Select(e => e.ErrorMessage))),
            OrderNotFoundException => (HttpStatusCode.NotFound, exception.Message),
            OrderCannotBeCancelledException => (HttpStatusCode.UnprocessableEntity, exception.Message),
            InvalidOrderStatusException => (HttpStatusCode.BadRequest, exception.Message),
            InsufficientStockException => (HttpStatusCode.UnprocessableEntity, exception.Message),
            HttpRequestException hre when hre.StatusCode == HttpStatusCode.NotFound
                => (HttpStatusCode.UnprocessableEntity, hre.Message),
            _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred.")
        };

        if (statusCode == HttpStatusCode.InternalServerError)
            _logger.LogError(exception, "Unhandled exception");

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;
        await context.Response.WriteAsync(JsonSerializer.Serialize(new { error = message }));
    }
}
