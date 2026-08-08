namespace ClaseSK_5.Application;

public sealed class PromptCoachValidarException(string mensaje)
    : Exception(mensaje);

public sealed class SessionNoEncontradaException(Guid sessionId)
    : Exception($"No se encontró la sesión con ID: {sessionId}");

public sealed class EstadoInvalidoDeSesionException(string mensaje)
    : Exception(mensaje);

public sealed class PromptCoachAiException(string mensaje, Exception? exception = null)
    : Exception(mensaje, exception);
