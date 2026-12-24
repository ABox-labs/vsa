using System.Reflection;
using ABox.Messages.Contracts;
using ABox.Messages.Handlers;
using ABox.Vsa.Infrastructure;
using ABox.Vsa.Modules;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Vsa;

public class VsaKernel
{
    public void Install(IServiceCollection services, Assembly assembly)
    {
        Configure(services);
        foreach(Modules.Module module in new ModuleScan(assembly).Modules())
        {
            module.Install(services);
        }
    }

    protected virtual void Configure(IServiceCollection services)
    {
        services.AddPipeline(new PipelineBuilder(typeof(ICommand<>)));
        services.AddSingleton(typeof(InMemoryStore<,>));
        services.AddScoped(typeof(IRepository<,>), typeof(InMemoryRepository<,>));
    }
}
