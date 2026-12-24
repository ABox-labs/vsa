using ABox.Composition.Installers;
using ABox.Vsa.Infrastructure;
using ABox.Vsa.Tests.Infrastructure;

namespace ABox.Vsa.Tests.Installers;

public sealed class ShopInstaller: Installer
{
    protected override void Install(InstallContext context)
    {
        context.Scoped<IRepository<Receipt, int>, ReceiptFile>();
    }
}
