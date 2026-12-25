namespace BunnyTail.XamlProperty.Shared.Models;

using SourceGenerateHelper;

internal interface IPropertyModel
{
    string Namespace { get; }

    string ClassName { get; }

    EquatableArray<ContainingTypeModel> ContainingTypes { get; }

    EquatableArray<UsingInfo> Usings { get; }
}
