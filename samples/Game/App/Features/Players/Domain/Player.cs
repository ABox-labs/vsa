using Game.App.Plugins.Entities.Domain.Shared;
using Game.App.Plugins.Entities.Model;

namespace Game.App.Features.Players.Domain;

public sealed class Player(): Entity(Team.Players, new Position(0, 0), health: 30, damage: 3)
{
    private const int ExperiencePerLevel = 10;

    public override int Range => 1;

    public IReadOnlyList<int> GainExperience(int amount)
    {
        Attributes[EntityAttributes.Experience].Change(amount);
        int level = Attributes[EntityAttributes.Level].Value;
        int reached = 1 + (Attributes[EntityAttributes.Experience].Value / ExperiencePerLevel);
        Attributes[EntityAttributes.Level].Change(reached - level);
        return [.. Enumerable.Range(level + 1, reached - level)];
    }
}
