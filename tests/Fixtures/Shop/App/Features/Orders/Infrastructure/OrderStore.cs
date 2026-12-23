namespace Shop.App.Features.Orders.Infrastructure;

using Shop.App.Features.Orders.Domain;

public sealed class OrderStore {
    public Order? Last { get; set; }
}
