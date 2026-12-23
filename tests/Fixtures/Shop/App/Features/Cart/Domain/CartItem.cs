namespace Shop.App.Features.Cart.Domain;

using Shop.App.Features.Orders.Domain.Shared;

// Permitted: the shared domain of another feature.
public sealed record CartItem(OrderId Order);
