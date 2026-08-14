using ClaseSK_6.Application;
using ClaseSK_6.Domain;
using CommunityToolkit.VectorData.InMemory;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.VectorData;

namespace ClaseSK_6.Infrastructure.Knowledge;

public sealed class KnowledgeIndexer(
    InMemoryVectorStore vectorStore,
    IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
    MarkdownFrontMatterParser parser,
    MarkdownChunker chunker,
    IHostEnvironment environment,
    IOptions<KnowledgeOptions> options,
    ILogger<KnowledgeIndexer> logger) : IKnowledgeIndexer
{
    private readonly KnowledgeOptions _options = options.Value;

    public async Task<KnowledgeIndexReport> ReindexAsync(
        CancellationToken cancellationToken)
    {
        var rootPath = Path.GetFullPath(Path.Combine(
            environment.ContentRootPath,
            _options.RootPath));

        if (!Directory.Exists(rootPath))
        {
            throw new DirectoryNotFoundException(
                $"No existe la carpeta de conocimiento: {rootPath}");
        }

        VectorStoreCollection<string, KnowledgeChunk> collection =
            vectorStore.GetCollection<string, KnowledgeChunk>(_options.CollectionName);

        await collection.EnsureCollectionExistsAsync(cancellationToken);

        var files = Directory
            .EnumerateFiles(rootPath, "*.md", SearchOption.AllDirectories)
            .Where(path => !Path.GetFileName(path).Equals(
                "README.md",
                StringComparison.OrdinalIgnoreCase))
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var acceptedDocuments = 0;
        var upsertedChunks = 0;
        var skipped = new List<string>();

        foreach (var path in files)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var relativePath = Path.GetRelativePath(rootPath, path)
                .Replace('\\', '/');
            var markdown = await File.ReadAllTextAsync(path, cancellationToken);

            if (!parser.TryParse(relativePath, markdown, out var document, out var error))
            {
                skipped.Add($"{relativePath}: {error}");
                continue;
            }

            if (!document!.Status.Equals("approved", StringComparison.OrdinalIgnoreCase)
                || !document.IntendedUse.Equals("rag", StringComparison.OrdinalIgnoreCase))
            {
                skipped.Add($"{relativePath}: documento no aprobado para RAG.");
                continue;
            }

            acceptedDocuments++;

            foreach (var draft in chunker.Split(document))
            {
                var vector = await embeddingGenerator.GenerateVectorAsync(
                    draft.SearchText,
                    cancellationToken: cancellationToken);

                if (vector.Length != 1024)
                {
                    throw new InvalidOperationException(
                        $"El modelo devolvió {vector.Length} dimensiones; el registro espera 1024.");
                }

                var record = new KnowledgeChunk
                {
                    Id = draft.Id,
                    DocumentId = draft.DocumentId,
                    Title = draft.Title,
                    Category = draft.Category,
                    Version = draft.Version,
                    Section = draft.Section,
                    SourcePath = draft.SourcePath,
                    Content = draft.Content,
                    Embedding = vector
                };

                await collection.UpsertAsync(record, cancellationToken);
                upsertedChunks++;
            }
        }

        logger.LogInformation(
            "Indexación terminada. Leídos: {Read}; aceptados: {Accepted}; fragmentos: {Chunks}.",
            files.Length,
            acceptedDocuments,
            upsertedChunks);

        return new KnowledgeIndexReport(
            files.Length,
            acceptedDocuments,
            upsertedChunks,
            skipped);
    }
}
