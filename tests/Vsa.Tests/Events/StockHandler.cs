using ABox.Messages.Contracts;
using ABox.Messages.Handlers;

namespace ABox.Vsa.Tests.Events;

public sealed class StockHandler: Handler<OrderPlaced>
{
    public override Task<Result> HandleAsync(IEnvelope<OrderPlaced> envelope)
    {
        envelope.Message.Log.Add(nameof(StockHandler));
        return Task.FromResult(Result.Success);
    }
}
