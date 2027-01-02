using Game.App.Plugins.Attributes.Domain.Shared;
using Game.App.Plugins.Entities.Domain.Shared;

namespace Game.App.Features.Equipment.Domain.Content;

public static class Items
{
    public static IReadOnlyList<Item> All { get; } =
    [
        new("Sword", Slot.Hand, new AttributeChange(EntityAttributes.Damage, 2)),
        new("Shield", Slot.Arm, new AttributeChange(EntityAttributes.Health, 10)),
    ];
}
