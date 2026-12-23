using ABox.Umpire.Definition.Concepts;

namespace ABox.Vsa.Rules.Layers;

public sealed class SharedDomain: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Shared";
    }
}
