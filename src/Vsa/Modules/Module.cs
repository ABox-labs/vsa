using Microsoft.Extensions.DependencyInjection;

namespace ABox.Vsa.Modules;

public abstract class Module
{
    protected internal virtual int Order => 1;

    protected internal virtual void Configure(IServiceCollection services)
    {
    }
}
