using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using ABox.Messages.Messages;

namespace Custom.App.Features.Cart.Slices.Checkout;

public sealed class CheckoutHandler: Handler<CheckoutCommand, Unit>
{
    public override Task<Result<Unit>> HandleAsync(IEnvelope<CheckoutCommand> envelope)
    {
        return Task.FromResult<Result<Unit>>(Unit.Value);
    }
}
