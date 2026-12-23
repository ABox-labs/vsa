using ABox.Messages.Contracts;
using ABox.Messages.Handlers;

namespace ABox.Vsa.Tests.Events;

public sealed class InvoiceHandler: Handler<OrderPlaced>
{
    public override Task<Result> HandleAsync(IEnvelope<OrderPlaced> envelope)
    {
        envelope.Message.Log.Add(nameof(InvoiceHandler));
        return Task.FromResult(Result.Success);
    }
}
