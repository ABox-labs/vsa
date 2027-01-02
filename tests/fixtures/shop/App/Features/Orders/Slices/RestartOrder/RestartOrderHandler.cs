using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using Shop.App.Features.Stock.Slices.AddStock;

namespace Shop.App.Features.Orders.Slices.RestartOrder;

public sealed class RestartOrderHandler: Handler<StockAdded>
{
    public override Task<Result> HandleAsync(IEnvelope<StockAdded> envelope)
    {
        return Task.FromResult(Result.Success);
    }
}
