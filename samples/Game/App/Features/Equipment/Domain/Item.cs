using Game.App.Plugins.Attributes.Domain.Shared;

namespace Game.App.Features.Equipment.Domain;

public sealed record Item(string Name, Slot Slot, AttributeChange AttributeChange);
