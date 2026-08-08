using System.Text.Json.Serialization;

namespace ClaseSK_5.Domain;

public sealed class PromptSession
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string OriginalRequest { get; init; } = string.Empty;
    public string Intent { get; set; } = "GeneralRequest";
    public string Domain { get; set; } = "General";
    public string Objective { get; set; } = string.Empty;
    public Dictionary<string, string> KnownInformation { get; init; } =
        new(StringComparer.OrdinalIgnoreCase);
    public List<PromptPreguntas> Questions { get; init; } = [];
    public Dictionary<string, string> Answers { get; init; } =
        new(StringComparer.OrdinalIgnoreCase);
    public PromptSessionEstado Status { get; set; } =
        PromptSessionEstado.ObteniendoInformacion;
    public string? GeneratedPrompt { get; set; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    [JsonIgnore]
    internal object SyncRoot { get; } = new();

    public PromptPreguntas? ObtenerSiguientePreguntaObligatoria() => Questions
        .Where(q => q.Requerido)
        .OrderBy(q => q.Orden)
        .FirstOrDefault(q => !Answers.ContainsKey(q.Id));

    public bool TienePreguntasObligatoriasPendientes() =>
        ObtenerSiguientePreguntaObligatoria() is not null;
}
