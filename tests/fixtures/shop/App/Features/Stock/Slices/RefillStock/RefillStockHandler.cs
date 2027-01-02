using ABox.Messages.Bus;
using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using Shop.App.Features.Stock.Slices.AddStock;

namespace Shop.App.Features.Stock.Slices.RefillStock;

public sealed class RefillStockHandler(IBus bus): Handler<StockAdded>
{
    public override async Task<Result> HandleAsync(IEnvelope<StockAdded> envelope)
    {
        await bus.Send(new AddStockCommand(), envelope.Cancellation);
        return Result.Success;
    }
}
