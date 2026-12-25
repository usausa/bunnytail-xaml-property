namespace BunnyTail.XamlProperty.Shared.Helpers;

using System.Collections.Immutable;

using BunnyTail.XamlProperty.Shared.Models;

using Microsoft.CodeAnalysis;

using SourceGenerateHelper;

internal static class ContainingTypeHelper
{
    public static string GetNamespace(INamedTypeSymbol containingType) =>
        String.IsNullOrEmpty(containingType.ContainingNamespace.Name)
            ? string.Empty
            : containingType.ContainingNamespace.ToDisplayString();

    public static EquatableArray<ContainingTypeModel> GetContainingTypeModels(INamedTypeSymbol containingType) =>
        containingType.ContainingType is null
            ? EquatableArray<ContainingTypeModel>.Empty
            : new(containingType.GetContainingTypes().Select(static x => new ContainingTypeModel(x.GetDeclarationName(), x.GetDeclarationKeyword())));

    public static bool HasFieldConflict(INamedTypeSymbol containingType, string fieldName, IEnumerable<ISymbol> others, SyntaxNode syntax)
    {
        if (!containingType.GetMembers(fieldName).IsEmpty)
        {
            return true;
        }

        foreach (var other in others)
        {
            var location = other.Locations.FirstOrDefault(static x => x.IsInSource);
            if (location?.SourceTree is null)
            {
                continue;
            }

            var order = String.CompareOrdinal(location.SourceTree.FilePath, syntax.SyntaxTree.FilePath);
            if ((order < 0) || ((order == 0) && (location.SourceSpan.Start < syntax.SpanStart)))
            {
                return true;
            }
        }

        return false;
    }

    public static bool HidesBaseMember(Compilation compilation, INamedTypeSymbol containingType, string propertyName, string getterName, string fieldName, string propertyAttributeName, string attachedAttributeName)
    {
        var type = containingType.BaseType;
        return type is { MetadataToken: 0 }
            ? HidesDeclaredMember(compilation, containingType, type, propertyName, getterName, fieldName, propertyAttributeName, attachedAttributeName)
            : HidesCompiledMember(compilation, containingType, type, fieldName);
    }

    private static bool HidesDeclaredMember(Compilation compilation, INamedTypeSymbol containingType, INamedTypeSymbol? type, string propertyName, string getterName, string fieldName, string propertyAttributeName, string attachedAttributeName)
    {
        while (type is { MetadataToken: 0 })
        {
            if (HasAccessibleMember(compilation, containingType, type.GetMembers(fieldName), null) ||
                HasAccessibleMember(compilation, containingType, type.GetMembers(propertyName), propertyAttributeName) ||
                HasAccessibleMember(compilation, containingType, type.GetMembers(getterName), attachedAttributeName))
            {
                return true;
            }

            type = type.BaseType;
        }

        return HidesCompiledMember(compilation, containingType, type, fieldName);
    }

    private static bool HidesCompiledMember(Compilation compilation, INamedTypeSymbol containingType, INamedTypeSymbol? type, string fieldName)
    {
        while (type is { SpecialType: not SpecialType.System_Object })
        {
            if (HasAccessibleMember(compilation, containingType, type.GetMembers(fieldName), null))
            {
                return true;
            }

            type = type.BaseType;
        }

        return false;
    }

    private static bool HasAccessibleMember(Compilation compilation, INamedTypeSymbol containingType, ImmutableArray<ISymbol> members, string? attributeName)
    {
        foreach (var member in members)
        {
            if (((attributeName is null) || member.HasAttribute(attributeName)) && compilation.IsSymbolAccessibleWithin(member, containingType))
            {
                return true;
            }
        }

        return false;
    }
}
