using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using ABox.Messages.Messages;
using ABox.Vsa.Infrastructure;
using Game.App.Features.Equipment.Domain;
using Game.App.Plugins.Entities.Domain.Shared;
using Game.App.Plugins.Entities.Model;

namespace Game.App.Features.Equipment.Slices.UnequipItem;

public sealed class UnequipItemHandler(EntityList entityList, IRepository<Loadout, EntityId> loadouts): Handler<UnequipItemCommand, Unit>
{
    public override async Task<Result<Unit>> HandleAsync(IEnvelope<UnequipItemCommand> envelope)
    {
        if(entityList.Find(envelope.Message.EntityId) is not Entity entity || await loadouts.GetAsync(entity.Id, envelope.Cancellation) is not Loadout loadout || !loadout.Unequip(entity, envelope.Message.Item))
        {
            return new Error("equipment.not_found", "The entity does not have the item.");
        }
        loadouts.Add(loadout);
        await loadouts.SaveChangesAsync(envelope.Cancellation);
        return Unit.Value;
    }
}
