using ABox.Vsa.Modules;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Vsa.Tests.Modules;

public sealed class OrdersModule: Module
{
    protected override void Configure(IServiceCollection services)
    {
        services.AddSingleton(nameof(OrdersModule));
    }
}
