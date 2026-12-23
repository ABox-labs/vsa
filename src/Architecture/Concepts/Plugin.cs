using ABox.Umpire.Definition.Concepts;

namespace ABox.Vsa.Rules.Concepts;

public sealed class Plugin: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Plugins";
    }
}
