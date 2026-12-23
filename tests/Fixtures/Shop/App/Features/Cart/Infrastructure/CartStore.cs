namespace Shop.App.Features.Cart.Infrastructure;

using Shop.App.Features.Cart.Slices.ClearCart;

// Broken: the infrastructure uses a slice.
public sealed class CartStore {
    public ClearCartCommand? Last { get; set; }
}
