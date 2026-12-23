using ABox.Messages.Contracts;
using ABox.TypeScan;
using ABox.Vsa.Tests.Events;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Vsa.Tests;

public sealed class EventTests
{
    [Test]
    public async Task Each_handler_runs_after_a_handler_throws_and_the_publisher_gets_the_error()
    {
        List<string> log = new();

        Result result = await PublishAsync(new OrderPlaced(log));

        using(Assert.EnterMultipleScope())
        {
            Assert.That(log, Is.EquivalentTo(new[] { nameof(InvoiceHandler), nameof(StockHandler) }));
            Assert.That(result.Error?.Message, Is.EqualTo("FailingHandler failed: The mail server is down."));
        }
    }

    private static async Task<Result> PublishAsync(IEvent message)
    {
        ServiceCollection services = new();
        services.AddTypeScan(new TypeScope([typeof(EventTests).Assembly], [typeof(OrderPlaced).Namespace!], []));
        services.AddVsa(typeof(EventTests).Assembly);
        await using ServiceProvider serviceProvider = services.BuildServiceProvider();
        await using AsyncServiceScope asyncServiceScope = serviceProvider.CreateAsyncScope();
        return await asyncServiceScope.ServiceProvider.GetRequiredService<IBus>().Publish(message);
    }
}
