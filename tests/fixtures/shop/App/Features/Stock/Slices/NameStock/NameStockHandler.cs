using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;

namespace Shop.App.Features.Stock.Slices.NameStock;

public sealed class NameStockHandler: Handler<NameStockCommand, NameStockResponse>
{
    public override Task<Result<NameStockResponse>> HandleAsync(IEnvelope<NameStockCommand> envelope)
    {
        return Task.FromResult<Result<NameStockResponse>>(new NameStockResponse(""));
    }
}
