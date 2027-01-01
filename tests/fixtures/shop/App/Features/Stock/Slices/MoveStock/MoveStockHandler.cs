using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using ABox.Messages.Messages;
using Shop.App.Features.Stock.Domain;

namespace Shop.App.Features.Stock.Slices.MoveStock;

public sealed class MoveStockHandler: Handler<MoveStockCommand, Unit>
{
    public override Task<Result<Unit>> HandleAsync(IEnvelope<MoveStockCommand> envelope)
    {
        return Task.FromResult<Result<Unit>>(Unit.Value);
    }
}
