using ClaseSK_6.Application;
using ClaseSK_6.Domain;
using CommunityToolkit.VectorData.InMemory;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.VectorData;

namespace ClaseSK_6.Infrastructure.Knowledge;

public sealed class VectorKnowledgeSearchService(
    InMemoryVectorStore vectorStore,
    IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
    IOptions<KnowledgeOptions> options) : IKnowledgeSearchService
{
    private readonly KnowledgeOptions _options = options.Value;

    public async Task<IReadOnlyList<KnowledgeSearchResult>> SearchAsync(
        string query,
        int? top,
        CancellationToken cancellationToken)
    {
        var normalizedQuery = query?.Trim() ?? string.Empty;
        if (normalizedQuery.Length < 3)
        {
            throw new ArgumentException(
                "La consulta debe tener al menos tres caracteres.",
                nameof(query));
        }

        var effectiveTop = Math.Clamp(
            top ?? _options.DefaultTop,
            1,
            Math.Max(1, _options.MaximumTop));

        var queryVector = await embeddingGenerator.GenerateVectorAsync(
            normalizedQuery,
            cancellationToken: cancellationToken);

        VectorStoreCollection<string, KnowledgeChunk> collection =
            vectorStore.GetCollection<string, KnowledgeChunk>(_options.CollectionName);

        await collection.EnsureCollectionExistsAsync(cancellationToken);

        var results = new List<KnowledgeSearchResult>();
        await foreach (var result in collection.SearchAsync(
            queryVector,
            top: effectiveTop,
            cancellationToken: cancellationToken))
        {
            results.Add(new KnowledgeSearchResult(
                result.Record.Id,
                result.Record.DocumentId,
                result.Record.Title,
                result.Record.Category,
                result.Record.Section,
                result.Record.SourcePath,
                result.Record.Content,
                Math.Round(result.Score ?? 0, 4)));
        }

        return results;
    }
}
