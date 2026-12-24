using ABox.Messages.Contracts;
using ABox.Messages.Handlers;
using ABox.Vsa.Infrastructure;
using ABox.Vsa.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Vsa.Tests;

public sealed class KernelTests
{
    [Test]
    public void Commands_have_their_own_pipeline()
    {
        ServiceCollection services = new();

        new VsaKernel().Install(services, typeof(KernelTests).Assembly);

        Assert.That(services.HasPipeline(typeof(ICommand<>)), Is.True);
    }

    [Test]
    public void Repository_is_in_memory_by_default()
    {
        ServiceCollection services = new();
        new VsaKernel().Install(services, typeof(KernelTests).Assembly);
        using ServiceProvider serviceProvider = services.BuildServiceProvider();
        using IServiceScope serviceScope = serviceProvider.CreateScope();

        IRepository<Invoice, int> invoices = serviceScope.ServiceProvider.GetRequiredService<IRepository<Invoice, int>>();

        Assert.That(invoices, Is.TypeOf<InMemoryRepository<Invoice, int>>());
    }
}
