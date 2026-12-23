using ABox.Messages.Contracts;
using ABox.Messages.Handlers;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Vsa.Tests.Messages;

public sealed class MessageTests
{
    [Test]
    public void Commands_have_their_own_pipeline()
    {
        ServiceCollection services = new();

        services.AddVsa(typeof(MessageTests).Assembly);

        Assert.That(services.HasPipeline(typeof(ICommand<>)), Is.True);
    }
}
