using ABox.Messages.Contracts;

namespace Notes.App.Features.Activity.Slices.ListActivity;

public sealed record ListActivityResponse(IReadOnlyList<string> Lines): IResponse;
