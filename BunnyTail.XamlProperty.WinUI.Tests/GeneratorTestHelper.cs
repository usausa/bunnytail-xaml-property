namespace BunnyTail.XamlProperty;

using System.Collections.Generic;

using BunnyTail.XamlProperty.Generator;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using SourceGenerateHelper.Testing;

internal static class GeneratorTestHelper
{
    private static GeneratorTestRunner Runner => GeneratorTestRunner
        .For<DependencyPropertyGenerator>()
        .WithReference(typeof(Microsoft.UI.Xaml.DependencyObject).Assembly)
        .WithReference(typeof(WinRT.IWinRTObject).Assembly)
        .WithReference(typeof(Windows.Foundation.Point).Assembly)
        .Add(new AttachedPropertyGenerator())
        .WithDiagnosticPrefix("BTXP")
        .VerifyCompiles();

    public static IReadOnlyList<Diagnostic> GetDiagnostics(string source) => Runner.GetDiagnostics(source);

    public static IReadOnlyList<Diagnostic> GetDiagnosticsAll(string source) => Runner.GetDiagnosticsAll(source);

    // Used when the generated code can not compile by design, such as a type with no known base type
    public static IReadOnlyList<Diagnostic> GetDiagnosticsWithoutVerify(string source) =>
        Runner.VerifyCompiles(false).GetDiagnostics(source);

    public static string GetGeneratedSource(string source) => Runner.Run(source).AllGeneratedText;

    public static string GetGeneratedSource(string source, string generatedSource) =>
        Runner.WithGeneratedSource(generatedSource).Run(source).AllGeneratedText;

    public static IReadOnlyList<string> GetGeneratedFileNames(string source) => [.. Runner.Run(source).GeneratedSources.Keys];

    public static IReadOnlyList<string> GetProblemIds(string source) =>
        [.. Runner.VerifyCompiles(false).GetProblems(source).Select(static x => x.Id)];

    public static IReadOnlyList<string> GetProblemIds(string source, string generatedSource) =>
        [.. Runner.WithGeneratedSource(generatedSource).VerifyCompiles(false).GetProblems(source).Select(static x => x.Id)];

    public static IReadOnlyList<string> GetProblemIdsWithCSharp13(string source) =>
        [.. Runner.WithLanguageVersion(LanguageVersion.CSharp13).VerifyCompiles(false).GetProblems(source).Select(static x => x.Id)];

    public static IReadOnlyList<string> GetProblemIdsWithoutImplementationOutput(string source)
    {
        var compilation = Runner.VerifyCompiles(false).WithDisabledOutputs(IncrementalGeneratorOutputKind.Implementation).Run(source).OutputCompilation;
        return [.. compilation.GetDiagnostics().Where(static x => (x.Severity >= DiagnosticSeverity.Warning) && x.Location.IsInSource).Select(static x => x.Id)];
    }

    public static IncrementalRunResult RunIncremental(string source, string addedSource) =>
        Runner.WithTracking().RunIncremental(source, addedSource);

    public static IncrementalRunResult RunIncrementalEdit(string source, string editedSource) =>
        Runner.WithTracking().RunIncrementalEdit(source, editedSource);
}
