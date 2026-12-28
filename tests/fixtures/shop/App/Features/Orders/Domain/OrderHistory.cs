using Shop.App.Features.Orders.Slices.Shared;

namespace Shop.App.Features.Orders.Domain;

public sealed record OrderHistory(OrderReceipt Last);
