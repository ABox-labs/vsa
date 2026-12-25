using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;

namespace ABox.Vsa.Tests.Messages;

public sealed class ShipOrder: Handler<OrderPlaced>
{
    public override Task<Result> HandleAsync(IEnvelope<OrderPlaced> envelope)
    {
        envelope.Message.Log.Add(nameof(ShipOrder));
        return Task.FromResult(Result.Success);
    }
}
