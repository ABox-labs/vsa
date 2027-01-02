using ABox.Messages.Bus;
using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using ABox.Messages.Messages;

namespace Game.App.Features.Board.Slices.PassTime;

public sealed class PassTimeHandler(IBus bus): Handler<PassTimeCommand, Unit>
{
    public override async Task<Result<Unit>> HandleAsync(IEnvelope<PassTimeCommand> envelope)
    {
        for(int second = 0; second < envelope.Message.Seconds; second++)
        {
            Result sent = await bus.Send(new SecondPassed(), envelope.Cancellation);
            if(sent.Error is Error error)
            {
                return error;
            }
        }
        return Unit.Value;
    }
}
