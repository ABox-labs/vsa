using ABox.Vsa.Messages;

namespace Shop.App.Features.Cart.Slices.Checkout;

public sealed record CheckoutResponse(string? Text): IResponse;
