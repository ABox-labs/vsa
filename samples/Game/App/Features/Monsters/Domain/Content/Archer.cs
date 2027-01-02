using Game.App.Plugins.Entities.Domain.Shared;
using Game.App.Plugins.Entities.Model;

namespace Game.App.Features.Monsters.Domain.Content;

public sealed class Archer(): Monster(new Position(0, 5), health: 3, damage: 2, experience: 7)
{
    public override int Range => 4;

    public override void Move(Entity target)
    {
    }
}
