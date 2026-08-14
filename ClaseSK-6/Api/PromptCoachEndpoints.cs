using ClaseSK_6.Application;
using ClaseSK_6.Infrastructure.Prompting;

namespace ClaseSK_6.Api;

public static class PromptCoachEndpoints
{
    public static IEndpointRouteBuilder MapPromptCoachEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/prompt-coach/compose", async (
            ComposePromptRequest request,
            PromptComposerService service,
            CancellationToken cancellationToken) =>
        {
            var response = await service.ComposeAsync(
                request,
                cancellationToken);

            return Results.Ok(response);
        })
        .WithTags("Prompt Coach");

        return endpoints;
    }
}
