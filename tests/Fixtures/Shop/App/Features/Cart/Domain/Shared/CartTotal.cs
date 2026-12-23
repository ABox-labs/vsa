namespace Shop.App.Features.Cart.Domain.Shared;

using Shop.App.Features.Cart.Domain;

// Broken: the shared domain uses the private domain.
public sealed record CartTotal(CartItem First);
