using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using ABox.Messages.Messages;
using Custom.App.Features.Cart.Infrastructure;

namespace Custom.App.Features.Cart.Slices.Checkout;

public sealed class CheckoutHandler: Handler<CheckoutCommand, Unit>
{
    public CartStore? Store { get; init; }

    public override Task<Result<Unit>> HandleAsync(IEnvelope<CheckoutCommand> envelope)
    {
        return Task.FromResult<Result<Unit>>(Unit.Value);
    }
}
