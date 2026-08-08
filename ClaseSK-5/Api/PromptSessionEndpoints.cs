using ClaseSK_5.Application;

namespace ClaseSK_5.Api;

public static class PromptSessionEndpoints
{
    public static IEndpointRouteBuilder MapPromptSessionEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var grupo = endpoints.MapGroup("/api/prompt-session")
            .WithTags("Prompt Session");
        /*
         * Definir cuales son los endpoints que se van a exponer
         */

        grupo.MapPost("/", CreateSessionAsync);
        grupo.MapPost("/{id:guid}/messages", AnswerQuestionAsync);
        grupo.MapGet("/{id:guid}", GetSession);
        grupo.MapPost("/{id:guid}/generate", GenerateAsync);

        return endpoints;
    }

    private static async Task<IResult> CreateSessionAsync(
        CreateSessionPromptRequest request,
        PromptSessionService service,
        CancellationToken cancellationToken)
    {
        var session = await service.CrearAsync(request.Request, cancellationToken);
        var response = PromptSessionResponse.From(session);

        return Results.Created($"/api/prompt-session/{response.Id}", response);
    }

    private static async Task<IResult> AnswerQuestionAsync(
        Guid id,
        AnswerPromptQuestionRequest request,
        PromptSessionService service,
        CancellationToken cancellationToken)
    {
        var session = await service.RespuestasAsync(
            id,
            request.QuestionId,
            request.Answer,
            cancellationToken);

        return Results.Ok(PromptSessionResponse.From(session));
    }

    private static IResult GetSession(
        Guid id,
        PromptSessionService service)
    {
        var session = service.Get(id);
        return Results.Ok(PromptSessionResponse.From(session));
    }

    private static async Task<IResult> GenerateAsync(
        Guid id,
        PromptSessionService service,
        CancellationToken cancellationToken)
    {
        var session = await service.GenerarAsync(id, cancellationToken);
        return Results.Ok(PromptSessionResponse.From(session));
    }
}
