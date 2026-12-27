using ABox.Messages.Behaviours;

namespace Shop.App.Features.Orders.Slices.PlaceOrder;

public sealed class OrderBehaviour: IBehaviour
{
    public TriggerScope? Scope => null;

    public int Priority => 0;
}
