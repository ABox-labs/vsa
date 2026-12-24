using System.ComponentModel;
using ABox.Messages.Messages;

namespace Notes.App.Features.Notebook.Slices.CreateNote;

[Description("Adds a note.")]
public sealed record CreateNoteCommand(string Text): Command<CreateNoteResponse>
{
    public override string Key => "notebook/create-note";
}
