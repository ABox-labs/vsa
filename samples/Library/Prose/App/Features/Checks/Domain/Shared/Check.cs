using ABox.Vsa.Messages;

namespace Prose.App.Features.Checks.Domain.Shared;

public abstract record Check: Request<bool>
{
    public string Line { get; init; } = string.Empty;
}
