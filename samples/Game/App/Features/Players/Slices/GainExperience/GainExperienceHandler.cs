using ABox.Messages.Bus;
using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using Game.App.Features.Players.Domain;
using Game.App.Plugins.Entities.Contracts;
using Game.App.Plugins.Entities.Model;

namespace Game.App.Features.Players.Slices.GainExperience;

public sealed class GainExperienceHandler(EntityList entityList, IBus bus): Handler<EntityDied>
{
    public override async Task<Result> HandleAsync(IEnvelope<EntityDied> envelope)
    {
        if(entityList.Find(envelope.Message.Killer) is not Player player)
        {
            return Result.Success;
        }
        foreach(int level in player.GainExperience(envelope.Message.Experience))
        {
            Result sent = await bus.Send(new LevelReached(player.Id, level), envelope.Cancellation);
            if(!sent.IsSuccess)
            {
                return sent;
            }
        }
        return Result.Success;
    }
}
