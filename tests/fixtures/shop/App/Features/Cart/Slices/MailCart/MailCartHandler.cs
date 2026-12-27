using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using Shop.App.Plugins.Mail.Infrastructure;
namespace Shop.App.Features.Cart.Slices.MailCart;

public sealed class MailCartHandler(MailClient client): Handler<MailCartCommand, MailCartResponse>
{
    public override Task<Result<MailCartResponse>> HandleAsync(IEnvelope<MailCartCommand> envelope)
    {
        return Task.FromResult<Result<MailCartResponse>>(new MailCartResponse(client.ToString()));
    }
}
