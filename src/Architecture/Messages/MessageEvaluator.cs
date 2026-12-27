using ABox.Messages.Handlers;
using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Vsa.Rules.Messages;

public abstract record MessageEvaluator: Evaluator<TypeContext>
{
    private protected static IReadOnlyList<INamedTypeSymbol> Handlers(TypeContext context)
    {
        return [.. context.ConceptMap.Types.Where(type => !type.IsAbstract && Handles(type, context.NamedTypeSymbol))];
    }

    private static bool Handles(INamedTypeSymbol type, INamedTypeSymbol message)
    {
        return type.AllInterfaces.Any(contract => contract.Is<IHandler>() && contract.TypeArguments.Contains(message, SymbolEqualityComparer.Default));
    }
}
