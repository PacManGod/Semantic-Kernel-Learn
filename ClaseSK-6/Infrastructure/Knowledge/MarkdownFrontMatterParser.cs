using ClaseSK_6.Domain;

namespace ClaseSK_6.Infrastructure.Knowledge;

public sealed class MarkdownFrontMatterParser
{
    public bool TryParse(
        string sourcePath,
        string markdown,
        out KnowledgeDocument? document,
        out string? error)
    {
        document = null;
        error = null;

        var normalized = markdown.Replace("\r\n", "\n");
        var lines = normalized.Split('\n');

        if (lines.Length < 3 || lines[0].Trim() != "---")
        {
            error = "No contiene front matter.";
            return false;
        }

        var closingIndex = Array.FindIndex(lines, 1, line => line.Trim() == "---");
        if (closingIndex < 0)
        {
            error = "El front matter no tiene cierre.";
            return false;
        }

        var metadata = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        for (var index = 1; index < closingIndex; index++)
        {
            var line = lines[index];
            if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith('-'))
            {
                continue;
            }

            var separator = line.IndexOf(':');
            if (separator <= 0)
            {
                continue;
            }

            var key = line[..separator].Trim();
            var value = line[(separator + 1)..].Trim().Trim('"', '\'');
            if (!string.IsNullOrWhiteSpace(key))
            {
                metadata[key] = value;
            }
        }

        var requiredKeys = new[]
        {
            "id", "title", "category", "version", "status", "intended_use"
        };

        var missing = requiredKeys
            .Where(key => !metadata.TryGetValue(key, out var value) || string.IsNullOrWhiteSpace(value))
            .ToArray();

        if (missing.Length > 0)
        {
            error = $"Metadatos faltantes: {string.Join(", ", missing)}.";
            return false;
        }

        var content = string.Join('\n', lines.Skip(closingIndex + 1)).Trim();
        if (string.IsNullOrWhiteSpace(content))
        {
            error = "El documento no contiene texto después del front matter.";
            return false;
        }

        document = new KnowledgeDocument(
            metadata["id"],
            metadata["title"],
            metadata["category"],
            metadata["version"],
            metadata["status"],
            metadata["intended_use"],
            sourcePath,
            content);

        return true;
    }
}
