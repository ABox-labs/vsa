using Prose.App.Features.Checks.Domain.Shared;

namespace Prose.App.Features.Checks.Slices.ShorterThan;

public sealed record ShorterThan(int Length): Check;
