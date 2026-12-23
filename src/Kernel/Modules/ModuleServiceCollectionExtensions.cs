using System.Reflection;
using ABox.TypeScan;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Vsa.Modules;

internal static class ModuleServiceCollectionExtensions
{
    public static IServiceCollection AddModules(this IServiceCollection services, Assembly assembly)
    {
        foreach(Module module in InstallOrder(assembly))
        {
            module.Configure(services);
        }
        return services;
    }

    private static IEnumerable<Module> InstallOrder(Assembly assembly)
    {
        return LoadedTypes.Of(assembly)
            .Where(type => typeof(Module).IsAssignableFrom(type) && !type.IsAbstract)
            .Select(Create)
            .OrderBy(module => module.Order)
            .ThenBy(module => module.GetType().FullName, StringComparer.Ordinal);
    }

    private static Module Create(Type type)
    {
        return type.GetConstructor(Type.EmptyTypes) is null
            ? throw new InvalidOperationException($"The module {type.FullName} needs a public constructor with no parameters.")
            : (Module)Activator.CreateInstance(type)!;
    }
}
