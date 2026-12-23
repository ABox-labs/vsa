using ABox.Messages.Contracts;
using ABox.Messages.Handlers;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Vsa.Messages;

internal static class MessageServiceCollectionExtensions
{
    public static IServiceCollection AddMessages(this IServiceCollection services)
    {
        return services
            .AddPipeline(new PipelineBuilder(typeof(ICommand<>)))
            .AddPipeline(new PipelineBuilder<IEvent>());
    }
}
