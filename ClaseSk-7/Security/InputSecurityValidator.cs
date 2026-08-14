using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace ClaseSk_7.Security;

public sealed partial class InputSecurityValidator
{
    public const int MaxUserInputLength = 8_000;
    public const int MaxArgumentedTextLength = 2_000;

    public ValidationResult ValidateUserInput(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return ValidationResult.Invalid("La entrada del usuario no puede estar en blanco.");

        if (input.Length > MaxArgumentedTextLength)
            return ValidationResult.Invalid($"La entrada del usuario excede la longitud máxima permitida de {MaxArgumentedTextLength} caracteres.");

        if (ControlCharacterRegex().IsMatch(input))
            return ValidationResult.Invalid("La entrada del usuario contiene caracteres de control no permitidos.");

        return ValidationResult.Valid();
    }

    public ValidationResult ValidateArguments(
        IReadOnlyDictionary<string, object?>? arguments)
    {
        if (arguments is null)
            return ValidationResult.Valid();

        foreach (var (key, value) in arguments)
        {
            if(string.IsNullOrWhiteSpace(key) || key.Length > 100)
                return ValidationResult.Invalid($"La clave del argumento '{key}' no es válida. Debe ser una cadena no vacía y no exceder los 100 caracteres.");

            if(value is string text && text.Length > MaxArgumentedTextLength)
                return ValidationResult.Invalid($"El valor del argumento '{key}' excede la longitud máxima permitida de {MaxArgumentedTextLength} caracteres.");
        }

        return ValidationResult.Valid();
    }

    [GeneratedRegex("[\\u0000-\\u0008\\u000B\\u000C\\u000E-\\u001F]")]
    private static partial Regex ControlCharacterRegex();
}

public sealed record ValidationResult(bool IsValid, string? Reason)
{
    public static ValidationResult Valid() => new(true, null);
    public static ValidationResult Invalid(string reason) => new(false, reason);
}
