using ABox.Messages.Bus;
using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using Prose.App.Features.Checks.Domain.Shared;

namespace Prose.App.Features.Checks.Slices.CheckText;

internal sealed class CheckTextHandler(IBus bus, StyleGuide styleGuide): Handler<CheckTextCommand, CheckTextResponse>
{
    public override async Task<Result<CheckTextResponse>> HandleAsync(IEnvelope<CheckTextCommand> envelope)
    {
        List<string> findings = [];
        foreach(string line in envelope.Message.Text.Split('|'))
        {
            foreach(LineRule lineRule in styleGuide.Rules)
            {
                Result<bool> met = await IsMetAsync(lineRule, line, envelope.Cancellation);
                if(met.Error is Error error)
                {
                    return error;
                }
                if(!met.Value)
                {
                    findings.Add($"{line}: {lineRule.Text}");
                }
            }
        }
        return new CheckTextResponse(findings);
    }

    private async Task<Result<bool>> IsMetAsync(LineRule lineRule, string line, CancellationToken cancellationToken)
    {
        foreach(CheckGroup checkGroup in lineRule.AnyOf)
        {
            Result<bool> met = await IsMetAsync(checkGroup, line, cancellationToken);
            if(met.Error is not null || met.Value)
            {
                return met;
            }
        }
        return false;
    }

    private async Task<Result<bool>> IsMetAsync(CheckGroup checkGroup, string line, CancellationToken cancellationToken)
    {
        foreach(Check check in checkGroup.AllOf)
        {
            Result<bool> met = await bus.Send(check with { Line = line }, cancellationToken);
            if(met.Error is not null || !met.Value)
            {
                return met;
            }
        }
        return true;
    }
}
