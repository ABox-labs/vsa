using ABox.Messages.Bus;
using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using ABox.Messages.Messages;
using Game.App.Features.Board.Slices.PassTime;
using Game.App.Features.Monsters.Domain;
using Game.App.Plugins.Entities.Contracts;
using Game.App.Plugins.Entities.Model;

namespace Game.App.Features.Monsters.Slices.RunMonsters;

public sealed class RunMonstersHandler(EntityList entityList, IBus bus): Handler<SecondPassed>
{
    public override async Task<Result> HandleAsync(IEnvelope<SecondPassed> envelope)
    {
        foreach(Monster monster in entityList.All.OfType<Monster>())
        {
            if(entityList.NearestEnemy(monster) is not Entity target)
            {
                return Result.Success;
            }
            if(!monster.CanReach(target))
            {
                monster.Move(target);
                continue;
            }
            Result<Unit> attacked = await bus.Send(new Attack(monster.Id, target.Id), envelope.Cancellation);
            if(attacked.Error is Error error)
            {
                return error;
            }
        }
        return Result.Success;
    }
}
