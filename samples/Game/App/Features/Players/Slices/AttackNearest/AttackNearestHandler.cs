using ABox.Messages.Bus;
using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using ABox.Messages.Messages;
using Game.App.Plugins.Entities.Contracts;
using Game.App.Plugins.Entities.Model;

namespace Game.App.Features.Players.Slices.AttackNearest;

public sealed class AttackNearestHandler(EntityList entityList, IBus bus): Handler<AttackNearestCommand, Unit>
{
    public override async Task<Result<Unit>> HandleAsync(IEnvelope<AttackNearestCommand> envelope)
    {
        if(entityList.Find(envelope.Message.Player) is not Entity player)
        {
            return new Error("player.not_found", "The player is not on the board.");
        }
        if(entityList.NearestEnemy(player) is not Entity target)
        {
            return Unit.Value;
        }
        if(player.CanReach(target))
        {
            return await bus.Send(new Attack(player.Id, target.Id), envelope.Cancellation);
        }
        player.StepTo(target);
        return Unit.Value;
    }
}
