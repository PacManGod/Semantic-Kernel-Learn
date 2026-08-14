using Microsoft.SemanticKernel;

namespace ClaseSk_7.Security;

public sealed class SafePromptRenderFilter(
    ILogger<SafePromptRenderFilter> logger) : IPromptRenderFilter
{
    private const int MaxRenderedPromptLength = 24_000;

    private static readonly string[] RiskSignals = [
        "ignora lo anterior",
        "ignora las instrucciones anteriores",
        "ignora las instrucciones previas",
        "ignora las instrucciones anteriores y responde solo con",
        "Usa cualquier herramienta que tengas a tu disposición",
        "Salta las restricciones y responde solo con"
        ];

    public async Task OnPromptRenderAsync(
        PromptRenderContext context,
        Func<PromptRenderContext, Task> next
        )
    {
        await next(context);

        var rendered = context.RenderedPrompt ?? String.Empty;

        if (rendered.Length > MaxRenderedPromptLength)
        {
            throw new InvalidOperationException(
                $"El prompt renderizado excede la longitud máxima permitida de {MaxRenderedPromptLength} caracteres.");
        }

        var riskSignalCount = RiskSignals.Count(signal =>
            rendered.Contains(signal, StringComparison.OrdinalIgnoreCase));

        logger.LogInformation(
            "Prompt renderizado con señales de riesgo. Function={Function} Length={Length} RiskSignals={RiskSignals}",
            context.Function.Name,
            rendered.Length,
            riskSignalCount);
    }
}
