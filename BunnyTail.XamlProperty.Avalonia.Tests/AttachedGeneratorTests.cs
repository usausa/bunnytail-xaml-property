namespace BunnyTail.XamlProperty;

using Microsoft.CodeAnalysis;

public sealed class AttachedGeneratorTests
{
    private const string Source =
        """
        using BunnyTail.XamlProperty;
        using Avalonia;

        namespace Test;

        public static partial class Focus
        {
            [AttachedProperty(DefaultValue = false)]
            public static partial bool GetSuppress(AvaloniaObject obj);

            public static partial void SetSuppress(AvaloniaObject obj, bool value);
        }
        """;

    // ------------------------------------------------------------
    // Basic
    // ------------------------------------------------------------

    [Fact]
    public void AccessorGeneratesFieldAndImplementation()
    {
        // Arrange & Act
        var generated = GeneratorTestHelper.GetGeneratedSource(Source);

        // Assert
        Assert.Contains("public static readonly global::Avalonia.AttachedProperty<bool> SuppressProperty = global::Avalonia.AvaloniaProperty.RegisterAttached<global::Avalonia.AvaloniaObject, bool>(", generated, StringComparison.Ordinal);
        Assert.Contains("\"Suppress\"", generated, StringComparison.Ordinal);
        Assert.Contains("static partial class Focus", generated, StringComparison.Ordinal);
        Assert.Contains("public static partial bool GetSuppress(global::Avalonia.AvaloniaObject obj) => obj.GetValue(SuppressProperty);", generated, StringComparison.Ordinal);
        Assert.Contains("public static partial void SetSuppress(global::Avalonia.AvaloniaObject obj, bool value) => obj.SetValue(SuppressProperty, value);", generated, StringComparison.Ordinal);
    }

    [Fact]
    public void AccessorProducesNoCompilationError()
    {
        // Arrange & Act
        var diagnostics = GeneratorTestHelper.GetDiagnosticsAll(Source);

        // Assert
        Assert.DoesNotContain(diagnostics, static x => x.Severity == DiagnosticSeverity.Error);
    }

    [Fact]
    public void NestedInRecordGeneratesRecordContainingType()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial record Outer
            {
                public static partial class Focus
                {
                    [AttachedProperty(DefaultValue = false)]
                    public static partial bool GetSuppress(AvaloniaObject obj);

                    public static partial void SetSuppress(AvaloniaObject obj, bool value);
                }
            }
            """;

        // Act
        var generated = GeneratorTestHelper.GetGeneratedSource(source);

        // Assert
        Assert.Contains("partial record Outer", generated, StringComparison.Ordinal);
    }

    [Fact]
    public void GetterOnlyIsSupported()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public static partial class Focus
            {
                [AttachedProperty]
                public static partial bool GetSuppress(AvaloniaObject obj);
            }
            """;

        // Act
        var generated = GeneratorTestHelper.GetGeneratedSource(source);

        // Assert
        Assert.Contains("GetSuppress", generated, StringComparison.Ordinal);
        Assert.DoesNotContain("SetSuppress", generated, StringComparison.Ordinal);
    }

    // ------------------------------------------------------------
    // Metadata
    // ------------------------------------------------------------

    [Fact]
    public void CoerceCallbackIsApplied()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public static partial class Focus
            {
                [AttachedProperty(Coerce = nameof(CoerceLevel))]
                public static partial double GetLevel(AvaloniaObject obj);

                private static double CoerceLevel(double value) => value;
            }
            """;

        // Act
        var generated = GeneratorTestHelper.GetGeneratedSource(source);

        // Assert
        Assert.Contains("coerce: static (__o, __value) => CoerceLevel(__value!)!);", generated, StringComparison.Ordinal);
    }

    [Fact]
    public void FrameworkCoerceCallbackIsMethodGroup()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public static partial class Focus
            {
                [AttachedProperty(Coerce = nameof(CoerceLevel))]
                public static partial double GetLevel(AvaloniaObject obj);

                private static double CoerceLevel(AvaloniaObject o, double value) => value;
            }
            """;

        // Act
        var generated = GeneratorTestHelper.GetGeneratedSource(source);

        // Assert
        Assert.Contains("coerce: CoerceLevel);", generated, StringComparison.Ordinal);
    }

    [Fact]
    public void ValidateCallbackIsApplied()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public static partial class Focus
            {
                [AttachedProperty(Validate = nameof(ValidateLevel))]
                public static partial double GetLevel(AvaloniaObject obj);

                private static bool ValidateLevel(double value) => true;
            }
            """;

        // Act
        var generated = GeneratorTestHelper.GetGeneratedSource(source);

        // Assert
        Assert.Contains("validate: static __value => ValidateLevel(__value!));", generated, StringComparison.Ordinal);
    }

    [Fact]
    public void AllOptionsCompileWithoutWarning()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public static partial class Focus
            {
                [AttachedProperty(DefaultValue = 0d, DefaultBindingMode = global::Avalonia.Data.BindingMode.TwoWay, Inherits = true, Coerce = nameof(CoerceLevel), Validate = nameof(ValidateLevel))]
                public static partial double GetLevel(AvaloniaObject obj);

                public static partial void SetLevel(AvaloniaObject obj, double value);

                private static double CoerceLevel(double value) => value;

                private static bool ValidateLevel(double value) => true;
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    // ------------------------------------------------------------
    // Diagnostics
    // ------------------------------------------------------------

    [Fact]
    public void Btxp0004InvalidAccessorEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public static partial class Focus
            {
                [AttachedProperty]
                public static partial void GetSuppress(AvaloniaObject obj);
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnostics(source);

        // Assert
        Assert.Contains(diagnostics, static x => x.Id == "BTXP0004");
    }

    [Fact]
    public void Btxp0104InvalidTargetTypeEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;

            namespace Test;

            public static partial class Focus
            {
                [AttachedProperty]
                public static partial bool GetSuppress(string obj);
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnosticsWithoutVerify(source);

        // Assert
        Assert.Contains(diagnostics, static x => x.Id == "BTXP0104");
    }
}
