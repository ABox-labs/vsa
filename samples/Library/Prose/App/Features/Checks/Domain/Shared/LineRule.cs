namespace Prose.App.Features.Checks.Domain.Shared;

public sealed record LineRule(IReadOnlyList<CheckGroup> AnyOf)
{
    public static LineRule Empty { get; } = new([new CheckGroup([])]);

    public string Text => string.Join(" or ", AnyOf.Select(checkGroup => checkGroup.Text));

    public LineRule And(Check check)
    {
        return new LineRule([.. AnyOf.SkipLast(1), new CheckGroup([.. AnyOf[^1].AllOf, check])]);
    }

    public LineRule Or(LineRule lineRule)
    {
        return new LineRule([.. AnyOf, .. lineRule.AnyOf]);
    }
}
