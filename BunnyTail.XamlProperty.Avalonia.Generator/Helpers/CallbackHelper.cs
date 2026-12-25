namespace BunnyTail.XamlProperty.Generator.Helpers;

using BunnyTail.XamlProperty.Generator.Models;

using Microsoft.CodeAnalysis;

using SourceGenerateHelper;

internal static class CallbackHelper
{
    private const string AvaloniaObjectTypeName = "Avalonia.AvaloniaObject";

    // ------------------------------------------------------------
    // Parser
    // ------------------------------------------------------------

    public static (CoerceModel? Model, DiagnosticInfo? Error) ResolveCoerce(SemanticModel semanticModel, int position, INamedTypeSymbol containingType, string methodName, ITypeSymbol valueType, bool allowInstance, string attributeLabel, Location location)
    {
        var compilation = semanticModel.Compilation;
        var identifier = CSharpIdentifier.Escape(methodName);
        var found = false;
        var candidates = new List<CoerceModel>();
        foreach (var method in EnumerateMethods(semanticModel, position, containingType, methodName))
        {
            found = true;

            if (method.IsGenericMethod || (!method.IsStatic && !allowInstance) ||
                !compilation.HasIdentityConversion(method.ReturnType, valueType))
            {
                continue;
            }

            if (method.IsStatic &&
                (method.Parameters.Length == 2) &&
                method.Parameters[0].Type.HasFullyQualifiedMetadataName(AvaloniaObjectTypeName) &&
                compilation.HasIdentityConversion(method.Parameters[1].Type, valueType))
            {
                var isExact = SymbolEqualityComparer.IncludeNullability.Equals(method.Parameters[1].Type, valueType) &&
                              SymbolEqualityComparer.IncludeNullability.Equals(method.ReturnType, valueType);
                candidates.Add(new CoerceModel(identifier, isExact, true, true));
                continue;
            }

            if ((method.Parameters.Length != 1) ||
                !compilation.HasIdentityConversion(method.Parameters[0].Type, valueType))
            {
                continue;
            }

            candidates.Add(new CoerceModel(identifier, false, method.IsStatic, false));
        }

        if (candidates.Count == 1)
        {
            return (candidates[0], null);
        }

        return found
            ? (null, new DiagnosticInfo(Diagnostics.InvalidCallbackMethod, location, attributeLabel, methodName))
            : (null, new DiagnosticInfo(Diagnostics.CallbackMethodNotFound, location, attributeLabel, methodName));
    }

    public static (ValidateModel? Model, DiagnosticInfo? Error) ResolveValidate(SemanticModel semanticModel, int position, INamedTypeSymbol containingType, string methodName, ITypeSymbol valueType, string attributeLabel, Location location)
    {
        var compilation = semanticModel.Compilation;
        var identifier = CSharpIdentifier.Escape(methodName);
        var found = false;
        var candidates = new List<ValidateModel>();
        foreach (var method in EnumerateMethods(semanticModel, position, containingType, methodName))
        {
            found = true;

            // Avalonia validate is Func<TValue, bool> and does not receive the instance
            if (!method.IsStatic || method.IsGenericMethod ||
                (method.Parameters.Length != 1) ||
                !compilation.HasIdentityConversion(method.Parameters[0].Type, valueType) ||
                (method.ReturnType.SpecialType != SpecialType.System_Boolean))
            {
                continue;
            }

            candidates.Add(new ValidateModel(identifier));
        }

        if (candidates.Count == 1)
        {
            return (candidates[0], null);
        }

        return found
            ? (null, new DiagnosticInfo(Diagnostics.InvalidCallbackMethod, location, attributeLabel, methodName))
            : (null, new DiagnosticInfo(Diagnostics.CallbackMethodNotFound, location, attributeLabel, methodName));
    }

    public static IEnumerable<IMethodSymbol> EnumerateMethods(SemanticModel semanticModel, int position, INamedTypeSymbol containingType, string methodName) =>
        semanticModel.LookupSymbols(position, containingType, methodName).OfType<IMethodSymbol>();

    // ------------------------------------------------------------
    // Generator
    // ------------------------------------------------------------

    public static string MakeCoerceCallback(string className, CoerceModel coerce)
    {
        if (coerce.IsMethodGroup)
        {
            return coerce.MethodName;
        }

        if (coerce.TakesObject)
        {
            return $"static (__o, __value) => {coerce.MethodName}(__o, __value!)!";
        }

        return coerce.IsStatic
            ? $"static (__o, __value) => {coerce.MethodName}(__value!)!"
            : $"static (__o, __value) => (({className})__o).{coerce.MethodName}(__value!)!";
    }
}
