using ABox.Vsa.Messages;
using Shop.App.Features.Orders.Slices.PayOrder;

namespace Shop.App.Features.Stock.Slices.AddStock;

public sealed record StockOrdered(OrderPaid Event): IntegrationEvent;
