using ABox.Messages.Contracts;

namespace Notes.App.Features.Notebook.Slices.ListNotes;

public sealed record ListNotesResponse(IReadOnlyList<string> Texts): IResponse;
