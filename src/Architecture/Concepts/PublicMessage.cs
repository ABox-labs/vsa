using ABox.Umpire.Architectures;
using ABox.Vsa.Messages;
using Microsoft.CodeAnalysis;

namespace ABox.Vsa.Rules.Concepts;

public sealed class PublicMessage: Concept, IConceptResolver
{
    public bool Resolve(INamedTypeSymbol type)
    {
        return IsMessage(type) || type.ContainingNamespace.GetTypeMembers().Any(message => IsMessage(message) && Uses(message.BaseType!, type));
    }

    private static bool IsMessage(INamedTypeSymbol type)
    {
        return type.Is<Request<object>>() || type.Is<IntegrationEvent>();
    }

    private static bool Uses(INamedTypeSymbol generic, INamedTypeSymbol type)
    {
        return generic.TypeArguments.OfType<INamedTypeSymbol>().Any(argument => SymbolEqualityComparer.Default.Equals(argument, type) || Uses(argument, type));
    }
}
