using EjercicioAcademiaCRUDGenerico.Shared.Exceptions;
using System.Net;
using System.Text.Json;

namespace EjercicioAcademiaCRUDGenerico.Shared.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
            _logger.LogError(ex, "Excepción no manejada");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        object response;

        switch (exception)
        {
            case EntityNotFoundException:
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                response = new
                {
                    message = exception.Message,
                    type = exception.GetType().Name,
                    timestamp = DateTime.UtcNow
                };
                break;
            case EntityValidationException validationEx:
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                response = new
                {
                    message = exception.Message,
                    type = exception.GetType().Name,
                    errors = validationEx.Errors,
                    timestamp = DateTime.UtcNow
                };
                break;
            case InvalidEntityException:
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                response = new
                {
                    message = exception.Message,
                    type = exception.GetType().Name,
                    timestamp = DateTime.UtcNow
                };
                break;
            default:
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                response = new
                {
                    message = "Error interno del servidor",
                    type = exception.GetType().Name,
                    timestamp = DateTime.UtcNow
                };
                break;
        }

        return context.Response.WriteAsJsonAsync(response);
    }
}
