using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;

namespace Blog.App.Features.House.Slices.WithoutWord;

internal sealed class WithoutWordHandler: Handler<WithoutWord, bool>
{
    public override Task<Result<bool>> HandleAsync(IEnvelope<WithoutWord> envelope)
    {
        return Task.FromResult<Result<bool>>(!envelope.Message.Line.Contains(envelope.Message.Word, StringComparison.OrdinalIgnoreCase));
    }
}
