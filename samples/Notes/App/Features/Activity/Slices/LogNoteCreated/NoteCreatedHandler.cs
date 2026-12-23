using ABox.Messages.Contracts;
using ABox.Messages.Handlers;
using Notes.App.Features.Activity.Infrastructure;
using Notes.App.Features.Notebook.Contracts;

namespace Notes.App.Features.Activity.Slices.LogNoteCreated;

public sealed class NoteCreatedHandler(ActivityFile activityFile): Handler<NoteCreated>
{
    public override async Task<Result> HandleAsync(IEnvelope<NoteCreated> envelope)
    {
        await activityFile.AddAsync($"Created: {envelope.Message.Text}", envelope.Cancellation);
        return Result.Success;
    }
}
