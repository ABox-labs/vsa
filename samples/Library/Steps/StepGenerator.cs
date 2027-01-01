using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Prose.Steps;

[Generator]
public sealed class StepGenerator: IIncrementalGenerator
{
    private const string Shared = "Prose.App.Features.Checks.Domain.Shared";

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        IncrementalValuesProvider<string?> steps = context.SyntaxProvider.CreateSyntaxProvider(
            (syntaxNode, _) => syntaxNode is RecordDeclarationSyntax { BaseList: not null },
            (syntaxContext, cancellationToken) => syntaxContext.SemanticModel.GetDeclaredSymbol(syntaxContext.Node, cancellationToken) is INamedTypeSymbol type && IsCheck(type) ? Step(type) : null);
        context.RegisterSourceOutput(steps.Where(step => step is not null).Collect(), (output, sources) => output.AddSource("Steps.g.cs", $"namespace {Shared};\n\n{string.Join("\n", sources)}"));
    }

    private static bool IsCheck(INamedTypeSymbol type)
    {
        return !type.IsAbstract && type.DeclaredAccessibility == Accessibility.Public && type.BaseType?.ToDisplayString() == $"{Shared}.Check";
    }

    private static string Step(INamedTypeSymbol type)
    {
        IParameterSymbol[] parameters = type.InstanceConstructors.Single(constructor => !IsCopy(constructor, type)).Parameters.ToArray();
        string declared = string.Concat(parameters.Select(parameter => $", {parameter.Type.ToDisplayString()} {Lower(parameter.Name)}"));
        string passed = string.Join(", ", parameters.Select(parameter => Lower(parameter.Name)));
        return $$"""
            public static class {{type.Name}}Step
            {
                public static LineRule {{type.Name}}(this LineRule lineRule{{declared}})
                {
                    return lineRule.And(new {{type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)}}({{passed}}));
                }
            }

            """;
    }

    private static bool IsCopy(IMethodSymbol constructor, INamedTypeSymbol type)
    {
        return constructor.Parameters.Length == 1 && SymbolEqualityComparer.Default.Equals(constructor.Parameters[0].Type, type);
    }

    private static string Lower(string name)
    {
        return char.ToLowerInvariant(name[0]) + name.Substring(1);
    }
}
