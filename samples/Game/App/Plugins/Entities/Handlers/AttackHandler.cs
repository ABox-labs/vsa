using ABox.Messages.Bus;
using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using ABox.Messages.Messages;
using Game.App.Plugins.Entities.Contracts;
using Game.App.Plugins.Entities.Domain.Shared;
using Game.App.Plugins.Entities.Model;

namespace Game.App.Plugins.Entities.Handlers;

public sealed class AttackHandler(EntityList entityList, IBus bus): Handler<Attack, Unit>
{
    public override async Task<Result<Unit>> HandleAsync(IEnvelope<Attack> envelope)
    {
        if(entityList.Find(envelope.Message.Attacker) is not Entity attacker || entityList.Find(envelope.Message.Target) is not Entity target)
        {
            return new Error("attack.no_entity", "The attacker and the target must be on the board.");
        }
        attacker.Attack(target);
        if(target.IsAlive)
        {
            return Unit.Value;
        }
        entityList.Remove(target);
        Result sent = await bus.Send(new EntityDied(target.Id, attacker.Id, target.Attributes[EntityAttributes.Experience].Value), envelope.Cancellation);
        return sent.Error is Error error ? error : Unit.Value;
    }
}
