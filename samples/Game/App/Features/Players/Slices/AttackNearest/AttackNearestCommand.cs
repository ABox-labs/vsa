using ABox.Messages.Messages;
using Game.App.Plugins.Entities.Domain.Shared;

namespace Game.App.Features.Players.Slices.AttackNearest;

public sealed record AttackNearestCommand(EntityId Player): Command<Unit>
{
    public override string Key => "players/attack-nearest";
}
