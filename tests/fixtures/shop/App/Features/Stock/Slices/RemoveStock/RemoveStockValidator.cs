using ABox.Messages.Behaviours.Validators;
using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using Shop.App.Features.Stock.Infrastructure;

namespace Shop.App.Features.Stock.Slices.RemoveStock;

public sealed class RemoveStockValidator(StockStore store): Validator<RemoveStockCommand>
{
    public StockStore Store => store;

    public override Error? Validate(IEnvelope<RemoveStockCommand> envelope)
    {
        return null;
    }
}
