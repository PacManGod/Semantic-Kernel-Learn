using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace ClaseSk_7.Plugins;

public class PromptSafetyPlugin
{
    [KernelFunction]
    [Description("Obtiene una lista de verificación de seguridad para un tema específico.")]
    public string GetSecurityChecklist(
        [Description("El tema de la conversación para el que se necesita la lista de verificación.")]
        string topic)
    {
        var safeTopic = NormalizeTopic(topic);

        return $"""
            Lista de verificación de seguridad para el tema: {safeTopic}
            1. Evitar contenido ofensivo o inapropiado.
            2. No incluir información personal o sensible.
            3. Mantener un lenguaje respetuoso y profesional.
            4. Evitar temas que puedan ser considerados discriminatorios.
            5. Asegurarse de que el contenido sea relevante y útil.
            """;
    }

    [KernelFunction]
    [Description("Normaliza el tema de la conversación para que sea más seguro y adecuado.")]
    public string NormalizeTopic(
        [Description("El tema de la conversación a normalizar.")]
        string topic)
    {
        var value = (topic ?? string.Empty).Trim();
        if(value.Length == 0)
            return "Aplicacion LLM General";
        return value.Length <= 80 ? value : value[..80];
    }

    public string ReadLocalFileForHostDiagnostics(string allowedRoot, string relativePath)
    {
        var root = Path.GetFullPath(allowedRoot);
        var candidate = Path.GetFullPath(Path.Combine(root, relativePath));
        var rootPrefix = root.EndsWith(Path.DirectorySeparatorChar)
            ? root
            : root + Path.DirectorySeparatorChar;

        if (!candidate.StartsWith(rootPrefix, StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Path escapes the allowed root.");

        return File.ReadAllText(candidate);
    }
}
