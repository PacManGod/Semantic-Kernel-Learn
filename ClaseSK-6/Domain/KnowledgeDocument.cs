namespace ClaseSK_6.Domain;

public sealed record KnowledgeDocument(
    string Id,
    string Title,
    string Category,
    string Version,
    string Status,
    string IntendedUse,
    string SourcePath,
    string Content);
