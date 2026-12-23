namespace Notes.App.Features.Notebook.Slices.ListNotes;

using ABox.Messages.Contracts;
using ABox.Messages.Handlers;
using ABox.Vsa;
using Notes.App.Features.Notebook.Domain;

public sealed class ListNotesHandler(IRepository<Note, Guid> notes) : Handler<ListNotesCommand, ListNotesResponse> {
    public override async Task<Result<ListNotesResponse>> HandleAsync(IEnvelope<ListNotesCommand> envelope) {
        var all = await notes.ListAsync(_ => true, envelope.Cancellation);
        return new ListNotesResponse([.. all.Select(note => note.Text)]);
    }
}
