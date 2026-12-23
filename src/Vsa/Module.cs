namespace ABox.Vsa;

using Microsoft.Extensions.DependencyInjection;

// The class at the top of a feature folder. It registers the services of the feature.
// The bus finds the handlers in the type scan, so a module does not register them.
public abstract class Module {
    // Lower first. Modules with the same order install by name.
    protected internal virtual int Order => 1;

    protected internal virtual void Configure(IServiceCollection services) {
    }
}
