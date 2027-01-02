using ABox.Vsa.Domain;
using Game.App.Plugins.Entities.Domain.Shared;
using Game.App.Plugins.Entities.Model;

namespace Game.App.Features.Equipment.Domain;

public sealed class Loadout: Entity<EntityId>
{
    private readonly Dictionary<Slot, Item> items = [];

    public Loadout(EntityId id)
    {
        Id = id;
    }

    public bool Equip(Entity entity, Item item)
    {
        if(!items.TryAdd(item.Slot, item))
        {
            return false;
        }
        entity.Attributes[item.AttributeChange.AttributeKind].Modify(item.Name, item.AttributeChange.Amount);
        return true;
    }

    public bool Unequip(Entity entity, string name)
    {
        if(items.Values.FirstOrDefault(item => item.Name == name) is not Item equipped)
        {
            return false;
        }
        items.Remove(equipped.Slot);
        entity.Attributes[equipped.AttributeChange.AttributeKind].RemoveModifier(equipped.Name);
        return true;
    }
}
