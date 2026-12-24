using ABox.Composition;
using ABox.Composition.Microsoft;
using ABox.Composition.Scopes;
using ABox.Messages.Bus;
using ABox.Messages.Envelopes.Results;
using Microsoft.Extensions.DependencyInjection;
using Notes.App.Features.Notebook.Slices.CreateNote;
using Notes.App.Features.Notebook.Slices.ListNotes;

await using OwnedScope root = new CompositionRoot().Detect().UseContainer(new MicrosoftBridge()).Build();

await using(OwnedScope create = root.CreateChild())
{
    await create.Services.GetRequiredService<IBus>().Send(new CreateNoteCommand("hello"));
}

await using OwnedScope list = root.CreateChild();
Result<ListNotesResponse> notes = await list.Services.GetRequiredService<IBus>().Send(new ListNotesCommand());
Console.WriteLine(string.Join(", ", notes.Value.Texts));
