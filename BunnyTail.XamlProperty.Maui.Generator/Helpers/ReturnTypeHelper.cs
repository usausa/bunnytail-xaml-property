namespace BunnyTail.XamlProperty.Generator.Helpers;

using BunnyTail.XamlProperty.Shared.Helpers;

using Microsoft.CodeAnalysis;

using SourceGenerateHelper;

internal static class ReturnTypeHelper
{
    private const string HelperName = "__ReturnType";

    private const string MembersAttribute = "global::System.Diagnostics.CodeAnalysis.DynamicallyAccessedMembers(global::System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)";

    // ------------------------------------------------------------
    // Parser
    // ------------------------------------------------------------

    public static string? GetTypeOfExpression(ITypeSymbol type, string typeName) =>
        (type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable) && (nullable.TypeArguments[0].TypeKind == TypeKind.Error)
            ? $"{HelperName}.Of<{typeName}>()"
            : PropertyTypeHelper.GetTypeOfExpression(type, typeName);

    // ------------------------------------------------------------
    // Generator
    // ------------------------------------------------------------

    public static bool IsHelperRequired(string? expression) =>
        expression?.StartsWith(HelperName, StringComparison.Ordinal) ?? false;

    public static void BuildHelper(SourceBuilder builder)
    {
        builder.NewLine();
        builder.Indent().Append("file static class ").Append(HelperName).NewLine();
        builder.BeginScope();
        builder.Indent().Append("[return: ").Append(MembersAttribute).Append("]").NewLine();
        builder.Indent().Append("public static global::System.Type Of<[").Append(MembersAttribute).Append("] T>() => typeof(T);").NewLine();
        builder.EndScope();
    }
}
