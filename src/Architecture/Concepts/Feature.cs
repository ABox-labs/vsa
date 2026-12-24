using ABox.Umpire.Architectures;

namespace ABox.Vsa.Rules.Concepts;

public sealed class Feature: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Features";
    }
}
