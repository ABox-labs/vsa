using Game.App.Plugins.Attributes.Domain.Shared;
using Game.App.Plugins.Entities.Model;

namespace Game.App.Features.Skills.Domain;

public sealed record Skill(string Name, int Level, AttributeChange AttributeChange)
{
    public void ApplyTo(Entity entity)
    {
        entity.Attributes[AttributeChange.AttributeKind].Change(AttributeChange.Amount);
    }
}
