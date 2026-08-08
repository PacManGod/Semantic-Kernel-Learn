using System.ComponentModel;
using ClaseSK_4.Models;
using Microsoft.SemanticKernel;

namespace ClaseSK_4.Plugins;

public sealed class PromptCatalogPlugin
{
    [KernelFunction("Obtiene_Preguntas_Segun_Dominio")]
    [Description("Obtiene un conjunto de preguntas para ayudar a definir un prompt según el dominio solicitado.")]
    public CategorizacionPregunta ObtenerPreguntasDominio(
        [Description("El dominio o área de conocimiento para el cual se requiere ayuda.")]
        string dominio)
    {
        var dominioNormalizado = NormalizarDominio(dominio);

        IReadOnlyList<string> preguntas = dominioNormalizado switch
        {
            "SQLServer" =>
            [
                "¿Qué versión de SQL Server utilizas?",
                "¿Cuál es el código del stored procedure?",
                "¿Qué problema observas: lentitud, bloqueos, CPU u otro?",
                "¿Qué volumen aproximado de datos maneja?",
                "¿Puedes modificar índices?"
            ],
            "DotNet" =>
            [
                "¿Qué versión de .NET utilizas?",
                "¿Es una API, aplicación web, servicio o proceso de consola?",
                "¿Cuál es el comportamiento actual y cuál esperas?",
                "¿Tienes un error, traza o fragmento de código?",
                "¿Qué restricciones técnicas deben respetarse?"
            ],
            "Frontend" =>
            [
                "¿Qué framework y versión utilizas?",
                "¿Qué componente o pantalla deseas mejorar?",
                "¿Cuál es el comportamiento actual y cuál esperas?",
                "¿Debe respetarse algún sistema de diseño?",
                "¿Qué navegadores o dispositivos deben soportarse?"
            ],
            _ =>
            [
                "¿Cuál es el resultado concreto que deseas obtener?",
                "¿Qué información de entrada tienes disponible?",
                "¿Qué restricciones deben respetarse?",
                "¿Cómo debe entregarse la respuesta final?"
            ]
        };

        return new CategorizacionPregunta(dominio, dominioNormalizado, preguntas);
    }


    private static string NormalizarDominio(string dominio)
    {
        var nomalizado = dominio
            .Trim()
            .Replace(" ", string.Empty, StringComparison.Ordinal)
            .Replace(".", string.Empty, StringComparison.Ordinal)
            .ToLowerInvariant();

        return nomalizado switch
        {
            "sql" or "sqlserver" or "storedprocedure" or "database" => "SQLServer",
            "dotnet" or "net" or "c#" or "csharp" or "aspnetcore" => "DotNet",
            "frontend" or "react" or "angular" or "vue" or "javascript" => "Frontend",
            _ => "General"
        };
    }
}
