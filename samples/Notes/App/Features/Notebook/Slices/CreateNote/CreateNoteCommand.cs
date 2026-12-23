using System.ComponentModel;
using ABox.Messages.Contracts;

namespace Notes.App.Features.Notebook.Slices.CreateNote;

[Description("Adds a note.")]
public sealed record CreateNoteCommand(string Text): ICommand<CreateNoteResponse>;
