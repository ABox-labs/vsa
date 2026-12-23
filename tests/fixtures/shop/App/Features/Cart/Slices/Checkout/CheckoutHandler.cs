using Shop.App.Features.Orders.Infrastructure;

namespace Shop.App.Features.Cart.Slices.Checkout;

public sealed class CheckoutHandler(OrderStore store)
{
    public override string? ToString()
    {
        return store.ToString();
    }
}
