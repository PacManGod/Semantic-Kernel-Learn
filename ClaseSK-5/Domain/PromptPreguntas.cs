namespace ClaseSK_5.Domain;

public sealed record PromptPreguntas(
    string Id,
    string Pregunta,
    bool Requerido,
    int Orden
    );
