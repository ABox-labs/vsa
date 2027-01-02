using Game.App.Plugins.Attributes.Model;
using Game.App.Plugins.Entities.Domain.Shared;

namespace Game.App.Plugins.Entities.Model;

public abstract class Entity
{
    protected Entity(Team team, Position position, int health, int damage)
    {
        Team = team;
        Position = position;
        Attributes[EntityAttributes.Health].Change(health);
        Attributes[EntityAttributes.Damage].Change(damage);
        Attributes[EntityAttributes.Level].Change(1);
    }

    public EntityId Id { get; } = new(Guid.NewGuid());

    public Team Team
    {
        get;
    }

    public Position Position
    {
        get; private set;
    }

    public AttributeSet Attributes { get; } = new();

    public abstract int Range
    {
        get;
    }

    public bool IsAlive => Attributes[EntityAttributes.Health].Value > 0;

    public bool CanReach(Entity target)
    {
        return Position.DistanceTo(target.Position) <= Range;
    }

    public void StepTo(Entity target)
    {
        Position = Position.StepTo(target.Position);
    }

    public void Attack(Entity target)
    {
        target.TakeDamage(Attributes[EntityAttributes.Damage].Value);
    }

    private void TakeDamage(int amount)
    {
        Attributes[EntityAttributes.Health].Change(-amount);
    }
}
