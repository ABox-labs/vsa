namespace ABox.Vsa.Rules.Concepts;

using Umpire.Definition.Concepts;

// One capability of the app, in its own folder below Features.
public sealed class Feature : Concept {
    protected override void Configure(ConceptOptions conceptOptions) => conceptOptions.Folder = "Features";
}
