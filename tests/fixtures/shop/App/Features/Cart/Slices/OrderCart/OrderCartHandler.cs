using ABox.Messages.Bus;
using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using Shop.App.Features.Orders.Slices.CancelOrder;
using Shop.App.Features.Orders.Slices.PlaceOrder;

namespace Shop.App.Features.Cart.Slices.OrderCart;

public sealed class OrderCartHandler(IBus bus): Handler<OrderCartCommand, PlaceOrderResponse>
{
    public override async Task<Result<PlaceOrderResponse>> HandleAsync(IEnvelope<OrderCartCommand> envelope)
    {
        await bus.Send(new CancelOrderCommand());
        return await bus.Send(new PlaceOrderRequest());
    }
}
