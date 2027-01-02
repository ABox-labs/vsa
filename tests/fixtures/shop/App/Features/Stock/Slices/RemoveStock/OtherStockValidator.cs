using ABox.Messages.Behaviours.Validators;
using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using Shop.App.Features.Stock.Slices.AddStock;

namespace Shop.App.Features.Stock.Slices.RemoveStock;

public sealed class OtherStockValidator: Validator<AddStockCommand>
{
    public override Error? Validate(IEnvelope<AddStockCommand> envelope)
    {
        return null;
    }
}
