using ABox.Messages.Behaviours.Hooks;
using ABox.Messages.Envelopes;
using Shop.App.Features.Stock.Slices.AddStock;

namespace Shop.App.Features.Stock.Slices.LogStock;

public sealed class LogStock: BeforeHook<AddStockCommand>
{
    public override Task<AddStockCommand> BeforeAsync(IEnvelope<AddStockCommand> envelope)
    {
        return Task.FromResult(envelope.Message);
    }
}
