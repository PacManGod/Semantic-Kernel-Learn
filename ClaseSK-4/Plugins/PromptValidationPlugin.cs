using System.ComponentModel;
using ClaseSK_4.Models;
using Microsoft.SemanticKernel;

namespace ClaseSK_4.Plugins;

public sealed class PromptValidationPlugin
{
    private static readonly string[] SeccionesRequeridas =
    [
        "Objetivo",
        "Contexto",
        "Restricciones",
        "Instrucciones",
        "Formato de salida"
    ];

    [KernelFunction("Valida_Estructura_Prompt")]
    [Description("Valida la estructura de un prompt, asegurando que contenga las secciones requeridas.")]
    public ValidarPromptResultado ValidarEstructuraPrompt(
        [Description("El prompt que se desea validar.")]
        string prompt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(prompt);

        var seccionesPresentes = SeccionesRequeridas
            .Where(seccion => ContieneSeccion(prompt, seccion))
            .ToArray();

        var seccionesFaltantes = SeccionesRequeridas
            .Except(seccionesPresentes, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        return new ValidarPromptResultado(
            EsValido: seccionesFaltantes.Length == 0,
            SeccionPresente: seccionesPresentes,
            SeccionFaltante: seccionesFaltantes
            );
    }


    private static bool ContieneSeccion(string prompt, string seccion)
    {
        return prompt.Contains($"## {seccion}", StringComparison.OrdinalIgnoreCase)
            || prompt.Contains($"{seccion}", StringComparison.OrdinalIgnoreCase);
    }
}
