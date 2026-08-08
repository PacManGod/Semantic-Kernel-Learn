using ClaseSK_5.Application;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace ClaseSK_5.Api;

public sealed class ApiExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (status, title) = exception switch
        {
            SessionNoEncontradaException => (StatusCodes.Status404NotFound, "Sesión no encontrada"),
            EstadoInvalidoDeSesionException => (StatusCodes.Status409Conflict, "Estado de sesión inválido"),
            PromptCoachValidarException => (StatusCodes.Status400BadRequest, "Solicitud inválida"),
            PromptCoachAiException => (StatusCodes.Status502BadGateway, "Error del servicio de IA"),
            _ => (StatusCodes.Status500InternalServerError, "Error inesperado")
        };

        if (status >= 500)
        {
            logger.LogError(exception, "Error procesando la solicitud de Prompt Coach.");
        }

        httpContext.Response.StatusCode = status;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = exception.Message
            },
            Exception = exception
        });
    }
}
