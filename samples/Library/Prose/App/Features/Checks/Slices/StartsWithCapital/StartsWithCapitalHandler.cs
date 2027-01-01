using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;

namespace Prose.App.Features.Checks.Slices.StartsWithCapital;

internal sealed class StartsWithCapitalHandler: Handler<StartsWithCapital, bool>
{
    public override Task<Result<bool>> HandleAsync(IEnvelope<StartsWithCapital> envelope)
    {
        return Task.FromResult<Result<bool>>(envelope.Message.Line is [char first, ..] && char.IsUpper(first));
    }
}
