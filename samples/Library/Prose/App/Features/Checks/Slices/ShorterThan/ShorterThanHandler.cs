using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;

namespace Prose.App.Features.Checks.Slices.ShorterThan;

internal sealed class ShorterThanHandler: Handler<ShorterThan, bool>
{
    public override Task<Result<bool>> HandleAsync(IEnvelope<ShorterThan> envelope)
    {
        return Task.FromResult<Result<bool>>(envelope.Message.Line.Length < envelope.Message.Length);
    }
}
