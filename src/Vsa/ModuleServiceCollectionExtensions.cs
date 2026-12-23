namespace ABox.Vsa;

using System.Reflection;
using ABox.TypeScan;
using Microsoft.Extensions.DependencyInjection;

public static class ModuleServiceCollectionExtensions {
    // Installs each module of the assembly: first the plugins, then the features.
    public static IServiceCollection AddModules(this IServiceCollection services, Assembly assembly) {
        var modules = LoadedTypes.Of(assembly)
            .Where(type => typeof(Module).IsAssignableFrom(type) && !type.IsAbstract)
            .Select(Create)
            .OrderBy(module => module.Order)
            .ThenBy(module => module.GetType().FullName, StringComparer.Ordinal);
        foreach (var module in modules) {
            module.Configure(services);
        }
        return services;
    }

    static Module Create(Type type) =>
        type.GetConstructor(Type.EmptyTypes) is null
            ? throw new InvalidOperationException($"The module {type.FullName} needs a public constructor with no parameters.")
            : (Module)Activator.CreateInstance(type)!;
}
