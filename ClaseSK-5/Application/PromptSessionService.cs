using ClaseSK_5.Domain;
using Microsoft.Extensions.Options;

namespace ClaseSK_5.Application;

public class PromptSessionService(
    IPromptSessionRepository repository,
    IPromptCoachAiService aiService,
    QuestionPolicy questionPolicy,
    IOptions<PromptCoachOptions> options
    )
{
    private readonly int _maximoSolicitudLongitud = Math.Clamp(
        options.Value.LongitudSolicitudMaxima,
        100,
        20000
        );


    public async Task<PromptSession> CrearAsync(
        string peticionOriginal,
        CancellationToken cancellationToken)
    {
        var peticionNormalizada = peticionOriginal?.Trim() ?? string.Empty;

        if (peticionNormalizada.Length < 3)
        {
            throw new PromptCoachValidarException(
                "La solicitud debe tener al menos 3 caracteres.");
        }

        if (peticionNormalizada.Length > _maximoSolicitudLongitud)
        {
            throw new PromptCoachValidarException(
                $"La solicitud no puede exceder {_maximoSolicitudLongitud} caracteres.");
        }

        var propuesta = await aiService.AnalizaryPromponerPreguntasAsync(
            peticionNormalizada,
            cancellationToken);

        var preguntas = questionPolicy.Normalizar(propuesta.Domain, propuesta.Questions);

        var session = new PromptSession
        {
            OriginalRequest = peticionNormalizada,
            Intent = VacioAPredeterminado(propuesta.Intent, "GeneralRequest"),
            Domain = VacioAPredeterminado(propuesta.Domain, "General"),
            Objective = VacioAPredeterminado(propuesta.Objective, peticionNormalizada),
            Questions = preguntas.ToList(),
            KnownInformation = new Dictionary<string, string>(
                propuesta.KnownInformation,
                StringComparer.OrdinalIgnoreCase
                )
        };

        session.Status = session.TienePreguntasObligatoriasPendientes()
            ? PromptSessionEstado.ObteniendoInformacion
            : PromptSessionEstado.ListoParaResponder;

        return repository.Add(session);

    }

    public PromptSession Get(Guid id) =>
        repository.Get(id) ?? throw new SessionNoEncontradaException(id);

    public Task<PromptSession> RespuestasAsync(
        Guid id,
        string preguntaId,
        string respuesta,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var session = Get(id);
        var preguntaIdNormalizada = preguntaId?.Trim() ?? string.Empty;
        var respuestaNormalizada = respuesta?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(respuestaNormalizada))
        {
            throw new PromptCoachValidarException(
                "La respuesta no puede estar vacia.");
        }

        lock (session.SyncRoot)
        {
            if (session.Status is PromptSessionEstado.Respondiendo or PromptSessionEstado.Completado)
            {
                throw new PromptCoachValidarException(
                    "La sesión ya ha sido respondida o completada.");
            }

            var pregunta = session.Questions.FirstOrDefault(p =>
                p.Id.Equals(preguntaIdNormalizada, StringComparison.OrdinalIgnoreCase));

            if (pregunta is null)
            {
                throw new PromptCoachValidarException(
                    $"La pregunta con id '{preguntaIdNormalizada}' no existe en la sesión.");
            }

            session.Answers[pregunta.Id] = respuestaNormalizada;
            session.Status = session.TienePreguntasObligatoriasPendientes()
                ? PromptSessionEstado.ObteniendoInformacion
                : PromptSessionEstado.ListoParaResponder;

            session.UpdatedAt = DateTime.Now;
        }

        return Task.FromResult(session);
    }

    public async Task<PromptSession> GenerarAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var session = Get(id);

        lock (session.SyncRoot)
        {
            if (session.Status != PromptSessionEstado.ListoParaResponder)
            {
                throw new EstadoInvalidoDeSesionException(
                    BuildGenerationConnflictMessage(session));
            }

            session.Status = PromptSessionEstado.Respondiendo;
            session.UpdatedAt = DateTime.Now;
        }

        try
        {
            var prompt = await aiService.ArmarPromptFinalAsync(
                session, cancellationToken);

            if (string.IsNullOrWhiteSpace(prompt))
            {
                throw new PromptCoachAiException(
                    "El prompt generado está vacío.");
            }

            lock (session.SyncRoot)
            {
                session.GeneratedPrompt = prompt.Trim();
                session.Status = PromptSessionEstado.Completado;
                session.UpdatedAt = DateTime.Now;
            }

            return session;
        }
        catch
        {
            lock (session.SyncRoot)
            {
                session.Status = PromptSessionEstado.ListoParaResponder;
                session.UpdatedAt = DateTime.Now;
            }

            throw;
        }
    }


    private static string BuildGenerationConnflictMessage(PromptSession session)
    {
        if (session.Status == PromptSessionEstado.ObteniendoInformacion)
        {
            var pendiente = session.Questions
                .Where(pregunta => pregunta.Requerido)
                .Where(pregunta => !session.Answers.ContainsKey(pregunta.Id))
                .Select(pregunta => pregunta.Id);

            return $"La sesión de prompt aún está obteniendo información. Preguntas pendientes: {string.Join(", ", pendiente)}";
        }

        return $"La sesión de prompt ya ha generado un prompt. Estado actual: {session.Status}.";
    }

    private static string VacioAPredeterminado(string? value, string fallback) =>
        string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
}
