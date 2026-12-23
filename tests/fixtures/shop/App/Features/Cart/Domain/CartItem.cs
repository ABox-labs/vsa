using Shop.App.Features.Orders.Domain.Shared;

namespace Shop.App.Features.Cart.Domain;

public sealed record CartItem(OrderId Order);
