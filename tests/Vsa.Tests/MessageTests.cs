using ABox.Messages.Contracts;
using ABox.Messages.Handlers;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Vsa.Tests;

public sealed class MessageTests
{
    [TestCase(typeof(ICommand<>))]
    [TestCase(typeof(IEvent))]
    public void Commands_and_events_have_their_own_pipeline(Type message)
    {
        ServiceCollection services = new();

        services.AddVsa(typeof(MessageTests).Assembly);

        Assert.That(services.HasPipeline(message), Is.True);
    }
}
