namespace BunnyTail.XamlProperty.Generator.Models;

using BunnyTail.XamlProperty.Shared.Models;

using Microsoft.CodeAnalysis;

using SourceGenerateHelper;

internal sealed record PropertyModel(
    // Containing type
    string Namespace,
    string ClassName,
    EquatableArray<ContainingTypeModel> ContainingTypes,
    // Property signature
    Accessibility PropertyAccessibility,
    string Signature,
    string PropertyName,
    bool IsNewField,
    string PropertyType,
    string? TypeOfExpression,
    bool RequireCast,
    // Metadata
    string? DefaultValue,
    string? DefaultBindingMode,
    // Callback
    PropertyChangedModel? PropertyChanged,
    PropertyChangedModel? PropertyChanging,
    CoerceModel? Coerce,
    ValidateModel? Validate,
    // Generation
    EquatableArray<UsingInfo> Usings,
    bool IsFallback) : IPropertyModel;
