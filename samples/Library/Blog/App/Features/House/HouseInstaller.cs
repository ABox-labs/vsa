using ABox.Composition.Installers;
using Blog.App.Features.House.Domain;
using Prose.App.Features.Checks.Domain.Shared;

namespace Blog.App.Features.House;

public sealed class HouseInstaller: Installer
{
    protected override void Install(InstallContext context)
    {
        context.Scoped<StyleGuide, HouseGuide>();
    }
}
