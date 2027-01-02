using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using Shop.App.Features.Orders.Slices.PlaceOrder;
using Shop.App.Features.Stock.Domain;

namespace Shop.App.Features.Stock.Slices.FindStock;

public sealed class FindStockHandler: Handler<FindStockCommand, FindStockResponse>
{
    public override Task<Result<FindStockResponse>> HandleAsync(IEnvelope<FindStockCommand> envelope)
    {
        return Task.FromResult<Result<FindStockResponse>>(new FindStockResponse(new StockItem(), new PlaceOrderResponse(1)));
    }
}
