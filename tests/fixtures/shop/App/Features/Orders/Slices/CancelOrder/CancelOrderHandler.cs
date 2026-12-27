using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using ABox.Messages.Messages;

namespace Shop.App.Features.Orders.Slices.CancelOrder;

public sealed class CancelOrderHandler: Handler<CancelOrderCommand, Unit>
{
    public override Task<Result<Unit>> HandleAsync(IEnvelope<CancelOrderCommand> envelope)
    {
        return Task.FromResult<Result<Unit>>(Unit.Value);
    }
}
