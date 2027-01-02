using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using ABox.Messages.Messages;
using Shop.App.Features.Stock.Slices.AddStock;

namespace Shop.App.Features.Stock.Slices.RemoveStock;

public sealed class RemoveStockHandler(AddStockHandler other): Handler<RemoveStockCommand, Unit>
{
    public AddStockHandler Other => other;

    public override Task<Result<Unit>> HandleAsync(IEnvelope<RemoveStockCommand> envelope)
    {
        return Task.FromResult<Result<Unit>>(Unit.Value);
    }
}
