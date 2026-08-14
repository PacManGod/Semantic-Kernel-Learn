namespace ClaseSK_6.Application;

public sealed class KnowledgeOptions
{
    public const string SectionName = "Knowledge";

    public string RootPath { get; set; } = "knowledge";
    public string CollectionName { get; set; } = "prompt-coach-knowledge";
    public int MaximumChunkCharacters { get; set; } = 1400;
    public int DefaultTop { get; set; } = 4;
    public int MaximumTop { get; set; } = 8;
}
