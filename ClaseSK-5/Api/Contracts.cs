namespace ClaseSK_5.Api;

public sealed record CreateSessionPromptRequest(string Request);

public sealed record AnswerPromptQuestionRequest(
    string QuestionId,
    string Answer);