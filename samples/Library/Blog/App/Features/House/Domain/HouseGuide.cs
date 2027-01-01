using Prose.App.Features.Checks.Domain.Shared;

namespace Blog.App.Features.House.Domain;

internal sealed class HouseGuide: StyleGuide
{
    public override IReadOnlyList<LineRule> Rules { get; } =
    [
        Lines.StartsWithCapital().ShorterThan(40),
        Lines.WithoutWord("very").Or(Lines.ShorterThan(20)),
    ];
}
