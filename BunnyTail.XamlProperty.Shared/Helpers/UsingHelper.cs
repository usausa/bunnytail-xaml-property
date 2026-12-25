namespace BunnyTail.XamlProperty.Shared.Helpers;

using System.Runtime.CompilerServices;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using SourceGenerateHelper;

internal static class UsingHelper
{
    private static readonly ConditionalWeakTable<SemanticModel, ScopeUsings?[]> Cache = new();

    public static EquatableArray<UsingInfo> GetUsings(SemanticModel semanticModel, SyntaxNode syntax, bool includeAliases)
    {
        var scope = syntax.FirstAncestorOrSelf<BaseNamespaceDeclarationSyntax>() ?? syntax.SyntaxTree.GetRoot();
        var entries = Cache.GetValue(semanticModel, static _ => new ScopeUsings?[2]);
        var index = includeAliases ? 1 : 0;
        var entry = entries[index];
        if (entry?.Scope != scope)
        {
            entry = new ScopeUsings(scope, semanticModel.GetUsings(scope, includeAliases));
            entries[index] = entry;
        }

        return entry.Usings;
    }

    private sealed record ScopeUsings(
        SyntaxNode Scope,
        EquatableArray<UsingInfo> Usings);
}
