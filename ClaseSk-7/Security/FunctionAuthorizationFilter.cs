using System.Diagnostics;
using Microsoft.SemanticKernel;

namespace ClaseSk_7.Security;

public sealed class FunctionAuthorizationFilter(
    ToolPolicy policy,
    InputSecurityValidator validator,
    ILogger<FunctionAuthorizationFilter> logger) : IFunctionInvocationFilter
{
    public async Task OnFunctionInvocationAsync(
        FunctionInvocationContext context,
        Func<FunctionInvocationContext, Task> next)
    {
        var plugin = context.Function.PluginName;
        var function = context.Function.Name;

        if (string.IsNullOrWhiteSpace(plugin))
        {
            await next(context);
            return;
        }

        var fullyQualifiedName = $"{plugin}.{function}";

        if (!policy.IsAllowed(fullyQualifiedName))
        {
            logger.LogWarning(
                "Intento de invocación de función no autorizada. Function={Function}",
                fullyQualifiedName);
            throw new System.Security.SecurityException(
                $"La función '{fullyQualifiedName}' no está permitida por la política de seguridad.");
        }

        var safeArguments = context.Arguments
            .ToDictionary(kvp => kvp.Key, kvp => (object?)kvp.Value);

        var validation = validator.ValidateArguments(safeArguments);

        if (!validation.IsValid)
        {
            logger.LogWarning(
                "Intento de invocación de función con argumentos no válidos. Function={Function}, Reason={Reason}",
                fullyQualifiedName, validation.Reason);
            throw new ArgumentException(validation.Reason ?? "Argumentos no válidos.");
        }

        var started = Stopwatch.GetTimestamp();
        try
        {
            logger.LogInformation(
                "Herramienta de autorización de función invocada. Function={Function}, ArgumentCount={ArgumentCount}",
                fullyQualifiedName, context.Arguments.Count);

            await next(context);

            logger.LogInformation(
                "Herramienta de autorización de función completada. Function={Function}, DurationMs={DurationMs:F1}",
                fullyQualifiedName, Stopwatch.GetElapsedTime(started).TotalMilliseconds);
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Error durante la invocación de la función. Function={Function}, DurationMs={DurationMs:F1}",
                fullyQualifiedName, Stopwatch.GetElapsedTime(started).TotalMilliseconds);
            throw;
        }
    }
}
