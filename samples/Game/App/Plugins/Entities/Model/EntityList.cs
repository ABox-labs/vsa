using Game.App.Plugins.Entities.Domain.Shared;

namespace Game.App.Plugins.Entities.Model;

public sealed class EntityList
{
    private readonly List<Entity> entities = [];

    public IReadOnlyList<Entity> All => [.. entities];

    public void Add(Entity entity)
    {
        entities.Add(entity);
    }

    public void Remove(Entity entity)
    {
        entities.Remove(entity);
    }

    public Entity? Find(EntityId entityId)
    {
        return entities.Find(entity => entity.Id == entityId);
    }

    public Entity? NearestEnemy(Entity entity)
    {
        return entities.Where(other => other.Team != entity.Team).MinBy(other => entity.Position.DistanceTo(other.Position));
    }
}
