using Microsoft.Extensions.VectorData;

namespace ClaseSK_6.Domain;

public sealed class KnowledgeChunk
{
    [VectorStoreKey]
    public required string Id { get; init; }

    [VectorStoreData(IsIndexed = true)]
    public required string DocumentId { get; init; }

    [VectorStoreData]
    public required string Title { get; init; }

    [VectorStoreData(IsIndexed = true)]
    public required string Category { get; init; }

    [VectorStoreData]
    public required string Version { get; init; }

    [VectorStoreData]
    public required string Section { get; init; }

    [VectorStoreData]
    public required string SourcePath { get; init; }

    [VectorStoreData]
    public required string Content { get; init; }

    [VectorStoreVector(
        dimensions: 1024,
        DistanceFunction = DistanceFunction.CosineSimilarity)]
    public ReadOnlyMemory<float> Embedding { get; init; }
}
