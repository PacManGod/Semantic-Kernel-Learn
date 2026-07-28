using Microsoft.SemanticKernel;

public sealed class PromptFunctionCatalog
{
    private static readonly string[] RequiredFunctionNames =
    [
        "AnalyzeRequest",
        "GenerateQuestions",
        "ComposeFinalPrompt",
        "EvaluatePrompt"
    ];
    private readonly Dictionary<string, KernelFunction> _functions;

    private PromptFunctionCatalog(Dictionary<string, KernelFunction> functions)
    {
        _functions = functions;
    }

    public IEnumerable<string> Names => _functions.Keys.OrderBy(name => name);

    public KernelFunction this[string name] => _functions.TryGetValue(name, out var function) ? function
        : throw new KeyNotFoundException($"No existe una plantilla llamada: '{name}'");

    public static PromptFunctionCatalog Cargar(Kernel kernel, string rutaPrompt)
    {
        if (!Directory.Exists(rutaPrompt))
        {
            throw new DirectoryNotFoundException($"El directorio no existe: {rutaPrompt}");
        }

        var functions = new Dictionary<string, KernelFunction>(StringComparer.OrdinalIgnoreCase);

        foreach (var archivo in Directory
            .EnumerateFiles(rutaPrompt, "*.yaml", SearchOption.AllDirectories)
            .OrderBy(archivo => archivo, StringComparer.Ordinal))
        {
            var yaml = File.ReadAllText(archivo);
            var function = kernel.CreateFunctionFromPromptYaml(yaml);

            if (!functions.TryAdd(function.Name, function))
            {
                throw new InvalidOperationException(
                    $"La función '{function.Name}' está definida más de una vez. Revisa el archivo '{archivo}'.");
            }
        }
        var missingFunctions = RequiredFunctionNames
            .Where(name => !functions.ContainsKey(name))
            .ToArray();

        if (missingFunctions.Length > 0)
        {
            throw new InvalidOperationException(
                $"Faltan funciones de prompt requeridas: {string.Join(", ", missingFunctions)}.");
        }

        return new PromptFunctionCatalog(functions);
    }

}
