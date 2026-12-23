using System.ComponentModel;
using ABox.Messages.Contracts;

namespace Notes.App.Features.Notebook.Slices.ListNotes;

[Description("Lists the texts of the notes.")]
public sealed record ListNotesCommand: ICommand<ListNotesResponse>
{
    public static Effect Effect => Effect.Read;
}
