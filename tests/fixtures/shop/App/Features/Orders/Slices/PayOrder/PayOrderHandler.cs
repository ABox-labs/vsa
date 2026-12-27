using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using ABox.Messages.Messages;

namespace Shop.App.Features.Orders.Slices.PayOrder;

public sealed class PayOrderHandler: Handler<PayOrderCommand, Unit>
{
    public override Task<Result<Unit>> HandleAsync(IEnvelope<PayOrderCommand> envelope)
    {
        return Task.FromResult<Result<Unit>>(Unit.Value);
    }
}
