using ABox.Messages.Contracts;

namespace Notes.App.Features.Notebook.Contracts;

public sealed record NoteCreated(Guid Id, string Text): IEvent;
