using ABox.Composition.Installers;
using ABox.Vsa.Infrastructure;
using Notes.App.Features.Notebook.Domain;

namespace Notes.App.Features.Notebook;

public sealed class NotebookInstaller: Installer
{
    protected override void Install(InstallContext context)
    {
        context.Scoped<IRepository<Note, Guid>, JsonFileRepository<Note, Guid>>();
    }
}
