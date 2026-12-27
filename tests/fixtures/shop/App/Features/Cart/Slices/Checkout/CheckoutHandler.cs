using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using Shop.App.Features.Orders.Infrastructure;
namespace Shop.App.Features.Cart.Slices.Checkout;

public sealed class CheckoutHandler(OrderStore store): Handler<CheckoutCommand, CheckoutResponse>
{
    public override Task<Result<CheckoutResponse>> HandleAsync(IEnvelope<CheckoutCommand> envelope)
    {
        return Task.FromResult<Result<CheckoutResponse>>(new CheckoutResponse(store.ToString()));
    }
}
