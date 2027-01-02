using ABox.Composition.Installers;
using Game.App.Plugins.Entities.Model;

namespace Game.App.Plugins.Entities;

public sealed class EntitiesInstaller: Installer
{
    protected override void Install(InstallContext context)
    {
        context.Scoped<EntityList>();
    }
}
