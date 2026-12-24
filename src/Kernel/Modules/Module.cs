using Microsoft.Extensions.DependencyInjection;

namespace ABox.Vsa.Modules;

public abstract class Module
{
    public void Install(IServiceCollection services)
    {
        Configure(services);
    }

    protected virtual void Configure(IServiceCollection services)
    {
    }
}
