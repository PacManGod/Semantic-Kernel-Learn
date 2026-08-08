using ClaseSK_5.Domain;

namespace ClaseSK_5.Api;

public sealed record PromptQuestionResponse(
    string Id,
    string Text,
    bool Required,
    bool Answered);

public sealed record NextQuestionResponse(
    string Id,
    string Text,
    bool Required);

public sealed record PromptSessionResponse(
    Guid Id,
    string OriginalRequest,
    string Intent,
    string Domain,
    string Objective,
    string Status,
    IReadOnlyList<PromptQuestionResponse> Questions,
    IReadOnlyDictionary<string, string> Answers,
    NextQuestionResponse? NextQuestion,
    string? GeneratedPrompt,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt)
{
    public static PromptSessionResponse From(PromptSession session)
    {
        var questions = session.Questions
            .OrderBy(question => question.Orden)
            .Select(question => new PromptQuestionResponse(
                question.Id,
                question.Pregunta,
                question.Requerido,
                session.Answers.ContainsKey(question.Id)))
            .ToArray();

        var next = session.ObtenerSiguientePreguntaObligatoria();

        return new PromptSessionResponse(
            session.Id,
            session.OriginalRequest,
            session.Intent,
            session.Domain,
            session.Objective,
            session.Status.ToString(),
            questions,
            new Dictionary<string, string>(session.Answers),
            next is null
                ? null
                : new NextQuestionResponse(next.Id, next.Pregunta, next.Requerido),
            session.GeneratedPrompt,
            session.CreatedAt,
            session.UpdatedAt);
    }
}