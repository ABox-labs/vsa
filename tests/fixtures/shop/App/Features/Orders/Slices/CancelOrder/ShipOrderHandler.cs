using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using Shop.App.Features.Orders.Slices.ShipOrder;

namespace Shop.App.Features.Orders.Slices.CancelOrder;

public sealed class ShipOrderHandler: Handler<ShipOrderCommand, ShipOrderResponse>
{
    public override Task<Result<ShipOrderResponse>> HandleAsync(IEnvelope<ShipOrderCommand> envelope)
    {
        return Task.FromResult<Result<ShipOrderResponse>>(new ShipOrderResponse(null));
    }
}
