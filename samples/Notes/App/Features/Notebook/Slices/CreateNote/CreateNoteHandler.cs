using ABox.Messages.Contracts;
using ABox.Messages.Handlers;
using ABox.Vsa.Infrastructure;
using Notes.App.Features.Notebook.Contracts;
using Notes.App.Features.Notebook.Domain;

namespace Notes.App.Features.Notebook.Slices.CreateNote;

public sealed class CreateNoteHandler(IRepository<Note, Guid> notes, IBus bus): Handler<CreateNoteCommand, CreateNoteResponse>
{
    public override async Task<Result<CreateNoteResponse>> HandleAsync(IEnvelope<CreateNoteCommand> envelope)
    {
        if(string.IsNullOrWhiteSpace(envelope.Message.Text))
        {
            return new Error("value.not_valid", "A note needs a text.");
        }
        Note note = new Note(Guid.NewGuid(), envelope.Message.Text);
        notes.Add(note);
        await notes.SaveChangesAsync(envelope.Cancellation);
        await bus.Publish(new NoteCreated(note.Id, note.Text), envelope.Cancellation);
        return new CreateNoteResponse(note.Id);
    }
}
