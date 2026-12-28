using ABox.Composition.Installers;
using ABox.Vsa.Infrastructure;
using Notes.App.Features.Notebook.Domain;
using Notes.App.Features.Notebook.Infrastructure;

namespace Notes.App.Features.Notebook;

public sealed class NotebookInstaller: Installer
{
    protected override void Install(InstallContext context)
    {
        context.Scoped<IRepository<Note, Guid>, NoteRepository>();
    }
}
