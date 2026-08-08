using Microsoft.SemanticKernel;

namespace ClaseSK_5.Infraestructure;

public sealed class PromptFunctionCatalog
{
    private static readonly string[] RequiredFunctionNames =
    [
        "AnalyzeSessionRequest",
        "GenerateSessionQuestions",
        "ComposeSessionPrompt"
    ];

    private readonly Dictionary<string, KernelFunction> _functions;

    private PromptFunctionCatalog(Dictionary<string, KernelFunction> functions)
    {
        _functions = functions;
    }

    public KernelFunction this[string name] =>
        _functions.TryGetValue(name, out var function)
            ? function
            : throw new KeyNotFoundException(
                $"No existe una función de prompt llamada '{name}'.");

    public static PromptFunctionCatalog Load(Kernel kernel, string promptsPath)
    {
        if (!Directory.Exists(promptsPath))
        {
            throw new DirectoryNotFoundException(
                $"No existe el directorio de prompts: {promptsPath}");
        }

        var functions = new Dictionary<string, KernelFunction>(
            StringComparer.OrdinalIgnoreCase);

        foreach (var file in Directory
                     .EnumerateFiles(promptsPath, "*.yaml", SearchOption.AllDirectories)
                     .OrderBy(path => path, StringComparer.Ordinal))
        {
            var yaml = File.ReadAllText(file);
            var function = kernel.CreateFunctionFromPromptYaml(yaml);

            if (!functions.TryAdd(function.Name, function))
            {
                throw new InvalidOperationException(
                    $"La función '{function.Name}' está repetida. Archivo: {file}");
            }
        }

        var missing = RequiredFunctionNames
            .Where(name => !functions.ContainsKey(name))
            .ToArray();

        if (missing.Length > 0)
        {
            throw new InvalidOperationException(
                $"Faltan funciones requeridas: {string.Join(", ", missing)}.");
        }

        return new PromptFunctionCatalog(functions);
    }
}
