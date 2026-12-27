using ABox.Messages.Messages;
using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Relations;
using ABox.Vsa.Messages;
using Microsoft.CodeAnalysis;

namespace ABox.Vsa.Rules.Messages;

public sealed record HandledOnce: MessageEvaluator
{
    private static readonly string?[] messageAssemblies = [typeof(IMessage).Assembly.GetName().Name, typeof(IntegrationEvent).Assembly.GetName().Name];

    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "VSA001",
        "Wrong number of handlers",
        "{0} type '{1}' has {2} handlers. Fix: give '{1}' one handler.",
        "Messages",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    protected override IEnumerable<Diagnostic> Check(TypeContext context)
    {
        int count = Handlers(context).Count;
        if(count == 1 || (count == 0 && IsHandledByPackage(context.NamedTypeSymbol)))
        {
            return [];
        }
        return [Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Name, count)];
    }

    private static bool IsHandledByPackage(INamedTypeSymbol message)
    {
        return message.BaseType is INamedTypeSymbol baseType && baseType.Is<IMessage>() && (IsFromOtherPackage(baseType) || IsHandledByPackage(baseType));
    }

    private static bool IsFromOtherPackage(INamedTypeSymbol type)
    {
        return type.DeclaringSyntaxReferences.IsEmpty && !messageAssemblies.Contains(type.ContainingAssembly.Name);
    }
}
