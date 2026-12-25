using ABox.Composition;
using ABox.Composition.Microsoft;
using ABox.Composition.Scopes;
using ABox.Messages;
using ABox.Messages.Messages;
using ABox.Vsa.Infrastructure;
using ABox.Vsa.Messages;
using ABox.Vsa.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Vsa.Tests;

public sealed class VsaInstallerTests
{
    [TestCase(typeof(ICommand<>))]
    [TestCase(typeof(Request<>))]
    [TestCase(typeof(IntegrationEvent))]
    public void Message_kind_has_its_own_pipeline(Type message)
    {
        ServiceCollection services = new();

        Root().InstallTo(services);

        Assert.That(services.HasPipeline(message), Is.True);
    }

    [Test]
    public void Repository_is_in_memory_by_default()
    {
        using OwnedScope root = Root().UseContainer(new MicrosoftBridge()).Build();
        using OwnedScope scope = root.CreateChild();

        IRepository<Invoice, int> invoices = scope.Services.GetRequiredService<IRepository<Invoice, int>>();

        Assert.That(invoices, Is.TypeOf<InMemoryRepository<Invoice, int>>());
    }

    [Test]
    public void The_app_can_replace_a_repository()
    {
        using OwnedScope root = Root().UseContainer(new MicrosoftBridge()).Build();
        using OwnedScope scope = root.CreateChild();

        IRepository<Receipt, int> receipts = scope.Services.GetRequiredService<IRepository<Receipt, int>>();

        Assert.That(receipts, Is.TypeOf<ReceiptFile>());
    }

    private static CompositionRoot Root()
    {
        return new CompositionRoot().Detect(typeof(VsaInstallerTests).Assembly);
    }
}
