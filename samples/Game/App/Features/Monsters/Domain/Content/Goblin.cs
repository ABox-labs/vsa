using Game.App.Plugins.Entities.Domain.Shared;
using Game.App.Plugins.Entities.Model;

namespace Game.App.Features.Monsters.Domain.Content;

public sealed class Goblin(): Monster(new Position(4, 0), health: 6, damage: 1, experience: 5)
{
    public override int Range => 1;

    public override void Move(Entity target)
    {
        StepTo(target);
    }
}
