using ABox.Umpire.Definition.Concepts;

namespace ABox.Vsa.Rules.Concepts;

public sealed class SharedDomain: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Shared";
    }
}
