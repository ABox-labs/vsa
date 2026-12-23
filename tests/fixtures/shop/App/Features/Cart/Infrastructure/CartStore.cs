using Shop.App.Features.Cart.Slices.ClearCart;

namespace Shop.App.Features.Cart.Infrastructure;

public sealed class CartStore
{
    public ClearCartCommand? Last
    {
        get; set;
    }
}
