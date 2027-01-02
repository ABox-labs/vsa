using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using ABox.Messages.Messages;

namespace Shop.App.Features.Stock.Slices.AddStock;

public sealed class AddStockHandler: Handler<AddStockCommand, Unit>
{
    public override Task<Result<Unit>> HandleAsync(IEnvelope<AddStockCommand> envelope)
    {
        return Task.FromResult<Result<Unit>>(Unit.Value);
    }
}
