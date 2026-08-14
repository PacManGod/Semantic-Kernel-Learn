using ClaseSK_6.Application;

namespace ClaseSK_6.Api;

public static class KnowledgeEndpoints
{
    public static IEndpointRouteBuilder MapKnowledgeEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/knowledge")
            .WithTags("Knowledge");

        group.MapPost("/reindex", async (
            IKnowledgeIndexer indexer,
            CancellationToken cancellationToken) =>
        {
            var report = await indexer.ReindexAsync(cancellationToken);
            return Results.Ok(report);
        });

        group.MapGet("/search", async (
            string query,
            int? top,
            IKnowledgeSearchService searchService,
            CancellationToken cancellationToken) =>
        {
            var results = await searchService.SearchAsync(
                query,
                top,
                cancellationToken);

            return Results.Ok(new
            {
                query,
                count = results.Count,
                results
            });
        });

        return endpoints;
    }
}
