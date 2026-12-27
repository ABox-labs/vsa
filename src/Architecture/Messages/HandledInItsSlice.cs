using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations;
using ABox.Vsa.Rules.Concepts;
using Microsoft.CodeAnalysis;

namespace ABox.Vsa.Rules.Messages;

public sealed record HandledInItsSlice: MessageEvaluator
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "VSA002",
        "Handler in another slice",
        "{0} type '{1}' has its handler '{2}' in another slice. Fix: move '{2}' to the slice of '{1}'.",
        "Messages",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    protected override IEnumerable<Diagnostic> Check(TypeContext context)
    {
        string? slice = Slice(context.Place);
        return Handlers(context)
            .Where(handler => Slice(context.ConceptMap.Of(handler)) != slice)
            .Select(handler => Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Name, handler.Name));
    }

    private static string? Slice(Place? place)
    {
        return place?.Of(typeof(Slice))?.Address;
    }
}
