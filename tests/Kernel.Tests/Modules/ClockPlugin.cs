using ABox.Vsa.Modules;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Vsa.Tests.Modules;

public sealed class ClockPlugin: Plugin
{
    protected override void Configure(IServiceCollection services)
    {
        services.AddSingleton(nameof(ClockPlugin));
    }
}
