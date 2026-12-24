using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using ABox.Vsa.Infrastructure;
using Notes.App.Features.Notebook.Domain;

namespace Notes.App.Features.Notebook.Slices.ListNotes;

public sealed class ListNotesHandler(IRepository<Note, Guid> notes): Handler<ListNotesCommand, ListNotesResponse>
{
    public override async Task<Result<ListNotesResponse>> HandleAsync(IEnvelope<ListNotesCommand> envelope)
    {
        IReadOnlyList<Note> all = await notes.ListAsync(_ => true, envelope.Cancellation);
        return new ListNotesResponse([.. all.Select(note => note.Text)]);
    }
}
