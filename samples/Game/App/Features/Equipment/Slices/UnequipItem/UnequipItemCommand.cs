using ABox.Messages.Messages;
using Game.App.Plugins.Entities.Domain.Shared;

namespace Game.App.Features.Equipment.Slices.UnequipItem;

public sealed record UnequipItemCommand(EntityId EntityId, string Item): Command<Unit>
{
    public override string Key => "equipment/unequip-item";
}
