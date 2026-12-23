using ABox.Umpire.Definition.Concepts;

namespace ABox.Vsa.Rules.Modules;

public sealed class Slice: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Slices";
    }
}
