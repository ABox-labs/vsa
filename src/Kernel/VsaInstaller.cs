using ABox.Composition.Installers;
using ABox.Messages;
using ABox.Messages.Behaviours;
using ABox.Messages.Messages;
using ABox.Messages.Pipelines;
using ABox.TypeScan;
using ABox.Vsa.Infrastructure;
using ABox.Vsa.Messages;
using ABox.Vsa.Presenters;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Vsa;

public sealed class VsaInstaller: Installer
{
    protected override void Install(InstallContext context)
    {
        context.Services.AddPipeline(new PipelineBuilder(typeof(ICommand<>)));
        context.Services.AddPipeline(new PipelineBuilder(typeof(Request<>)));
        context.Services.AddPipeline(new PipelineBuilder<IntegrationEvent>());
        context.Services.AddPipeline(new PipelineBuilder<IntegrationEvent>().Where<IBehaviour, Presenter>().AcrossScopes());
        context.Services.AddTypesOf<Presenter>();
        context.Services.AddSingleton(typeof(InMemoryStore<,>));
        context.Services.AddScoped(typeof(IRepository<,>), typeof(InMemoryRepository<,>));
    }
}
