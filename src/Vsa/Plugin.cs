namespace ABox.Vsa;

// The class at the top of a plugin folder. Plugins install before features, so a feature can replace a service.
public abstract class Plugin : Module {
    protected internal override int Order => 0;
}
