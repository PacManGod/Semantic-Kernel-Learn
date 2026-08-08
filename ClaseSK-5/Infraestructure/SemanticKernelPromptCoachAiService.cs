using System.Diagnostics;
using System.Text.Json;
using ClaseSK_5.Application;
using ClaseSK_5.Domain;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;

namespace ClaseSK_5.Infraestructure;

public sealed class SemanticKernelPromptCoachAiService(
    Kernel kernel,
    PromptFunctionCatalog catalog,
    ILogger<SemanticKernelPromptCoachAiService> logger,
    IOptions<SemanticKernelOptions> options) : IPromptCoachAiService
{
    private readonly int _maxRetryAttempts = Math.Clamp(
        options.Value.MaxRetryAttempts,
        1,
        5);

    private readonly int _initialRetryDelayMs = Math.Clamp(
        options.Value.InitialRetryDelayMs,
        100,
        30000);

    private readonly TimeSpan _invocationTimeout = TimeSpan.FromSeconds(
        Math.Clamp(options.Value.InvocationTimeoutSeconds, 1, 600));

    public async Task<AiSessionProposal> AnalizaryPromponerPreguntasAsync(
        string originalRequest,
        CancellationToken cancellationToken)
    {
        try
        {
            var analysisText = await InvokeTextAsync(
                "AnalyzeSessionRequest",
                catalog["AnalyzeSessionRequest"],
                new KernelArguments { ["request"] = originalRequest },
                cancellationToken);

            var analysis = JsonTextExtractor.DeserializeObject<AnalysisResponse>(analysisText);

            var questionsText = await InvokeTextAsync(
                "GenerateSessionQuestions",
                catalog["GenerateSessionQuestions"],
                new KernelArguments
                {
                    ["request"] = originalRequest,
                    ["analysis"] = JsonSerializer.Serialize(analysis)
                },
                cancellationToken);

            var questions = JsonTextExtractor.DeserializeObject<QuestionResponse>(questionsText);

            return new AiSessionProposal(
                analysis.Intent,
                analysis.Domain,
                analysis.Objective,
                ConvertObjectDictionaryToStringDictionary(analysis.KnownInformation),
                questions.Questions ?? []);
        }
        catch (OperationCanceledException ex)
        {
            logger.LogError(ex, "La invocación fue cancelada (timeout probablemente). GenerateSessionQuestions tardó demasiado.");
            throw;
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "No fue posible analizar la solicitud.");
            throw new PromptCoachAiException(
                "No fue posible analizar la solicitud o interpretar la respuesta del modelo.",
                exception);
        }
    }

    public async Task<string> ArmarPromptFinalAsync(
        PromptSession session,
        CancellationToken cancellationToken)
    {
        try
        {
            var sessionContext = new
            {
                session.Intent,
                session.Domain,
                session.Objective,
                session.KnownInformation,
                Questions = session.Questions.Select(question => new
                {
                    question.Id,
                    question.Pregunta,
                    question.Requerido,
                    Answer = session.Answers.GetValueOrDefault(question.Id)
                })
            };

            return await InvokeTextAsync(
                "ComposeSessionPrompt",
                catalog["ComposeSessionPrompt"],
                new KernelArguments
                {
                    ["request"] = session.OriginalRequest,
                    ["sessionContext"] = JsonSerializer.Serialize(sessionContext)
                },
                cancellationToken);
        }
        catch (OperationCanceledException ex)
        {
            logger.LogError(ex, "La invocación fue cancelada (timeout probablemente). ComposeSessionPrompt tardó demasiado.");
            throw;
        }
        catch (PromptCoachAiException)
        {
            throw;
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "No fue posible componer el prompt final.");
            throw new PromptCoachAiException(
                "No fue posible generar el prompt final.",
                exception);
        }
    }

    private async Task<string> InvokeTextAsync(
        string functionName,
        KernelFunction function,
        KernelArguments arguments,
        CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        for (int intento = 1; intento <= _maxRetryAttempts; intento++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            using var attemptCancellation =
                CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            attemptCancellation.CancelAfter(_invocationTimeout);

            try
            {
                logger.LogInformation(
                    "Invoking kernel function '{FunctionName}' (attempt {Attempt}/{MaxAttempts})",
                    functionName,
                    intento,
                    _maxRetryAttempts);

                var result = await kernel.InvokeAsync(
                    function,
                    arguments,
                    attemptCancellation.Token);

                stopwatch.Stop();
                logger.LogInformation(
                    "Kernel function '{FunctionName}' completed successfully in {ElapsedMs}ms",
                    functionName,
                    stopwatch.ElapsedMilliseconds);

                return result.GetValue<string>() ?? result.ToString();
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                stopwatch.Stop();
                logger.LogInformation(
                    "Function '{FunctionName}' was canceled by the caller after {ElapsedMs}ms",
                    functionName,
                    stopwatch.ElapsedMilliseconds);
                throw;
            }
            catch (OperationCanceledException ex) when (intento < _maxRetryAttempts)
            {

                int delayMs = _initialRetryDelayMs * (int)Math.Pow(2, intento - 1);
                logger.LogWarning(
                    ex,
                    "Function '{FunctionName}' attempt {Attempt} exceeded {TimeoutSeconds}s. Retrying in {DelayMs}ms...",
                    functionName,
                    intento,
                    _invocationTimeout.TotalSeconds,
                    delayMs);

                await Task.Delay(delayMs, cancellationToken);
            }
            catch (OperationCanceledException ex)
            {
                stopwatch.Stop();
                logger.LogError(
                    ex,
                    "Function '{FunctionName}' exceeded {TimeoutSeconds}s on all {MaxAttempts} attempts in {ElapsedMs}ms.",
                    functionName,
                    _invocationTimeout.TotalSeconds,
                    _maxRetryAttempts,
                    stopwatch.ElapsedMilliseconds);

                throw new TimeoutException(
                    $"La función de IA '{functionName}' superó el tiempo máximo de " +
                    $"{_invocationTimeout.TotalSeconds:0} segundos.",
                    ex);
            }
            catch (Exception ex)
            {
                // No reintentar otras excepciones que no sean timeout/cancelación
                stopwatch.Stop();
                logger.LogError(
                    ex,
                    "Function '{FunctionName}' failed with non-retryable error in {ElapsedMs}ms",
                    functionName,
                    stopwatch.ElapsedMilliseconds);
                throw;
            }
        }

        throw new InvalidOperationException("Estado inesperado en InvokeTextAsync.");
    }

    private static Dictionary<string, string> ConvertObjectDictionaryToStringDictionary(
        Dictionary<string, object>? source)
    {
        if (source is null)
        {
            return new Dictionary<string, string>();
        }

        var result = new Dictionary<string, string>();
        foreach (var kvp in source)
        {
            var stringValue = kvp.Value switch
            {
                null => string.Empty,
                string s => s,
                bool b => b.ToString().ToLowerInvariant(),
                _ => kvp.Value.ToString() ?? string.Empty
            };

            result[kvp.Key] = stringValue;
        }

        return result;
    }

    private sealed record AnalysisResponse(
        string Intent,
        string Domain,
        string Objective,
        Dictionary<string, object>? KnownInformation);

    private sealed record QuestionResponse(
        List<AiQuestionsProposal>? Questions);
}
