namespace ClaseSK_6.Application;

public sealed record KnowledgeIndexReport(
    int DocumentsRead,
    int DocumentsAccepted,
    int ChunksUpserted,
    IReadOnlyList<string> SkippedFiles);
