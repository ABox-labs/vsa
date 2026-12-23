namespace Notes.App.Features.Notebook.Slices.ListNotes;

using ABox.Messages.Contracts;

public sealed record ListNotesResponse(IReadOnlyList<string> Texts) : IResponse;
