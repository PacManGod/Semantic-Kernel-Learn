using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;



var configuracion = new ConfigurationManager();
configuracion.AddJsonFile("appsettings.json", optional: true);
configuracion.AddJsonFile("appsettings.Local.json", optional: true);

var provedor = configuracion["AI:Provider"]?.Trim();
var apiKey = Environment.GetEnvironmentVariable("AI__ApiKey")?.Trim()
    ?? configuracion["AI:ApiKey"]?.Trim();
var modelId = configuracion["AI:Modelo"]?.Trim();

ArgumentException.ThrowIfNullOrWhiteSpace(modelId);
ArgumentException.ThrowIfNullOrWhiteSpace(apiKey);

IKernelBuilder constructorKernel = Kernel.CreateBuilder();

constructorKernel.AddOpenAIChatCompletion(
    modelId: modelId,
    apiKey: apiKey
    );


Kernel kernel = constructorKernel.Build();

/*
 * Prompt del sistema
 */

const string promptSistema = """
Eres un analista de requisitos de una aplicación llamada Prompt Coach.

Tu tarea es analizar la solicitud del usuario. No resuelvas todavía el problema
ni inventes datos que el usuario no haya entregado.

Solicitud del usuario:
{{$request}}

Responde en español con exactamente estas secciones:

## Objetivo inferido
Describe en una frase qué desea conseguir el usuario.

## Dominio
Indica el dominio técnico o profesional más probable.

## Información presente
Enumera únicamente la información explícita o razonablemente inferible.

## Información faltante
Enumera los datos necesarios para construir un prompt preciso. Ordena primero
los que bloquean una buena respuesta.

## Preguntas de seguimiento
Formula entre 3 y 6 preguntas concretas, sin repetir información ya presente.

## ¿Puede generarse ya el prompt final?
Responde Sí o No y justifica en una frase.
""";

var configuracionesEjecucion = new OpenAIPromptExecutionSettings
{
    Temperature = 1,
    MaxTokens = 800
};

using var tokenCancelacion = new CancellationTokenSource();

Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    tokenCancelacion.Cancel();
};

Console.WriteLine("Prompt Coach — Analizador inicial");
Console.WriteLine($"Proveedor configurado: {provedor}");
Console.WriteLine("Escribe una solicitud o 'salir' para terminar.");

while (!tokenCancelacion.IsCancellationRequested){
    Console.WriteLine("\nUsuario: ");
    var solicitudUsuario = Console.ReadLine()?.Trim();

    if (string.IsNullOrWhiteSpace(solicitudUsuario))
    {
        Fail("La solicitud no puede estar vacía.");
        continue;
    }

    if (solicitudUsuario.Equals("salir", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    var argumentos = new KernelArguments(configuracionesEjecucion)
    {
        ["request"] = solicitudUsuario
    };

    try
    {
        Console.WriteLine("\nAnalizando...\n");

        FunctionResult resultado = await kernel.InvokePromptAsync(
            promptSistema,
            argumentos,
            cancellationToken: tokenCancelacion.Token
            );

        var respuesta = resultado.GetValue<string>() ?? resultado.ToString();
        Console.WriteLine(respuesta);
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("Operación cancelada por el usuario.");
        break;
    }
    catch (Exception e)
    {
        Fail($"Ocurrió un error durante la ejecución: {e.Message}");
        Console.Error.WriteLine($"Detalles del error: {e}");
        throw;
    }

}

static void Fail(string message)
{
    Console.Error.WriteLine($"Error: {message}");
}