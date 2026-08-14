namespace ClaseSK_6.Application;

public sealed record ComposePromptRequest(
    string Request,
    string? SessionContext);

public sealed record ComposePromptResponse(
    string GeneratedPrompt,
    IReadOnlyList<KnowledgeSourceResponse> Sources);

public sealed record KnowledgeSourceResponse(
    string DocumentId,
    string Title,
    string Section,
    string SourcePath,
    double Score);
