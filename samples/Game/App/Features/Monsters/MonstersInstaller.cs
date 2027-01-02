using ABox.Composition.Installers;
using Game.App.Features.Monsters.Domain;

namespace Game.App.Features.Monsters;

public sealed class MonstersInstaller: Installer
{
    protected override void Install(InstallContext context)
    {
        context.Scoped<MonsterSpawner>();
    }
}
