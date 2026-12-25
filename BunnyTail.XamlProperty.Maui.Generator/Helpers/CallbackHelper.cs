namespace BunnyTail.XamlProperty.Generator.Helpers;

using BunnyTail.XamlProperty.Generator.Models;

using Microsoft.CodeAnalysis;

using SourceGenerateHelper;

internal static class CallbackHelper
{
    private const string BindableObjectTypeName = "Microsoft.Maui.Controls.BindableObject";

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

            if (method.IsGenericMethod || (!method.IsStatic && !allowInstance))
            {
                continue;
            }

            if (method.IsStatic &&
                (method.Parameters.Length == 2) &&
                (method.ReturnType.SpecialType == SpecialType.System_Object) &&
                method.Parameters[0].Type.HasFullyQualifiedMetadataName(BindableObjectTypeName) &&
                (method.Parameters[1].Type.SpecialType == SpecialType.System_Object))
            {
                candidates.Add(new CoerceModel(identifier, true, true, string.Empty));
                continue;
            }

            if ((method.Parameters.Length != 1) ||
                !compilation.HasIdentityConversion(method.Parameters[0].Type, valueType) ||
                !compilation.HasIdentityConversion(method.ReturnType, valueType))
            {
                continue;
            }

            candidates.Add(new CoerceModel(identifier, false, method.IsStatic, method.Parameters[0].Type.ToDisplayString(SymbolDisplayFormats.FullyQualifiedNullable)));
        }

        if (candidates.Count == 1)
        {
            return (candidates[0], null);
        }

        return found
            ? (null, new DiagnosticInfo(Diagnostics.InvalidCallbackMethod, location, attributeLabel, methodName))
            : (null, new DiagnosticInfo(Diagnostics.CallbackMethodNotFound, location, attributeLabel, methodName));
    }

    public static (ValidateModel? Model, DiagnosticInfo? Error) ResolveValidate(SemanticModel semanticModel, int position, INamedTypeSymbol containingType, string methodName, ITypeSymbol valueType, bool allowInstance, string attributeLabel, Location location)
    {
        var compilation = semanticModel.Compilation;
        var identifier = CSharpIdentifier.Escape(methodName);
        var found = false;
        var candidates = new List<ValidateModel>();
        foreach (var method in EnumerateMethods(semanticModel, position, containingType, methodName))
        {
            found = true;

            if (method.IsGenericMethod || (!method.IsStatic && !allowInstance) ||
                (method.ReturnType.SpecialType != SpecialType.System_Boolean))
            {
                continue;
            }

            if (method.IsStatic &&
                (method.Parameters.Length == 2) &&
                method.Parameters[0].Type.HasFullyQualifiedMetadataName(BindableObjectTypeName) &&
                (method.Parameters[1].Type.SpecialType == SpecialType.System_Object))
            {
                candidates.Add(new ValidateModel(identifier, true, true, string.Empty));
                continue;
            }

            if ((method.Parameters.Length != 1) ||
                !compilation.HasIdentityConversion(method.Parameters[0].Type, valueType))
            {
                continue;
            }

            candidates.Add(new ValidateModel(identifier, false, method.IsStatic, method.Parameters[0].Type.ToDisplayString(SymbolDisplayFormats.FullyQualifiedNullable)));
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

        return coerce.IsStatic
            ? $"static (__bindable, __value) => {coerce.MethodName}(({coerce.ParameterType})__value)"
            : $"static (__bindable, __value) => (({className})__bindable).{coerce.MethodName}(({coerce.ParameterType})__value)";
    }

    public static string MakeValidateCallback(string className, ValidateModel validate)
    {
        if (validate.IsMethodGroup)
        {
            return validate.MethodName;
        }

        return validate.IsStatic
            ? $"static (__bindable, __value) => {validate.MethodName}(({validate.ParameterType})__value)"
            : $"static (__bindable, __value) => (({className})__bindable).{validate.MethodName}(({validate.ParameterType})__value)";
    }
}
