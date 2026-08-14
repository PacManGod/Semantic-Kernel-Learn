namespace ClaseSk_7.Security;

public sealed class ToolPolicyOptions
{
    public const string SectionName = "Security:ToolPolicy";

    public HashSet<string> AllowedFunctions { get; init; } =
        new(StringComparer.OrdinalIgnoreCase);
}
