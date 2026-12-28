using ABox.Messages.Messages;
using Shop.App.Features.Orders.Slices.Shared;

namespace Shop.App.Features.Orders.Slices.PayOrder;

public sealed record PayOrderCommand(OrderReceipt Receipt): Command<Unit>;
