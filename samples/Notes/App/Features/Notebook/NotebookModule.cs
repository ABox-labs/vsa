namespace Notes.App.Features.Notebook;

using ABox.Vsa;
using Microsoft.Extensions.DependencyInjection;
using Notes.App.Features.Notebook.Domain;
using Notes.App.Features.Notebook.Infrastructure;

public sealed class NotebookModule : Module {
    protected override void Configure(IServiceCollection services) => services.AddScoped<IRepository<Note, Guid>, NoteFile>();
}
