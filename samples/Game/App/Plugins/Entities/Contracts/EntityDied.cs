using ABox.Vsa.Messages;
using Game.App.Plugins.Entities.Domain.Shared;

namespace Game.App.Plugins.Entities.Contracts;

public sealed record EntityDied(EntityId Dead, EntityId Killer, int Experience): IntegrationEvent;
