using ABox.Composition;
using ABox.Composition.Microsoft;
using ABox.Composition.Scopes;
using ABox.Messages.Bus;
using ABox.Messages.Envelopes.Results;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Vsa.Tests.Messages;

public sealed class MessageTests
{
    [Test]
    public async Task Request_gives_the_response_of_its_handler()
    {
        await using OwnedScope root = Root();
        await using OwnedScope scope = root.CreateChild();

        Result<int> stock = await scope.Services.GetRequiredService<IBus>().Send(new CountStock("tea"));

        Assert.That(stock.Value, Is.EqualTo(3));
    }

    [Test]
    public async Task Event_reaches_each_handler()
    {
        await using OwnedScope root = Root();
        await using OwnedScope scope = root.CreateChild();
        List<string> log = [];

        Result result = await scope.Services.GetRequiredService<IBus>().Send(new OrderPlaced(log));

        using(Assert.EnterMultipleScope())
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(log, Is.EquivalentTo(new[] { nameof(BillOrder), nameof(ShipOrder), nameof(OrderScreen) }));
        }
    }

    private static OwnedScope Root()
    {
        return new CompositionRoot().Detect(typeof(MessageTests).Assembly).Build(new MicrosoftBridge());
    }
}
