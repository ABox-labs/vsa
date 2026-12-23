using System.Reflection;
using ABox.Vsa.Messages;
using ABox.Vsa.Modules;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Vsa;

public static class VsaServiceCollectionExtensions
{
    public static IServiceCollection AddVsa(this IServiceCollection services, Assembly assembly)
    {
        return services
            .AddMessages()
            .AddModules(assembly);
    }
}
