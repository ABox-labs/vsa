using ABox.Vsa.Messages;

namespace Shop.App.Features.Orders.Slices.ShipOrder;

public sealed record ShipOrderResponse(string? Text): IResponse;
