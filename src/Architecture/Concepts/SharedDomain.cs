using ABox.Umpire.Architectures;

namespace ABox.Vsa.Rules.Concepts;

public sealed class SharedDomain: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Shared";
    }
}
