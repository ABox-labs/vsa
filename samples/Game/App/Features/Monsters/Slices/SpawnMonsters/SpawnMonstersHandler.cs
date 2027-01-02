using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using Game.App.Features.Board.Slices.PassTime;
using Game.App.Features.Monsters.Domain;

namespace Game.App.Features.Monsters.Slices.SpawnMonsters;

public sealed class SpawnMonstersHandler(MonsterSpawner monsterSpawner): Handler<SecondPassed>
{
    public override Task<Result> HandleAsync(IEnvelope<SecondPassed> envelope)
    {
        monsterSpawner.PassSecond();
        return Task.FromResult(Result.Success);
    }
}
