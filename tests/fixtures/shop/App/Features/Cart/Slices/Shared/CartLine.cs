using Shop.App.Features.Cart.Slices.ClearCart;

namespace Shop.App.Features.Cart.Slices.Shared;

public sealed record CartLine(ClearCartCommand Source);
