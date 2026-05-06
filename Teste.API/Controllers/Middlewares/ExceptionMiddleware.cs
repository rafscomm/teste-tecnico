using System.Net;
using Teste.Domain.Validation;

namespace Teste.API.Controllers.Middlewares;
//Middleware personalizado que captura excecoes personalizadas e retorna ao usuario
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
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
        catch (DomainExceptionValidation ex)
        {
            _logger.LogWarning("Validação de domínio: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex, HttpStatusCode.BadRequest, "Erro de Validação");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro não tratado.");
            await HandleExceptionAsync(context, ex, HttpStatusCode.InternalServerError, "Erro Interno do Servidor");
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception, HttpStatusCode statusCode,
        string title)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = new
        {
            Status = context.Response.StatusCode,
            Title = title,
            Detail = exception.Message
        };

        return context.Response.WriteAsJsonAsync(response);
    }
}