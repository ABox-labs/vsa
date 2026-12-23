using System.Reflection;
using ABox.TypeScan;

namespace ABox.Vsa.Modules;

internal sealed class ModuleScan(Assembly assembly)
{
    public IEnumerable<Module> Modules()
    {
        return LoadedTypes.Of(assembly)
            .Where(type => type.IsSubclassOf(typeof(Module)) && !type.IsAbstract)
            .OrderBy(type => type.FullName, StringComparer.Ordinal)
            .Select(Create);
    }

    private Module Create(Type type)
    {
        return type.GetConstructor(Type.EmptyTypes) is null
            ? throw new InvalidOperationException($"The module {type.FullName} needs a public constructor with no parameters.")
            : (Module)Activator.CreateInstance(type)!;
    }
}
