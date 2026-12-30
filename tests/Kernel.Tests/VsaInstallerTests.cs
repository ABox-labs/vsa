using ABox.Composition;
using ABox.Composition.Microsoft;
using ABox.Composition.Scopes;
using ABox.Messages;
using ABox.Messages.Messages;
using ABox.Messages.Pipelines;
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
    public void The_app_can_add_a_pipeline_for_a_message_kind(Type message)
    {
        ServiceCollection services = new();
        Root().InstallTo(services);

        services.AddPipeline(new PipelineBuilder(message));

        Assert.That(services.HasPipeline(message), Is.True);
    }

    [Test]
    public void Repository_is_in_memory_by_default()
    {
        using OwnedScope root = Root().Build(new MicrosoftBridge());
        using OwnedScope scope = root.CreateChild();

        IRepository<Invoice, int> invoices = scope.Services.GetRequiredService<IRepository<Invoice, int>>();

        Assert.That(invoices, Is.TypeOf<InMemoryRepository<Invoice, int>>());
    }

    [Test]
    public async Task Default_repository_keeps_saved_entities_after_its_scope()
    {
        await using OwnedScope root = Root().Build(new MicrosoftBridge());
        await using(OwnedScope first = root.CreateChild())
        {
            IRepository<Invoice, int> invoices = first.Services.GetRequiredService<IRepository<Invoice, int>>();
            invoices.Add(new Invoice(3));
            await invoices.SaveChangesAsync(CancellationToken.None);
        }
        await using OwnedScope second = root.CreateChild();

        Invoice? invoice = await second.Services.GetRequiredService<IRepository<Invoice, int>>().GetAsync(3, CancellationToken.None);

        Assert.That(invoice, Is.Not.Null);
    }

    [Test]
    public void The_app_can_replace_a_repository()
    {
        using OwnedScope root = Root().Build(new MicrosoftBridge());
        using OwnedScope scope = root.CreateChild();

        IRepository<Receipt, int> receipts = scope.Services.GetRequiredService<IRepository<Receipt, int>>();

        Assert.That(receipts, Is.TypeOf<ReceiptFile>());
    }

    [Test]
    public async Task The_app_can_use_json_for_all_repositories()
    {
        string folder = Path.Combine("Data", typeof(Invoice).FullName!);
        ServiceCollection services = new();
        Root().InstallTo(services);
        services.AddScoped(typeof(IRepository<,>), typeof(JsonFileRepository<,>));
        await using ServiceProvider provider = services.BuildServiceProvider();
        await using AsyncServiceScope scope = provider.CreateAsyncScope();
        IRepository<Invoice, int> invoices = scope.ServiceProvider.GetRequiredService<IRepository<Invoice, int>>();

        try
        {
            invoices.Add(new Invoice(4));
            await invoices.SaveChangesAsync(CancellationToken.None);

            using(Assert.EnterMultipleScope())
            {
                Assert.That(Path.Combine(folder, "4.json"), Does.Exist);
                Assert.That(
                    scope.ServiceProvider.GetRequiredService<IRepository<Receipt, int>>(),
                    Is.TypeOf<ReceiptFile>());
            }
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }

    private static CompositionRoot Root()
    {
        return new CompositionRoot().Detect(typeof(VsaInstallerTests).Assembly);
    }
}
