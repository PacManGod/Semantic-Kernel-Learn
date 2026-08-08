using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using ClaseSK_5.Domain;
using Microsoft.Extensions.Options;

namespace ClaseSK_5.Application;

public sealed partial class QuestionPolicy(
    IOptions<PromptCoachOptions> options
    )
{
    private readonly int _MaximoPreguntas =
        Math.Clamp(
            options.Value.MaximoPreguntas,
            1,
            12
            );

    public IReadOnlyList<PromptPreguntas> Normalizar(
        string domino,
        IEnumerable<AiQuestionsProposal> propuestas)
    {
        var normalizado = propuestas
            .Where(EsUsable)
            .Select(pregunta => new AiQuestionsProposal(
                NormalizeKey(pregunta.Key),
                pregunta.Text.Trim(),
                pregunta.IsRequired,
                Math.Max(1, pregunta.Priority)))
            .Where(pregunta => !string.IsNullOrWhiteSpace(pregunta.Key))
            .GroupBy(pregunta => pregunta.Key, StringComparer.OrdinalIgnoreCase)
            .Select(grupo => grupo.OrderBy(pregunta => pregunta.Priority).First())
            .GroupBy(pregunta => NormalizeText(pregunta.Text), StringComparer.OrdinalIgnoreCase)
            .Select(grupo => grupo.OrderBy(pregunta => pregunta.Priority).First())
            .OrderByDescending(pregunta => pregunta.IsRequired)
            .ThenBy(pregunta => pregunta.Priority)
            .ToList();

        foreach (var fallback in GetFallbackQuestions(domino))
        {
            if (normalizado.Any(pregunta =>
                pregunta.Key.Equals(fallback.Key, StringComparison.OrdinalIgnoreCase)))
            {
                continue;
            }

            normalizado.Add(fallback);
        }

        return normalizado
            .OrderByDescending(question => question.IsRequired)
            .ThenBy(question => question.Priority)
            .Take(_MaximoPreguntas)
            .Select((question, index) => new PromptPreguntas(
                question.Key,
                question.Text,
                question.IsRequired,
                index + 1))
            .ToArray();
    }
    private static IEnumerable<AiQuestionsProposal> GetFallbackQuestions(string domain)
    {
        if (domain.Contains("sql", StringComparison.OrdinalIgnoreCase)
            || domain.Contains("database", StringComparison.OrdinalIgnoreCase))
        {
            return
            [
                new("artifact", "Comparte el procedimiento, consulta o fragmento SQL que debe analizarse.", true, 10),
                new("optimizationGoal", "¿Qué aspecto deseas mejorar: rendimiento, seguridad, legibilidad o mantenimiento?", true, 20),
                new("environment", "¿Qué motor y versión de base de datos utilizas?", true, 30),
                new("observedProblem", "¿Qué comportamiento o problema observas actualmente?", false, 40),
                new("constraints", "¿Qué restricciones técnicas deben respetarse?", false, 50)
            ];
        }

        if (domain.Contains("dotnet", StringComparison.OrdinalIgnoreCase)
            || domain.Contains("c#", StringComparison.OrdinalIgnoreCase)
            || domain.Contains("code", StringComparison.OrdinalIgnoreCase))
        {
            return
            [
                new("artifact", "Comparte el código o componente que debe analizarse.", true, 10),
                new("expectedResult", "¿Cuál es el resultado esperado?", true, 20),
                new("environment", "¿Qué lenguaje, framework y versión utilizas?", true, 30),
                new("observedProblem", "¿Qué error o comportamiento actual observas?", false, 40),
                new("constraints", "¿Qué restricciones deben respetarse?", false, 50)
            ];
        }

        return
        [
            new("targetOutcome", "¿Cuál es el resultado concreto que deseas obtener?", true, 10),
            new("context", "¿Qué contexto necesita conocer el modelo?", true, 20),
            new("constraints", "¿Qué restricciones deben respetarse?", false, 30),
            new("outputFormat", "¿En qué formato deseas recibir la respuesta?", false, 40)
        ];
    }

    private static string NormalizeKey(string value)
    {
        var decomposed = value.Trim().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder();


        foreach (var caracter in decomposed)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(caracter);
            if (category != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(caracter);
            }
        }

        var palabras = NonAlphaNumericRegex()
            .Split(builder.ToString().Normalize(NormalizationForm.FormC))
            .Where(palabra => !string.IsNullOrWhiteSpace(palabra))
            .ToArray();

        if (palabras.Length == 0)
        {
            return string.Empty;
        }

        var PrimeraPalabra = palabras[0].ToLowerInvariant();
        var RestoPalabras = palabras.Skip(1)
            .Select(palabra => char.ToUpperInvariant(palabra[0]) + palabra[1..].ToLowerInvariant());

        return PrimeraPalabra + string.Concat(RestoPalabras);
    }

    private static bool EsUsable(AiQuestionsProposal preguntas) =>
                !string.IsNullOrWhiteSpace(preguntas.Key) &&
        !string.IsNullOrWhiteSpace(preguntas.Text);

    private static string NormalizeText(string value) =>
        WhitespaceRegex().Replace(value.Trim().ToLowerInvariant(), " ");

    [GeneratedRegex("[^a-zA-Z0-9]+")]
    private static partial Regex NonAlphaNumericRegex();

    [GeneratedRegex("\\s+")]
    private static partial Regex WhitespaceRegex();
}
