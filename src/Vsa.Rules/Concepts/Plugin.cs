namespace ABox.Vsa.Rules.Concepts;

using Umpire.Definition.Concepts;

// A service that features share, in its own folder below Plugins.
public sealed class Plugin : Concept {
    protected override void Configure(ConceptOptions conceptOptions) => conceptOptions.Folder = "Plugins";
}
