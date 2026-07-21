using System.Net;
using System.Text.Json;
using Estudiantes.Application.Common.Exceptions;
using FluentValidation;

namespace Estudiantes.API.Middlewares;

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
        _logger.LogError(exception, "Error no controlado en la solicitud {Path}", context.Request.Path);

        var statusCode = exception switch
        {
            ValidationException => (int)HttpStatusCode.BadRequest,
            AppException appEx => appEx.StatusCode,
            _ => (int)HttpStatusCode.InternalServerError
        };

        object payload;
        if (exception is ValidationException validationEx)
        {
            payload = new
            {
                message = "Error de validación.",
                errors = validationEx.Errors.Select(x => new { x.PropertyName, x.ErrorMessage })
            };
        }
        else
        {
            payload = new { message = exception.Message };
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }
}