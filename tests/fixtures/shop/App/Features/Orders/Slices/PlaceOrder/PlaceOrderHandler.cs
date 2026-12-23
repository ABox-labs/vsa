using Shop.App.Features.Orders.Infrastructure;
using Shop.App.Plugins.Mail.Contracts;
using Shop.App.Plugins.Mail.Handlers;

namespace Shop.App.Features.Orders.Slices.PlaceOrder;

public sealed class PlaceOrderHandler(OrderStore store, SendMail mail): MailedHandler
{
    public OrderStore Store => store;

    public SendMail Mail => mail;
}
