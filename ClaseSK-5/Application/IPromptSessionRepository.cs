using ClaseSK_5.Domain;

namespace ClaseSK_5.Application;

public interface IPromptSessionRepository
{
    PromptSession Add(PromptSession promptSession);
    PromptSession? Get(Guid id);
}
