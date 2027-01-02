using Game.App.Plugins.Attributes.Domain.Shared;
using Game.App.Plugins.Entities.Domain.Shared;

namespace Game.App.Features.Skills.Domain.Content;

public static class AllSkills
{
    public static IReadOnlyList<Skill> Skills { get; } =
    [
        new("Thick skin", 2, new AttributeChange(EntityAttributes.Health, 10)),
        new("Fury", 3, new AttributeChange(EntityAttributes.Damage, 2)),
    ];
}
