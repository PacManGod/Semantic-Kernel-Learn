namespace ClaseSK_5.Application;

public sealed record AiQuestionsProposal(
    string Key,
    string Text,
    bool IsRequired,
    int Priority
    );

public sealed record AiSessionProposal(
    string Intent,
    string Domain,
    string Objective,
    IReadOnlyDictionary<string, string> KnownInformation,
    IReadOnlyList<AiQuestionsProposal> Questions
    );
