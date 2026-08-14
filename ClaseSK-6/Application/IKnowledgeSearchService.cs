namespace ClaseSK_6.Application;

public interface IKnowledgeSearchService
{
    Task<IReadOnlyList<KnowledgeSearchResult>> SearchAsync(
        string query,
        int? top,
        CancellationToken cancellationToken);
}
