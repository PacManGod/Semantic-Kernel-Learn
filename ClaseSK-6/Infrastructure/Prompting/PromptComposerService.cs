using System.Text;
using ClaseSK_6.Application;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace ClaseSK_6.Infrastructure.Prompting;

public sealed class PromptComposerService(
    Kernel kernel,
    IKnowledgeSearchService knowledgeSearch,
    IHostEnvironment environment)
{
    public async Task<ComposePromptResponse> ComposeAsync(
        ComposePromptRequest request,
        CancellationToken cancellationToken)
    {
        var originalRequest = request.Request?.Trim() ?? string.Empty;
        if (originalRequest.Length < 3)
        {
            throw new ArgumentException(
                "La solicitud debe tener al menos tres caracteres.",
                nameof(request));
        }

        if (kernel.Services.GetService<IChatCompletionService>() is null)
        {
            throw new InvalidOperationException(
                "No hay un servicio de chat configurado. Define AI__DeepSeek__ApiKey.");
        }

        var retrievalQuery = $"""
            Solicitud: {originalRequest}
            Contexto conocido: {request.SessionContext ?? "No proporcionado"}
            Busca reglas, preguntas y criterios útiles para construir un prompt de alta calidad.
            """;

        var sources = await knowledgeSearch.SearchAsync(
            retrievalQuery,
            top: 4,
            cancellationToken);

        var knowledgeContext = BuildKnowledgeContext(sources);
        var promptPath = Path.Combine(
            environment.ContentRootPath,
            "Prompts",
            "PromptCoach",
            "ComposeWithKnowledge.txt");

        var template = await File.ReadAllTextAsync(promptPath, cancellationToken);
        var arguments = new KernelArguments
        {
            ["request"] = originalRequest,
            ["sessionContext"] = request.SessionContext ?? "No proporcionado",
            ["knowledgeContext"] = knowledgeContext
        };

        var result = await kernel.InvokePromptAsync(
            template,
            arguments,
            cancellationToken: cancellationToken);

        return new ComposePromptResponse(
            result.ToString().Trim(),
            sources.Select(source => new KnowledgeSourceResponse(
                source.DocumentId,
                source.Title,
                source.Section,
                source.SourcePath,
                source.Score)).ToArray());
    }

    private static string BuildKnowledgeContext(
        IReadOnlyList<KnowledgeSearchResult> sources)
    {
        if (sources.Count == 0)
        {
            return "No se recuperó conocimiento adicional.";
        }

        var builder = new StringBuilder();
        foreach (var source in sources)
        {
            builder.AppendLine($"[Fuente: {source.Title}]");
            builder.AppendLine($"Sección: {source.Section}");
            builder.AppendLine(source.Content);
            builder.AppendLine();
        }

        return builder.ToString().Trim();
    }
}
