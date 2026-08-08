using ClaseSK_5.Domain;

namespace ClaseSK_5.Application;

public interface IPromptCoachAiService
{
    Task<AiSessionProposal> AnalizaryPromponerPreguntasAsync(
        string peticionOriginal,
        CancellationToken cancellationToken
        );

    Task<string> ArmarPromptFinalAsync(
        PromptSession session,
        CancellationToken token
        );
}
