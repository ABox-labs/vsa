using ABox.Messages.Messages;
using Game.App.Plugins.Entities.Domain.Shared;

namespace Game.App.Features.Equipment.Slices.EquipItem;

public sealed record EquipItemCommand(EntityId EntityId, string Item): Command<Unit>
{
    public override string Key => "equipment/equip-item";
}
