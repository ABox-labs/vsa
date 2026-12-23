using Shop.App.Features.Orders.Domain;

namespace Shop.App.Features.Orders.Infrastructure;

public sealed class OrderStore
{
    public Order? Last
    {
        get; set;
    }
}
