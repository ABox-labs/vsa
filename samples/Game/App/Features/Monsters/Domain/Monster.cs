using Game.App.Plugins.Entities.Domain.Shared;
using Game.App.Plugins.Entities.Model;

namespace Game.App.Features.Monsters.Domain;

public abstract class Monster: Entity
{
    protected Monster(Position position, int health, int damage, int experience) : base(Team.Monsters, position, health, damage)
    {
        Attributes[EntityAttributes.Experience].Change(experience);
    }

    public abstract void Move(Entity target);
}
