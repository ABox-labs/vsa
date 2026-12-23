namespace Shop.App.Features.Cart.Slices.Checkout;

using Shop.App.Features.Orders.Infrastructure;

// Broken: a feature uses the infrastructure of another feature.
public sealed class CheckoutHandler(OrderStore store) {
    public override string? ToString() => store.ToString();
}
