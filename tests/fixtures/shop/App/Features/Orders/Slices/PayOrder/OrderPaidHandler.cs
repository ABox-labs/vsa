using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;

namespace Shop.App.Features.Orders.Slices.PayOrder;

public sealed class OrderPaidHandler: Handler<OrderPaid>
{
    public override Task<Result> HandleAsync(IEnvelope<OrderPaid> envelope)
    {
        return Task.FromResult(Result.Success);
    }
}
