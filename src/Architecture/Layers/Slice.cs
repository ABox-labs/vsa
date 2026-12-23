using ABox.Umpire.Definition.Concepts;

namespace ABox.Vsa.Rules.Layers;

public sealed class Slice: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Slices";
    }
}
