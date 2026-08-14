using System.Security.Cryptography;
using System.Text;
using ClaseSK_6.Domain;
using Microsoft.Extensions.Options;
using ClaseSK_6.Application;

namespace ClaseSK_6.Infrastructure.Knowledge;

public sealed class MarkdownChunker(IOptions<KnowledgeOptions> options)
{
    private readonly int _maximumCharacters = Math.Clamp(
        options.Value.MaximumChunkCharacters,
        300,
        5000);

    public IReadOnlyList<ChunkDraft> Split(KnowledgeDocument document)
    {
        var sections = ReadSections(document.Content);
        var chunks = new List<ChunkDraft>();

        foreach (var section in sections)
        {
            var parts = SplitLongSection(section.Content);
            for (var index = 0; index < parts.Count; index++)
            {
                var sectionName = parts.Count == 1
                    ? section.Title
                    : $"{section.Title} — parte {index + 1}";

                var id = CreateStableId(
                    document.Id,
                    sectionName,
                    parts[index]);

                chunks.Add(new ChunkDraft(
                    id,
                    document.Id,
                    document.Title,
                    document.Category,
                    document.Version,
                    sectionName,
                    document.SourcePath,
                    parts[index]));
            }
        }

        return chunks;
    }

    private static IReadOnlyList<MarkdownSection> ReadSections(string markdown)
    {
        var lines = markdown.Replace("\r\n", "\n").Split('\n');
        var sections = new List<MarkdownSection>();
        var currentTitle = "Introducción";
        var current = new StringBuilder();

        void Flush()
        {
            var content = current.ToString().Trim();
            if (!string.IsNullOrWhiteSpace(content))
            {
                sections.Add(new MarkdownSection(currentTitle, content));
            }
            current.Clear();
        }

        foreach (var line in lines)
        {
            var trimmed = line.TrimStart();
            if (trimmed.StartsWith("## ") || trimmed.StartsWith("### "))
            {
                Flush();
                currentTitle = trimmed.TrimStart('#').Trim();
                continue;
            }

            if (trimmed.StartsWith("# "))
            {
                continue;
            }

            current.AppendLine(line);
        }

        Flush();
        return sections;
    }

    private IReadOnlyList<string> SplitLongSection(string content)
    {
        if (content.Length <= _maximumCharacters)
        {
            return [content];
        }

        var paragraphs = content
            .Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var result = new List<string>();
        var current = new StringBuilder();

        foreach (var paragraph in paragraphs)
        {
            if (current.Length > 0 && current.Length + paragraph.Length + 2 > _maximumCharacters)
            {
                result.Add(current.ToString().Trim());
                current.Clear();
            }

            if (paragraph.Length > _maximumCharacters && current.Length == 0)
            {
                for (var offset = 0; offset < paragraph.Length; offset += _maximumCharacters)
                {
                    result.Add(paragraph.Substring(
                        offset,
                        Math.Min(_maximumCharacters, paragraph.Length - offset)));
                }
                continue;
            }

            if (current.Length > 0)
            {
                current.AppendLine().AppendLine();
            }
            current.Append(paragraph);
        }

        if (current.Length > 0)
        {
            result.Add(current.ToString().Trim());
        }

        return result;
    }

    private static string CreateStableId(
        string documentId,
        string section,
        string content)
    {
        var input = $"{documentId}|{section}|{content}";
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return $"{documentId}-{Convert.ToHexString(hash)[..16].ToLowerInvariant()}";
    }

    private sealed record MarkdownSection(string Title, string Content);
}
