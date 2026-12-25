namespace BunnyTail.XamlProperty.Shared.Models;

using SourceGenerateHelper;

internal sealed record TypeModel<T>(
    string Namespace,
    string ClassName,
    EquatableArray<ContainingTypeModel> ContainingTypes,
    string HintName,
    EquatableArray<T> Properties)
    where T : IEquatable<T>, IPropertyModel;
