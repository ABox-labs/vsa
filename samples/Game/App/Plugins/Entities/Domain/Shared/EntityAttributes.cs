using Game.App.Plugins.Attributes.Domain.Shared;

namespace Game.App.Plugins.Entities.Domain.Shared;

public static class EntityAttributes
{
    public static AttributeKind Health { get; } = new("Health");

    public static AttributeKind Damage { get; } = new("Damage");

    public static AttributeKind Experience { get; } = new("Experience");

    public static AttributeKind Level { get; } = new("Level");
}
