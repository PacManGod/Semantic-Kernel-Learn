using Microsoft.Extensions.Options;
namespace ClaseSk_7.Security;

public sealed class ToolPolicy(IOptions<ToolPolicyOptions> opciones)
{
    private readonly HashSet<string> _allowed = opciones.Value.AllowedFunctions;

    public bool IsAllowed(string FunctionName) => _allowed.Contains(FunctionName);
}
