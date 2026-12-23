using ABox.Umpire.Definition.Concepts;

namespace ABox.Vsa.Rules.Concepts;

public sealed class Feature: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Features";
    }
}
