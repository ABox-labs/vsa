using Shop.App.Features.Cart.Slices.ClearCart;
using Shop.App.Features.Cart.Slices.Shared;

namespace Shop.App.Features.Cart.Slices.RestoreCart;

public sealed record RestoreCartCommand(CartLine Line, ClearCartCommand Undo);
