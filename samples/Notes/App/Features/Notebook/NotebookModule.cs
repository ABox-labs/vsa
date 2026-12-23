using ABox.Vsa.Infrastructure;
using ABox.Vsa.Modules;
using Microsoft.Extensions.DependencyInjection;
using Notes.App.Features.Notebook.Domain;
using Notes.App.Features.Notebook.Infrastructure;

namespace Notes.App.Features.Notebook;

public sealed class NotebookModule: Module
{
    protected override void Configure(IServiceCollection services)
    {
        services.AddScoped<IRepository<Note, Guid>, NoteFile>();
    }
}
