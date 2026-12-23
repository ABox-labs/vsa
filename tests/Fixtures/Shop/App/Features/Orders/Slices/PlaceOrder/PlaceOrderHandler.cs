namespace Shop.App.Features.Orders.Slices.PlaceOrder;

using Shop.App.Features.Orders.Infrastructure;
using Shop.App.Plugins.Mail.Contracts;

// Permitted: the infrastructure of its own feature, and the contracts of a plugin.
public sealed class PlaceOrderHandler(OrderStore store, SendMail mail) {
    public OrderStore Store => store;

    public SendMail Mail => mail;
}
