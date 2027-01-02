using Game.App.Plugins.Entities.Domain.Shared;

namespace Game.App.Features.Board.Slices.ShowBoard;

public sealed record BoardEntry(EntityId EntityId, string Kind, Position Position, int Health, int Damage, int Experience, int Level);
