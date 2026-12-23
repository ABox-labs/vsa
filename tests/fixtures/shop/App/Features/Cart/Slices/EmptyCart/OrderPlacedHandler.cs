using Shop.App.Features.Orders.Contracts;

namespace Shop.App.Features.Cart.Slices.EmptyCart;

public sealed class OrderPlacedHandler
{
    public OrderPlaced? Last { get; set; }
}
