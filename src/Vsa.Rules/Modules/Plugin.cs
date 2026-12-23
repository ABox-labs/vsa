using ABox.Umpire.Definition.Concepts;

namespace ABox.Vsa.Rules.Modules;

public sealed class Plugin: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Plugins";
    }
}
