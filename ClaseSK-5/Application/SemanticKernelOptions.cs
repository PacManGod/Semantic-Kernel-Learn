namespace ClaseSK_5.Application;

/// <summary>
/// Opciones de configuración para Semantic Kernel
/// </summary>
public class SemanticKernelOptions
{
    public const string SectionName = "SemanticKernel";

    /// <summary>
    /// Timeout en segundos para el HttpClient que comunica con el servicio de IA
    /// </summary>
    public int HttpClientTimeoutSeconds { get; set; } = 75;

    /// <summary>
    /// Timeout en segundos para la invocación de funciones del Kernel
    /// </summary>
    public int InvocationTimeoutSeconds { get; set; } = 60;

    /// <summary>
    /// Número máximo de reintentos para operaciones transitorias
    /// </summary>
    public int MaxRetryAttempts { get; set; } = 2;

    /// <summary>
    /// Delay inicial en milisegundos para el primer reintento (se incrementa exponencialmente)
    /// </summary>
    public int InitialRetryDelayMs { get; set; } = 1000;
}
