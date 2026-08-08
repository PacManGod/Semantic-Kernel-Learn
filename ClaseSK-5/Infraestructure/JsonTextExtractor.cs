using System.Text.Json;

namespace ClaseSK_5.Infraestructure;

internal static class JsonTextExtractor
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    public static T DeserializeObject<T>(string value)
    {
        var json = ExtractObject(value);
        var result = JsonSerializer.Deserialize<T>(json, Options);

        return result ?? throw new JsonException(
            $"No fue posible deserializar la respuesta como {typeof(T).Name}.");
    }

    private static string ExtractObject(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new JsonException("La respuesta está vacía.");
        }

        var trimmed = value.Trim();
        var firstBrace = trimmed.IndexOf('{');
        var lastBrace = trimmed.LastIndexOf('}');

        if (firstBrace < 0 || lastBrace <= firstBrace)
        {
            throw new JsonException("La respuesta no contiene un objeto JSON.");
        }

        return trimmed[firstBrace..(lastBrace + 1)];
    }
}
