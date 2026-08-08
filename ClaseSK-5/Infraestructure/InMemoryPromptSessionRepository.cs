using System.Collections.Concurrent;
using ClaseSK_5.Application;
using ClaseSK_5.Domain;

namespace ClaseSK_5.Infraestructure;

public class InMemoryPromptSessionRepository : IPromptSessionRepository
{
    private readonly ConcurrentDictionary<Guid, PromptSession> _sessions = new();

    public PromptSession Add(PromptSession session)
    {
        if (!_sessions.TryAdd(session.Id, session))
        {
            throw new InvalidOperationException(
                $"La sesión con ID {session.Id} ya existe en el repositorio.");
        }

        return session;
    }

    public PromptSession? Get(Guid id) =>
        _sessions.TryGetValue(id, out var session) ? session : null;
}
