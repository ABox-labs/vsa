using ABox.Messages.Handlers;
using ABox.Messages.Messages;
using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;
using ABox.Vsa.Messages;
using Microsoft.CodeAnalysis;

namespace ABox.Vsa.Rules.Messages;

public sealed record OneKindOfMessage: Evaluator<PlaceContext>
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "VSA003",
        "More than one kind of message",
        "{0} place '{1}' handles {2}. Fix: make one place for each kind.",
        "Messages",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    protected override IEnumerable<Diagnostic> Check(PlaceContext context)
    {
        string[] kinds = [.. context.Types.SelectMany(Messages).Select(Kind).OfType<string>().Distinct().Order(StringComparer.Ordinal)];
        if(kinds.Length <= 1)
        {
            return [];
        }
        return [Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Name, string.Join(" and ", kinds))];
    }

    private static IEnumerable<INamedTypeSymbol> Messages(INamedTypeSymbol type)
    {
        return type.AllInterfaces.Where(contract => contract.Is<IHandler>()).SelectMany(contract => contract.TypeArguments).OfType<INamedTypeSymbol>();
    }

    private static string? Kind(INamedTypeSymbol message)
    {
        if(message.Is<ICommand>())
        {
            return "commands";
        }
        if(message.Is<Request<object>>())
        {
            return "requests";
        }
        return message.Is<IntegrationEvent>() ? "events" : null;
    }
}
