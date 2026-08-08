namespace ClaseSK_5.Application;

public sealed class PromptCoachOptions
{
    public const string SectionName = "PromptCoach";

    public int MaximoPreguntas { get; set; } = 6;
    public int LongitudSolicitudMaxima { get; set; } = 4000;
}
