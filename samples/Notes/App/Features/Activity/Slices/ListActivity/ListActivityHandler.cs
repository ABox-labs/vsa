using ABox.Messages.Contracts;
using ABox.Messages.Handlers;
using Notes.App.Features.Activity.Infrastructure;

namespace Notes.App.Features.Activity.Slices.ListActivity;

public sealed class ListActivityHandler(ActivityFile activityFile): Handler<ListActivityCommand, ListActivityResponse>
{
    public override async Task<Result<ListActivityResponse>> HandleAsync(IEnvelope<ListActivityCommand> envelope)
    {
        return new ListActivityResponse(await activityFile.ReadAsync(envelope.Cancellation));
    }
}
