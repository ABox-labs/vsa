using ABox.Vsa.Messages;

namespace Shop.App.Features.Cart.Slices.MailCart;

public sealed record MailCartResponse(string? Text): IResponse;
