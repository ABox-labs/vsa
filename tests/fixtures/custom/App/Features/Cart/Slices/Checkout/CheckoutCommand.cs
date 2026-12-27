using ABox.Messages.Messages;
using Custom.App.Features.Cart.Infrastructure;

namespace Custom.App.Features.Cart.Slices.Checkout;

public sealed record CheckoutCommand(CartStore Store): Command<Unit>;
