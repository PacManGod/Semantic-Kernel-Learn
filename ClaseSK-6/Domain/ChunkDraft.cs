namespace ClaseSK_6.Domain;

public sealed record ChunkDraft(
    string Id,
    string DocumentId,
    string Title,
    string Category,
    string Version,
    string Section,
    string SourcePath,
    string Content)
{
    public string SearchText => $"""
        Documento: {Title}
        Categoría: {Category}
        Sección: {Section}

        {Content}
        """;
}
