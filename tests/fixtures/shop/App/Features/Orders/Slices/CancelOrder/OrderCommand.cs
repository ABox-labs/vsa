using ABox.Messages.Messages;

namespace Shop.App.Features.Orders.Slices.CancelOrder;

public abstract class OrderCommand: ICommand
{
    public abstract string Key
    {
        get;
    }

    public abstract Effect Effect
    {
        get;
    }
}
