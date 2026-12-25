using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;

namespace ABox.Vsa.Tests.Messages;

public sealed class BillOrder: Handler<OrderPlaced>
{
    public override Task<Result> HandleAsync(IEnvelope<OrderPlaced> envelope)
    {
        envelope.Message.Log.Add(nameof(BillOrder));
        return Task.FromResult(Result.Success);
    }
}
