namespace ABox.Vsa.Rules.Concepts;

using Umpire.Definition.Concepts;

// One operation of a feature: a message, its handler and its response.
public sealed class Slice : Concept {
    protected override void Configure(ConceptOptions conceptOptions) => conceptOptions.Folder = "Slices";
}
