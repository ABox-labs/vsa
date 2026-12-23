using ABox.Vsa.Modules;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Vsa.Tests.Modules;

public sealed class BillingModule: Module
{
    protected override void Configure(IServiceCollection services)
    {
        services.AddSingleton(nameof(BillingModule));
    }
}
