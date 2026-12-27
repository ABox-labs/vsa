using ABox.Messages.Messages;
using Shop.App.Features.Orders.Slices.PlaceOrder;

namespace Shop.App.Features.Cart.Slices.OrderCart;

public sealed record OrderCartCommand: Command<PlaceOrderResponse>;
