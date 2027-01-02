using ABox.Vsa.Messages;
using Shop.App.Features.Orders.Slices.PlaceOrder;
using Shop.App.Features.Stock.Domain;

namespace Shop.App.Features.Stock.Slices.FindStock;

public sealed class FindStockResponse(StockItem item, PlaceOrderResponse order): IResponse
{
    public StockItem Item => item;

    public PlaceOrderResponse Order => order;
}
