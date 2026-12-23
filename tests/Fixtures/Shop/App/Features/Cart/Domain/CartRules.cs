namespace Shop.App.Features.Cart.Domain;

using Shop.App.Features.Cart.Infrastructure;

// Broken: the domain uses the infrastructure.
public sealed class CartRules(CartStore store) {
    public override string? ToString() => store.ToString();
}
