namespace Notes.App.Features.Notebook.Slices.CreateNote;

using ABox.Messages.Contracts;

public sealed record CreateNoteResponse(Guid Id) : IResponse;
