using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using ABox.Messages.Messages;
using ABox.Vsa.Infrastructure;
using Game.App.Features.Equipment.Domain;
using Game.App.Features.Equipment.Domain.Content;
using Game.App.Plugins.Entities.Domain.Shared;
using Game.App.Plugins.Entities.Model;

namespace Game.App.Features.Equipment.Slices.EquipItem;

public sealed class EquipItemHandler(EntityList entityList, IRepository<Loadout, EntityId> loadouts): Handler<EquipItemCommand, Unit>
{
    public override async Task<Result<Unit>> HandleAsync(IEnvelope<EquipItemCommand> envelope)
    {
        if(entityList.Find(envelope.Message.EntityId) is not Entity entity || Items.All.FirstOrDefault(item => item.Name == envelope.Message.Item) is not Item item)
        {
            return new Error("equipment.not_found", "The entity or the item does not exist.");
        }
        Loadout loadout = await loadouts.GetAsync(entity.Id, envelope.Cancellation) ?? new Loadout(entity.Id);
        if(!loadout.Equip(entity, item))
        {
            return new Error("equipment.slot_in_use", $"The slot {item.Slot} already has an item.");
        }
        loadouts.Add(loadout);
        await loadouts.SaveChangesAsync(envelope.Cancellation);
        return Unit.Value;
    }
}
