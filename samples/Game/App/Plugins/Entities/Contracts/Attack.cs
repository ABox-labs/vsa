using ABox.Messages.Messages;
using ABox.Vsa.Messages;
using Game.App.Plugins.Entities.Domain.Shared;

namespace Game.App.Plugins.Entities.Contracts;

public sealed record Attack(EntityId Attacker, EntityId Target): Request<Unit>;
