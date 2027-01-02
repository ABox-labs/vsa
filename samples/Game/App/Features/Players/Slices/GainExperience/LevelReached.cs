using ABox.Vsa.Messages;
using Game.App.Plugins.Entities.Domain.Shared;

namespace Game.App.Features.Players.Slices.GainExperience;

public sealed record LevelReached(EntityId EntityId, int Level): IntegrationEvent;
