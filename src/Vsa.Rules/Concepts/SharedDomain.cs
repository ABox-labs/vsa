namespace ABox.Vsa.Rules.Concepts;

using Umpire.Definition.Concepts;

// The part of a domain that other features can use.
public sealed class SharedDomain : Concept {
    protected override void Configure(ConceptOptions conceptOptions) => conceptOptions.Folder = "Shared";
}
