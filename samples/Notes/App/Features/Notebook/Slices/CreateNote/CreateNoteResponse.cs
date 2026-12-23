using ABox.Messages.Contracts;

namespace Notes.App.Features.Notebook.Slices.CreateNote;

public sealed record CreateNoteResponse(Guid Id): IResponse;
