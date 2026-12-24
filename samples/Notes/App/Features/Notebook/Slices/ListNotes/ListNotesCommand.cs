using System.ComponentModel;
using ABox.Messages.Messages;

namespace Notes.App.Features.Notebook.Slices.ListNotes;

[Description("Lists the texts of the notes.")]
public sealed record ListNotesCommand: Command<ListNotesResponse>
{
    public override string Key => "notebook/list-notes";

    public override Effect Effect => Effect.Read;
}
