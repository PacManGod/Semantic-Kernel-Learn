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

var directorioPrompts = Path.Combine(AppContext.BaseDirectory, "Prompts", "PromptCoach");
var catalogoFunciones = PromptFunctionCatalog.Cargar(kernel, directorioPrompts);

using var tokenCancelacion = new CancellationTokenSource();

Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    tokenCancelacion.Cancel();
};

Console.WriteLine("Prompt Coach — Analizador inicial");
Console.WriteLine($"Proveedor configurado: {provedor}");
Console.WriteLine("Escribe una solicitud o 'salir' para terminar.");

foreach (var nombreFuncion in catalogoFunciones.Names)
{
    Console.WriteLine($"- {nombreFuncion}");
}


while (!tokenCancelacion.IsCancellationRequested)
{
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

    try
    {
        var configuracionesEjecucion = new OpenAIPromptExecutionSettings
        {
            Temperature = 1,
            MaxTokens = 800
        };


        var argumentos = new KernelArguments(configuracionesEjecucion)
        {
            ["request"] = solicitudUsuario
        };


        Console.WriteLine("\n[1/4] Analizando solicitud...\n");
        var analisis = await InvokeTextAsync(
            kernel,
            catalogoFunciones["AnalyzeRequest"],
            argumentos,
            tokenCancelacion.Token
        );
        Console.WriteLine(analisis);

        Console.WriteLine("\n[2/4] Generando preguntas de seguimiento...\n");
        var argumentosPreguntas = new KernelArguments(configuracionesEjecucion)
        {
            ["request"] = solicitudUsuario,
            ["analysis"] = analisis
        };
        var preguntas = await InvokeTextAsync(
            kernel,
            catalogoFunciones["GenerateQuestions"],
            argumentosPreguntas,
            tokenCancelacion.Token
        );
        Console.WriteLine(preguntas);

        Console.WriteLine("\nResponde con el contexto adicional disponible. Puedes escribir 'sin datos' si no lo tienes.");
        Console.Write("Contexto adicional: ");
        var respuestas = Console.ReadLine()?.Trim() ?? "sin datos";

        Console.WriteLine("\n[3/4] Componiendo prompt final...\n");
        var argumentosComposicion = new KernelArguments(configuracionesEjecucion)
        {
            ["request"] = solicitudUsuario,
            ["analysis"] = analisis,
            ["answers"] = respuestas
        };
        var promptFinal = await InvokeTextAsync(
            kernel,
            catalogoFunciones["ComposeFinalPrompt"],
            argumentosComposicion,
            tokenCancelacion.Token
        );
        Console.WriteLine(promptFinal);

        Console.WriteLine("\n[4/4] Evaluando prompt generado...\n");
        var argumentosEvaluacion = new KernelArguments(configuracionesEjecucion)
        {
            ["prompt"] = promptFinal
        };
        var evaluacion = await InvokeTextAsync(
            kernel,
            catalogoFunciones["EvaluatePrompt"],
            argumentosEvaluacion,
            tokenCancelacion.Token
        );
        Console.WriteLine(evaluacion);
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


static async Task<string> InvokeTextAsync(
    Kernel kernel,
    KernelFunction function,
    KernelArguments arguments,
    CancellationToken cancellationToken)
{
    FunctionResult result = await kernel.InvokeAsync(function, arguments, cancellationToken);
    return result.GetValue<string>() ?? result.ToString();
}

static void Fail(string message)
{
    Console.Error.WriteLine($"Error: {message}");
}