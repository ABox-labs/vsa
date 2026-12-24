using ABox.Umpire.Architectures;

namespace ABox.Vsa.Rules.Concepts;

public sealed class Slice: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Slices";
    }
}
