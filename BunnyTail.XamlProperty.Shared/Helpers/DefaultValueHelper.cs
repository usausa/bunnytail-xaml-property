namespace BunnyTail.XamlProperty.Shared.Helpers;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

using SourceGenerateHelper;

internal static class DefaultValueHelper
{
    private static readonly NameSyntax AttributeName = SyntaxFactory.ParseName("global::System.Attribute");

    private static readonly SyntaxList<ArrayRankSpecifierSyntax> RankSpecifiers = SyntaxFactory.SingletonList(
        SyntaxFactory.ArrayRankSpecifier(SyntaxFactory.SingletonSeparatedList<ExpressionSyntax>(SyntaxFactory.OmittedArraySizeExpression())));

    public static bool IsDefaultValueMember(Compilation compilation, INamedTypeSymbol containingType, string memberName, ITypeSymbol valueType)
    {
        var members = containingType.GetMembers(memberName);
        if (members.Length > 0)
        {
            return IsStaticValueOf(compilation, members[0], valueType);
        }

        for (var type = containingType.BaseType; type is not null; type = type.BaseType)
        {
            foreach (var member in type.GetMembers(memberName))
            {
                if (compilation.IsSymbolAccessibleWithin(member, containingType))
                {
                    return IsStaticValueOf(compilation, member, valueType);
                }
            }
        }

        return false;
    }

    private static bool IsStaticValueOf(Compilation compilation, ISymbol member, ITypeSymbol valueType)
    {
        var memberType = member switch
        {
            IFieldSymbol { IsStatic: true } field => field.Type,
            IPropertySymbol { IsStatic: true, GetMethod: not null } property => property.Type,
            _ => null
        };
        if (memberType is null)
        {
            return false;
        }

        var conversion = compilation.ClassifyConversion(memberType, valueType);
        return conversion.IsImplicit &&
               (conversion.IsIdentity || conversion.IsReference || conversion.IsBoxing ||
                (conversion.IsNullable && compilation.HasIdentityConversion(memberType, ((INamedTypeSymbol)valueType).TypeArguments[0])));
    }

    public static bool IsDefaultValueExpression(SemanticModel semanticModel, int position, string text, ITypeSymbol valueType) =>
        ClassifyExpression(semanticModel, position, text, valueType, out var unknown).IsImplicit || unknown;

    public static string? MakeObjectExpression(SemanticModel semanticModel, int position, string text, ITypeSymbol valueType, string valueTypeName)
    {
        var conversion = ClassifyExpression(semanticModel, position, text, valueType, out var unknown);
        if (unknown)
        {
            var arrayType = semanticModel.Compilation.CreateArrayTypeSymbol(valueType, 1, valueType.NullableAnnotation);
            return $"new {arrayType.ToDisplayString(SymbolDisplayFormats.FullyQualifiedNullable)} {{ {text} }}[0]";
        }

        if (!conversion.IsImplicit)
        {
            return null;
        }

        return conversion.IsIdentity || conversion.IsReference || conversion.IsBoxing || conversion.IsNullLiteral || (conversion.IsDefaultLiteral && !valueType.IsValueType)
            ? text
            : $"({valueTypeName})({text})";
    }

    private static Conversion ClassifyExpression(SemanticModel semanticModel, int position, string text, ITypeSymbol valueType, out bool unknown)
    {
        unknown = false;
        var expression = SyntaxFactory.ParseExpression(text);
        if (expression.ContainsDiagnostics)
        {
            return default;
        }

        return ClassifySimpleExpression(semanticModel, position, expression, valueType) ??
               ClassifyExpression(semanticModel, position, expression, valueType, out unknown);
    }

    private static Conversion? ClassifySimpleExpression(SemanticModel semanticModel, int position, ExpressionSyntax expression, ITypeSymbol valueType)
    {
        if (IsLiteral(expression) || IsStaticCreation(semanticModel, position, expression, valueType))
        {
            return ToImplicit(semanticModel.ClassifyConversion(position, expression, valueType));
        }

        var symbol = FindStaticSymbol(semanticModel, position, expression, out var type);
        if (symbol is null)
        {
            return null;
        }

        return ToImplicit(semanticModel.Compilation.ClassifyConversion(type!, valueType)) ??
               (symbol is IFieldSymbol { IsConst: true } ? ToImplicit(semanticModel.ClassifyConversion(position, expression, valueType)) : null);
    }

    private static Conversion? ToImplicit(Conversion conversion) =>
        conversion.IsImplicit ? conversion : null;

    private static bool IsLiteral(ExpressionSyntax expression) =>
        expression is LiteralExpressionSyntax or PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.UnaryMinusExpression, Operand: LiteralExpressionSyntax };

    private static bool IsStaticCreation(SemanticModel semanticModel, int position, ExpressionSyntax expression, ITypeSymbol valueType) =>
        (expression is ImplicitObjectCreationExpressionSyntax { Initializer: null } creation) &&
        (valueType.OriginalDefinition.SpecialType != SpecialType.System_Nullable_T) &&
        (FindStaticSymbol(semanticModel, position, SyntaxFactory.ObjectCreationExpression(ParseTypeName(valueType), creation.ArgumentList, null), out _) is not null);

    private static ISymbol? FindStaticSymbol(SemanticModel semanticModel, int position, ExpressionSyntax expression, out ITypeSymbol? type)
    {
        type = null;

        var name = expression;
        var argumentList = default(ArgumentListSyntax);
        if (expression is InvocationExpressionSyntax invocation)
        {
            name = invocation.Expression;
            argumentList = invocation.ArgumentList;
        }
        else if (expression is ObjectCreationExpressionSyntax { Initializer: null } creation)
        {
            name = creation.Type;
            argumentList = creation.ArgumentList;
        }

        if ((name is not (TypeSyntax or MemberAccessExpressionSyntax { Expression: TypeSyntax or MemberAccessExpressionSyntax })) ||
            ((argumentList is not null) && !argumentList.Arguments.All(x => IsLiteral(x.Expression) || (FindStaticSymbol(semanticModel, position, x.Expression, out _) is not null))))
        {
            return null;
        }

        var symbol = semanticModel.GetSpeculativeSymbolInfo(position, expression, SpeculativeBindingOption.BindAsExpression).Symbol;
        type = symbol switch
        {
            IFieldSymbol { IsStatic: true } field => field.Type,
            IPropertySymbol { IsStatic: true, GetMethod: { } getMethod } property when getMethod.DeclaredAccessibility == property.DeclaredAccessibility => property.Type,
            IMethodSymbol { MethodKind: MethodKind.Constructor } constructor => constructor.ContainingType,
            IMethodSymbol { IsStatic: true } method => method.ReturnType,
            _ => null
        };
        return type is null or IDynamicTypeSymbol ? null : symbol;
    }

    private static Conversion ClassifyExpression(SemanticModel semanticModel, int position, ExpressionSyntax expression, ITypeSymbol valueType, out bool unknown)
    {
        unknown = false;
        var arrayType = SyntaxFactory.ArrayType(ParseTypeName(valueType), RankSpecifiers);
        var attribute = SyntaxFactory.Attribute(AttributeName, SyntaxFactory.AttributeArgumentList(SyntaxFactory.SingletonSeparatedList(SyntaxFactory.AttributeArgument(
            SyntaxFactory.ArrayCreationExpression(arrayType, SyntaxFactory.InitializerExpression(SyntaxKind.ArrayInitializerExpression, SyntaxFactory.SingletonSeparatedList(expression)))))));
        if (!semanticModel.TryGetSpeculativeSemanticModel(position, attribute, out var speculativeModel))
        {
            return default;
        }

        var array = (ArrayCreationExpressionSyntax)attribute.ArgumentList!.Arguments[0].Expression;
        if (speculativeModel.GetOperation(array) is not { } operation)
        {
            return default;
        }

        var invalid = false;
        foreach (var item in operation.DescendantsAndSelf())
        {
            if (IsInstanceReference(item))
            {
                return default;
            }

            invalid |= item is IInvalidOperation;
        }

        var conversion = speculativeModel.GetConversion(array.Initializer!.Expressions[0]);
        if (conversion.IsImplicit && !invalid && !ContainsMissingType(valueType))
        {
            return conversion;
        }

        unknown = CanBeCompleted(speculativeModel, array.Initializer, valueType);
        return default;
    }

    private static bool IsInstanceReference(IOperation operation) =>
        operation switch
        {
            IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance } =>
                (!operation.IsImplicit || !IsInNameOf(operation)) && !IsTypeOrValue(operation.Parent),
            IMemberReferenceOperation { Member.IsStatic: false, Instance: null } => !IsInNameOf(operation),
            _ => false
        };

    private static bool IsInNameOf(IOperation operation)
    {
        for (var parent = operation.Parent; parent is not null; parent = parent.Parent)
        {
            if (parent is INameOfOperation)
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsTypeOrValue(IOperation? operation) =>
        (operation is IMemberReferenceOperation { Syntax: IdentifierNameSyntax { Parent: MemberAccessExpressionSyntax }, Type: { } type, Parent.Kind: OperationKind.Invalid or OperationKind.None } reference) &&
        ((type.Name == reference.Member.Name) || ContainsMissingType(type));

    private static bool CanBeCompleted(SemanticModel speculativeModel, SyntaxNode node, ITypeSymbol valueType)
    {
        var result = valueType.ContainsType(IsExtendable);
        foreach (var expression in node.DescendantNodes().OfType<ExpressionSyntax>())
        {
            var symbolInfo = speculativeModel.GetSymbolInfo(expression);
            if ((symbolInfo.Symbol is null) && (expression is SimpleNameSyntax { Parent: not NameColonSyntax, Identifier.Text: not "nameof" } name))
            {
                if (!CanBeResolved(speculativeModel, name, symbolInfo))
                {
                    return false;
                }

                result |= IsMissing(symbolInfo);
            }

            result = result ||
                     ((speculativeModel.GetTypeInfo(expression).Type is { } type) && type.ContainsType(IsExtendable)) ||
                     symbolInfo.CandidateSymbols.Any(static x => (x.ContainingType is not null) && IsExtendable(x.ContainingType));
        }

        return result;
    }

    private static bool CanBeResolved(SemanticModel speculativeModel, SimpleNameSyntax name, SymbolInfo symbolInfo)
    {
        var container = FindContainer(name);
        var containerInfo = container is null ? default : speculativeModel.GetSymbolInfo(container);
        var isStatic = (container is null) || (containerInfo.Symbol is ITypeSymbol);
        if (!IsMissing(symbolInfo))
        {
            return !isStatic || symbolInfo.CandidateSymbols.Any(static x => x.IsStatic);
        }

        var containerType = container is null ? null : speculativeModel.GetTypeInfo(container).Type;
        return (containerType is null or IDynamicTypeSymbol) ||
               (containerInfo.CandidateReason == CandidateReason.WrongArity) ||
               ContainsMissingType(containerType) ||
               IsExtendable(containerType) ||
               (!isStatic && (name.Parent!.Parent is InvocationExpressionSyntax));
    }

    private static ExpressionSyntax? FindContainer(SimpleNameSyntax name) =>
        name.Parent switch
        {
            MemberAccessExpressionSyntax access when access.Name == name => access.Expression,
            QualifiedNameSyntax qualified when qualified.Right == name => qualified.Left,
            AssignmentExpressionSyntax { Parent: InitializerExpressionSyntax initializer } assignment when assignment.Left == name => initializer.Parent as ExpressionSyntax,
            _ => null
        };

    private static bool IsMissing(SymbolInfo symbolInfo) =>
        symbolInfo.CandidateSymbols.IsEmpty || (symbolInfo.CandidateReason == CandidateReason.WrongArity);

    private static bool IsExtendable(ITypeSymbol type)
    {
        for (var current = type; current is not null; current = current.BaseType)
        {
            if (((current.TypeKind == TypeKind.Error) && !String.IsNullOrEmpty(current.Name)) || IsPartial(current))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsPartial(ITypeSymbol type) =>
        type.DeclaringSyntaxReferences.Any(static x => (x.GetSyntax() is TypeDeclarationSyntax declaration) && declaration.Modifiers.Any(SyntaxKind.PartialKeyword));

    private static TypeSyntax ParseTypeName(ITypeSymbol type) =>
        SyntaxFactory.ParseTypeName(type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat));

    public static bool ContainsMissingType(ITypeSymbol type) =>
        type.ContainsType(static x => x.TypeKind == TypeKind.Error);
}
