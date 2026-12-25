namespace BunnyTail.XamlProperty.Shared.Helpers;

using Microsoft.CodeAnalysis;

using SourceGenerateHelper;

internal static class PropertyTypeHelper
{
    public static string? GetTypeOfExpression(ITypeSymbol type, string typeName) =>
        (typeName.IndexOf('?') < 0) && (type.TypeKind != TypeKind.Dynamic) ? null : type.ToTypeOfExpression();

    public static SourceBuilder TypeOf(this SourceBuilder builder, string typeName, string? expression) =>
        expression is null ? builder.Append("typeof(").Append(typeName).Append(")") : builder.Append(expression);
}
