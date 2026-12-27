using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using Shop.App.Features.Orders.Infrastructure;
using Shop.App.Plugins.Mail.Contracts;
using Shop.App.Plugins.Mail.Handlers;

namespace Shop.App.Features.Orders.Slices.PlaceOrder;

public sealed class PlaceOrderHandler(OrderStore store, SendMail mail): MailedHandler<PlaceOrderRequest, PlaceOrderResponse>
{
    public OrderStore Store => store;

    public SendMail Mail => mail;

    public override Task<Result<PlaceOrderResponse>> HandleAsync(IEnvelope<PlaceOrderRequest> envelope)
    {
        return Task.FromResult<Result<PlaceOrderResponse>>(new PlaceOrderResponse(1));
    }
}
