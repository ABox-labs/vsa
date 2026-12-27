using ABox.Messages.Bus;
using ABox.Vsa.Presenters;
using Shop.App.Features.Cart.Domain;

namespace Shop.App.Features.Cart.Presenters;

public sealed class CartPresenter(IBus bus): Presenter(bus)
{
    public CartItem? First
    {
        get; private set;
    }
}
