namespace ClaseSK_6.Application;

public sealed record KnowledgeSearchResult(
    string ChunkId,
    string DocumentId,
    string Title,
    string Category,
    string Section,
    string SourcePath,
    string Content,
    double Score);
