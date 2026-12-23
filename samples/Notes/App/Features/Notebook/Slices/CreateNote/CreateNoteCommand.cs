namespace Notes.App.Features.Notebook.Slices.CreateNote;

using System.ComponentModel;
using ABox.Messages.Contracts;

[Description("Adds a note.")]
public sealed record CreateNoteCommand(string Text) : ICommand<CreateNoteResponse>;
