using ABox.Messages.Contracts;
using ABox.Messages.Handlers;

namespace ABox.Vsa.Tests.Events;

public sealed class FailingHandler: Handler<OrderPlaced>
{
    public override int Priority => -1;

    public override Task<Result> HandleAsync(IEnvelope<OrderPlaced> envelope)
    {
        throw new InvalidOperationException("The mail server is down.");
    }
}
