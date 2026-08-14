namespace ClaseSK_6.Application;

public interface IKnowledgeIndexer
{
    Task<KnowledgeIndexReport> ReindexAsync(CancellationToken cancellationToken);
}
