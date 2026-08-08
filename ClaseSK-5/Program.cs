using ClaseSK_5.Api;
using ClaseSK_5.Application;
using ClaseSK_5.Infraestructure;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;

var builder = WebApplication.CreateBuilder(args);

// Configurar Kestrel con timeout más largo para operaciones de IA
builder.WebHost.ConfigureKestrel(options =>
{
    var httpClientTimeoutSeconds = int.TryParse(
        builder.Configuration["SemanticKernel:HttpClientTimeoutSeconds"] ?? "300",
        out var timeout)
        ? timeout
        : 300;

    // Establecer un timeout un poco mayor que el del HttpClient para dar margen
    options.Limits.RequestHeadersTimeout = TimeSpan.FromSeconds(httpClientTimeoutSeconds + 30);
    options.Limits.KeepAliveTimeout = TimeSpan.FromSeconds(httpClientTimeoutSeconds + 60);
});

builder.Services.Configure<PromptCoachOptions>(
    builder.Configuration.GetSection(PromptCoachOptions.SectionName));
builder.Services.Configure<SemanticKernelOptions>(
    builder.Configuration.GetSection(SemanticKernelOptions.SectionName));

builder.Services.AddSingleton(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var semanticKernelOptions = sp
        .GetRequiredService<IOptions<SemanticKernelOptions>>()
        .Value;
    var proveedorActivo = configuration["AI:ProveedorActivo"]?.Trim() ?? "OpenAI";

    var modelId = configuration[$"AI:{proveedorActivo}:Modelo"]?.Trim();
    var apiKey = Environment.GetEnvironmentVariable($"AI__{proveedorActivo}__ApiKey")?.Trim()
        ?? configuration[$"AI:{proveedorActivo}:ApiKey"]?.Trim();
    var endpoint = configuration[$"AI:{proveedorActivo}:Endpoint"]?.Trim();

    if (string.IsNullOrWhiteSpace(modelId))
    {
        throw new InvalidOperationException($"Falta la configuración 'AI:{proveedorActivo}:Modelo'.");
    }

    if (string.IsNullOrWhiteSpace(apiKey))
    {
        throw new InvalidOperationException(
            $"Falta la clave. Define 'AI__{proveedorActivo}__ApiKey' o 'AI:{proveedorActivo}:ApiKey' en configuración.");
    }

    // Configurar HttpClient con timeout adecuado
    var httpClient = new HttpClient();
    var httpClientTimeoutSeconds = Math.Clamp(
        semanticKernelOptions.HttpClientTimeoutSeconds,
        1,
        600);
    httpClient.Timeout = TimeSpan.FromSeconds(httpClientTimeoutSeconds);

    var kernelBuilder = Kernel.CreateBuilder();

    if (proveedorActivo.Equals("OpenAI", StringComparison.OrdinalIgnoreCase))
    {
        kernelBuilder.AddOpenAIChatCompletion(
            modelId,
            apiKey,
            serviceId: proveedorActivo,
            httpClient: httpClient);
    }
    else if (proveedorActivo.Equals("DeepSeek", StringComparison.OrdinalIgnoreCase))
    {
        kernelBuilder.AddOpenAIChatCompletion(
            modelId: modelId,
            apiKey: apiKey,
            endpoint: new Uri(endpoint ?? "https://api.deepseek.com/v1"),
            serviceId: proveedorActivo,
            httpClient: httpClient);
    }
    else
    {
        throw new InvalidOperationException(
            $"Proveedor no soportado: '{proveedorActivo}'. Use 'OpenAI' o 'DeepSeek'.");
    }

    return kernelBuilder.Build();
});

builder.Services.AddSingleton(sp =>
{
    var environment = sp.GetRequiredService<IHostEnvironment>();
    var kernel = sp.GetRequiredService<Kernel>();
    var promptsPath = Path.Combine(
        environment.ContentRootPath,
        "Prompts",
        "PromptCoach");

    return PromptFunctionCatalog.Load(kernel, promptsPath);
});

builder.Services.AddSingleton<IPromptSessionRepository, InMemoryPromptSessionRepository>();
builder.Services.AddSingleton<IPromptCoachAiService, SemanticKernelPromptCoachAiService>();
builder.Services.AddSingleton<QuestionPolicy>();
builder.Services.AddSingleton<PromptSessionService>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();

var app = builder.Build();

app.UseExceptionHandler();

app.MapGet("/", () => Results.Ok(new
{
    aplicacion = "Prompt Coach",
    classNumber = 5,
    feature = "Conversaciones, estado y generación del MVP"
}));

app.MapPromptSessionEndpoints();

app.Run();

public partial class Program;
