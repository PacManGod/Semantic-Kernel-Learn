using ClaseSK_4.Models;
using ClaseSK_4.Plugins;
using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using System.ComponentModel.DataAnnotations;

var configuracion = new ConfigurationManager();
configuracion.AddJsonFile("appsettings.json", optional: true);
configuracion.AddJsonFile("appsettings.Local.json", optional: true);

var provedor = configuracion["AI:Provider"]?.Trim();
var apiKey = Environment.GetEnvironmentVariable("AI__ApiKey")?.Trim()
    ?? configuracion["AI:ApiKey"]?.Trim();
var modelId = configuracion["AI:Modelo"]?.Trim();

if (string.IsNullOrWhiteSpace(modelId))
{
    throw new InvalidOperationException(
        "Falta la configuración 'AI:Modelo'. Defínela en appsettings.json o appsettings.Local.json.");
}

if (string.IsNullOrWhiteSpace(apiKey))
{
    throw new InvalidOperationException(
        "Falta la clave de API. Define la variable de entorno 'AI__ApiKey' o la clave 'AI:ApiKey' en appsettings.Local.json.");
}

IKernelBuilder constructorKernel = Kernel.CreateBuilder();

constructorKernel.AddOpenAIChatCompletion(
    modelId: modelId,
    apiKey: apiKey
    );


Kernel kernel = constructorKernel.Build();

kernel.Plugins.AddFromObject(new CafeteriaPlugin(), "cafeteria");
kernel.Plugins.AddFromObject(new PromptCatalogPlugin(), "promptCatalog");
kernel.Plugins.AddFromObject(new PromptValidationPlugin(), "promptValidation");

using var tokenCancelacion = new CancellationTokenSource();

Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    tokenCancelacion.Cancel();
};

Console.WriteLine("Prompt Coach — Analizador inicial");
Console.WriteLine($"Proveedor configurado: {provedor}");
Console.WriteLine("Escribe una solicitud o 'salir' para terminar.");

await CafeteriaDemoManualAsync(kernel, tokenCancelacion.Token);
await CafeteriaDemoAutoAsync(kernel, tokenCancelacion.Token);

await ValidacionManualAsync(kernel, tokenCancelacion.Token);
await ValidacionAutoAsync(kernel, tokenCancelacion.Token);

static async Task CafeteriaDemoManualAsync(
    Kernel kernel,
    CancellationToken cancellationToken
    )
{
    Console.WriteLine("==================================================");
    Console.WriteLine("1. Demo de la cafetería - Invocacion manual");
    Console.WriteLine();

    KernelFunction funcion = kernel.Plugins["cafeteria"]["obtenerPosiblesProductos"];

    var argumentos = new KernelArguments
    {
        ["presupuesto"] = 12_000m
    };

    var result = await kernel.InvokeAsync(
            funcion,
            argumentos,
            cancellationToken
        );

    MenuBuscarResultado? menu = result.GetValue<MenuBuscarResultado>();

    Console.WriteLine("Solicitud: 12,000");
    Console.WriteLine($"Funcion elegida: {funcion.Name}, del plugin: {funcion.PluginName}");

    if (menu is null || menu.Opciones.Count == 0)
    {
        Console.WriteLine("No hay opciones disponibles para el presupuesto dado.");
        return;
    }

    foreach (var item in menu.Opciones)
    {
        Console.WriteLine($"- {item.Nombre} - Precio: {item.Precio:C}");
    }

    Console.WriteLine();
}

static async Task CafeteriaDemoAutoAsync(
    Kernel kernel,
    CancellationToken cancellationToken)
{
    Console.WriteLine("======================//////============================");
    Console.WriteLine("2. Demo de la cafetería - Invocacion automatica");
    Console.WriteLine();

    IChatCompletionService servicioChat =
        kernel.GetRequiredService<IChatCompletionService>();

    var historial = new ChatHistory();

    historial.AddSystemMessage("""
        Eres un asistente de una cafetería.
        No inventes precios ni disponibilidad.
        Consulta la herramienta disponible antes de recomendar productos.
        Responde de forma breve en español.
        """);

    historial.AddUserMessage("Tengo 12.000 pesos, Que puedo comprar?");

    static OpenAIPromptExecutionSettings CrearConfiguracionDeHerramientas(
    IReadOnlyList<KernelFunction> funcionesPermitidas)
    {
#pragma warning disable SKEXP0010
        return new OpenAIPromptExecutionSettings
        {
            FunctionChoiceBehavior = FunctionChoiceBehavior.Auto(
                functions: funcionesPermitidas),

            ExtraBody = new Dictionary<string, object?>
            {
                ["reasoning_effort"] = "none"
            }
        };
#pragma warning restore SKEXP0010
    }

    KernelFunction[] funcionesPermitidas =
        [
            kernel.Plugins["cafeteria"]["obtenerPosiblesProductos"]
        ];

    var configuracion =
        CrearConfiguracionDeHerramientas(funcionesPermitidas);

    ChatMessageContent respuesta =
        await servicioChat.GetChatMessageContentAsync(
            historial,
            configuracion,
            kernel,
            cancellationToken);

    Console.WriteLine($"Usuario: {historial[^1].Content}");
    Console.WriteLine($"Asistente: {respuesta}");

    Console.WriteLine();
}

static async Task ValidacionManualAsync(
    Kernel kernel,
    CancellationToken cancellationToken)
{
    Console.WriteLine("======================//////============================");
    Console.WriteLine("3. Demo de Prompt Coach - Invocacion manual");
    Console.WriteLine();

    const string promptIncompleto = """
        ## Objetivo
        Mejorar el rendimiento de una API.

        ## Contexto
        La API está construida con .NET.

        ## Tareas
        Identificar posibles cuellos de botella.
        """;


    KernelFunction funcion = kernel.Plugins["promptValidation"]["Valida_Estructura_Prompt"];

    var result = await kernel.InvokeAsync(
            funcion,
             new KernelArguments
             {
                 ["prompt"] = promptIncompleto
             },
            cancellationToken
        );

    ValidarPromptResultado? validacion = result.GetValue<ValidarPromptResultado>();

    Console.WriteLine($"¿La estructura es válida?: {validacion?.EsValido}");

    if (validacion is not null)
    {
        Console.WriteLine(
            $"Secciones faltantes: {string.Join(", ", validacion.SeccionFaltante)}");
    }

    Console.WriteLine();
}

static async Task ValidacionAutoAsync(
    Kernel kernel,
    CancellationToken cancellationToken)
{
    Console.WriteLine("======================//////============================");
    Console.WriteLine("4. Demo de Prompt Coach - Invocacion automatica");
    Console.WriteLine();

    IChatCompletionService servicioChat =
        kernel.GetRequiredService<IChatCompletionService>();


    Console.WriteLine("Ingrese un prompt para validar su estructura");

    var userPrompt = Console.ReadLine()?.Trim();

    if (string.IsNullOrWhiteSpace(userPrompt))
    {
        userPrompt =
            "Ayudame a mejorar un stored procedure que tarda mucho en ejecutarse.";
    }

    var historial = new ChatHistory();

    historial.AddSystemMessage("""
        Trabajas para Prompt Coach.

        Tu tarea es identificar el dominio técnico de la solicitud y proponer
        preguntas de seguimiento. Debes consultar el catálogo mediante la
        herramienta disponible; no inventes el catálogo.

        Presenta:
        1. Dominio inferido.
        2. Preguntas recomendadas.
        """);

    historial.AddUserMessage(userPrompt);

    static OpenAIPromptExecutionSettings CrearConfiguracionDeHerramientas(
    IReadOnlyList<KernelFunction> funcionesPermitidas)
    {
#pragma warning disable SKEXP0010
        return new OpenAIPromptExecutionSettings
        {
            FunctionChoiceBehavior = FunctionChoiceBehavior.Auto(
                functions: funcionesPermitidas),

            ExtraBody = new Dictionary<string, object?>
            {
                ["reasoning_effort"] = "none"
            }
        };
#pragma warning restore SKEXP0010
    }

    KernelFunction[] funcionesPermitidas =
        [
            kernel.Plugins["promptCatalog"]["Obtiene_Preguntas_Segun_Dominio"]
        ];

    var configuracion =
        CrearConfiguracionDeHerramientas(funcionesPermitidas);

    ChatMessageContent respuesta =
        await servicioChat.GetChatMessageContentAsync(
            historial,
            configuracion,
            kernel,
            cancellationToken);

    Console.WriteLine($"Usuario: {userPrompt}");
    Console.WriteLine($"Asistente - Prompt Coach: {respuesta.Content}");

    Console.WriteLine();
}




/*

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
        var argumentos = new KernelArguments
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
        var argumentosPreguntas = new KernelArguments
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
        var argumentosComposicion = new KernelArguments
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
        var argumentosEvaluacion = new KernelArguments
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
}*/
