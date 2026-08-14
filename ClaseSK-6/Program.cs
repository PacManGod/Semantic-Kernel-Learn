using ClaseSK_6.Api;
using ClaseSK_6.Application;
using ClaseSK_6.Infrastructure.Knowledge;
using ClaseSK_6.Infrastructure.Prompting;
using CommunityToolkit.VectorData.InMemory;
using Microsoft.Extensions.AI;
using Microsoft.SemanticKernel;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<KnowledgeOptions>(
    builder.Configuration.GetSection(KnowledgeOptions.SectionName));

builder.Services.AddSingleton(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var kernelBuilder = Kernel.CreateBuilder();

    var embeddingModel = configuration["AI:Embeddings:Model"]
        ?? "qwen3-embedding:0.6b";
    var embeddingEndpoint = configuration["AI:Embeddings:Endpoint"]
        ?? "http://localhost:11434";

#pragma warning disable SKEXP0070
    kernelBuilder.AddOllamaEmbeddingGenerator(
        modelId: embeddingModel,
        endpoint: new Uri(embeddingEndpoint));
#pragma warning restore SKEXP0070

    var deepSeekApiKey = Environment
        .GetEnvironmentVariable("AI__DeepSeek__ApiKey")?.Trim()
        ?? configuration["AI:DeepSeek:ApiKey"]?.Trim();

    if (!string.IsNullOrWhiteSpace(deepSeekApiKey))
    {
        var chatModel = configuration["AI:DeepSeek:Model"]
            ?? "deepseek-v4-flash";
        var chatEndpoint = configuration["AI:DeepSeek:Endpoint"]
            ?? "https://api.deepseek.com/v1";

        kernelBuilder.AddOpenAIChatCompletion(
            modelId: chatModel,
            apiKey: deepSeekApiKey,
            endpoint: new Uri(chatEndpoint));
    }

    return kernelBuilder.Build();
});

builder.Services.AddSingleton(sp =>
    sp.GetRequiredService<Kernel>()
        .Services
        .GetRequiredService<IEmbeddingGenerator<string, Embedding<float>>>());

builder.Services.AddSingleton(_ => new InMemoryVectorStore());
builder.Services.AddSingleton<MarkdownFrontMatterParser>();
builder.Services.AddSingleton<MarkdownChunker>();
builder.Services.AddSingleton<IKnowledgeIndexer, KnowledgeIndexer>();
builder.Services.AddSingleton<IKnowledgeSearchService, VectorKnowledgeSearchService>();
builder.Services.AddSingleton<PromptComposerService>();

builder.Services.AddProblemDetails();

var app = builder.Build();
app.UseExceptionHandler();

app.MapGet("/", () => Results.Ok(new
{
    application = "Prompt Coach",
    classNumber = 6,
    feature = "RAG, embeddings y búsqueda vectorial",
    endpoints = new[]
    {
        "POST /api/knowledge/reindex",
        "GET /api/knowledge/search?query=...&top=3",
        "POST /api/prompt-coach/compose"
    }
}));

app.MapKnowledgeEndpoints();
app.MapPromptCoachEndpoints();

try
{
    var indexer = app.Services.GetRequiredService<IKnowledgeIndexer>();
    var report = await indexer.ReindexAsync(CancellationToken.None);
    app.Logger.LogInformation(
        "Knowledge inicializado: {Documents} documentos y {Chunks} fragmentos.",
        report.DocumentsAccepted,
        report.ChunksUpserted);
}
catch (Exception exception)
{
    app.Logger.LogWarning(
        exception,
        "No se pudo indexar al iniciar. Verifica Ollama y ejecuta POST /api/knowledge/reindex.");
}

app.Run();

public partial class Program;
