namespace Prose.App.Features.Checks.Domain.Shared;

public abstract class StyleGuide
{
    public abstract IReadOnlyList<LineRule> Rules
    {
        get;
    }

    protected static LineRule Lines => LineRule.Empty;
}
