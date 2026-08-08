namespace ClaseSK_4.Models;

public sealed record CategorizacionPregunta(
    string DominioSolicitado,
    string DominioDetectado,
    IReadOnlyList<string> Preguntas
    );

public sealed record ValidarPromptResultado(
    bool EsValido,
    IReadOnlyList<string> SeccionPresente,
    IReadOnlyList<string> SeccionFaltante
    );
