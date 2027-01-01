namespace Prose.App.Features.Checks.Domain.Shared;

public sealed record CheckGroup(IReadOnlyList<Check> AllOf)
{
    public string Text => string.Join(" and ", AllOf.Select(check => check.GetType().Name));
}
