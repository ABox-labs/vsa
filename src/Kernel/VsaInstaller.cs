using ABox.Composition.Installers;
using ABox.Types;
using ABox.Vsa.Infrastructure;
using ABox.Vsa.Presenters;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Vsa;

public sealed class VsaInstaller: Installer
{
    protected override void Install(InstallContext context)
    {
        context.Services.AddTypesOf<Presenter>();
        context.Services.AddScoped(typeof(IRepository<,>), typeof(InMemoryRepository<,>));
    }
}
