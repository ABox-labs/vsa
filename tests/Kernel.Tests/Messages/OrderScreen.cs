using ABox.Messages.Bus;
using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using ABox.Vsa.Presenters;

namespace ABox.Vsa.Tests.Messages;

public sealed class OrderScreen(IBus bus): Presenter(bus), IHandler<OrderPlaced>
{
    public Task<Result> HandleAsync(IEnvelope<OrderPlaced> envelope)
    {
        envelope.Message.Log.Add(nameof(OrderScreen));
        return Show();
    }
}
