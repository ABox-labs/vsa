using ABox.Messages.Bus;
using ABox.Vsa.Presenters;
using Shop.App.Features.Orders.Domain.Shared;

namespace Shop.App.Features.Orders.Presenters;

public sealed class OrdersPresenter(IBus bus): Presenter(bus)
{
    public OrderId? Last
    {
        get; private set;
    }
}
