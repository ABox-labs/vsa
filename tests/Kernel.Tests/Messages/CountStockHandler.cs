using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;

namespace ABox.Vsa.Tests.Messages;

public sealed class CountStockHandler: Handler<CountStock, int>
{
    public override Task<Result<int>> HandleAsync(IEnvelope<CountStock> envelope)
    {
        return Task.FromResult<Result<int>>(envelope.Message.Product.Length);
    }
}
