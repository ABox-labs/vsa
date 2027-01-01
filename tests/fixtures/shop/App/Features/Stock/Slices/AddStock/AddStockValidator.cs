using ABox.Messages.Behaviours.Validators;
using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;

namespace Shop.App.Features.Stock.Slices.AddStock;

public sealed class AddStockValidator: Validator<AddStockCommand>
{
    public override Error? Validate(IEnvelope<AddStockCommand> envelope)
    {
        return null;
    }
}
