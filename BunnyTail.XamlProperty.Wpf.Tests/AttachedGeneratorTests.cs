namespace BunnyTail.XamlProperty;

using Microsoft.CodeAnalysis;

public sealed class AttachedGeneratorTests
{
    private const string Source =
        """
        using BunnyTail.XamlProperty;
        using System.Windows;

        namespace Test;

        public static partial class Focus
        {
            [AttachedProperty(DefaultValue = false)]
            public static partial bool GetSuppress(DependencyObject obj);

            public static partial void SetSuppress(DependencyObject obj, bool value);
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
        Assert.Contains("public static readonly global::System.Windows.DependencyProperty SuppressProperty = global::System.Windows.DependencyProperty.RegisterAttached(", generated, StringComparison.Ordinal);
        Assert.Contains("\"Suppress\"", generated, StringComparison.Ordinal);
        Assert.Contains("typeof(bool)", generated, StringComparison.Ordinal);
        Assert.Contains("typeof(Focus)", generated, StringComparison.Ordinal);
        Assert.Contains("static partial class Focus", generated, StringComparison.Ordinal);
        Assert.Contains("public static partial bool GetSuppress(global::System.Windows.DependencyObject obj) => (bool)obj.GetValue(SuppressProperty);", generated, StringComparison.Ordinal);
        Assert.Contains("public static partial void SetSuppress(global::System.Windows.DependencyObject obj, bool value) => obj.SetValue(SuppressProperty, value);", generated, StringComparison.Ordinal);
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
            using System.Windows;

            namespace Test;

            public partial record Outer
            {
                public static partial class Focus
                {
                    [AttachedProperty(DefaultValue = false)]
                    public static partial bool GetSuppress(DependencyObject obj);

                    public static partial void SetSuppress(DependencyObject obj, bool value);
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
            using System.Windows;

            namespace Test;

            public static partial class Focus
            {
                [AttachedProperty]
                public static partial bool GetSuppress(DependencyObject obj);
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
    public void OptionsAndCallbackAreApplied()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using System.Windows;

            namespace Test;

            public static partial class Focus
            {
                [AttachedProperty(DefaultValue = 1d, Options = FrameworkPropertyMetadataOptions.AffectsRender, PropertyChanged = nameof(OnSuppressChanged))]
                public static partial double GetSuppress(DependencyObject obj);

                public static partial void SetSuppress(DependencyObject obj, double value);

                private static void OnSuppressChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
                {
                }
            }
            """;

        // Act
        var generated = GeneratorTestHelper.GetGeneratedSource(source);

        // Assert
        Assert.Contains("new global::System.Windows.FrameworkPropertyMetadata(", generated, StringComparison.Ordinal);
        Assert.Contains("global::System.Windows.FrameworkPropertyMetadataOptions.AffectsRender", generated, StringComparison.Ordinal);
        Assert.Contains("OnSuppressChanged", generated, StringComparison.Ordinal);
    }

    [Fact]
    public void CoerceCallbackIsApplied()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using System.Windows;

            namespace Test;

            public static partial class Focus
            {
                [AttachedProperty(Coerce = nameof(CoerceLevel))]
                public static partial double GetLevel(DependencyObject obj);

                private static double CoerceLevel(double value) => value;
            }
            """;

        // Act
        var generated = GeneratorTestHelper.GetGeneratedSource(source);

        // Assert
        Assert.Contains("new global::System.Windows.PropertyMetadata(", generated, StringComparison.Ordinal);
        Assert.Contains("            default(double),", generated, StringComparison.Ordinal);
        Assert.Contains("            null,", generated, StringComparison.Ordinal);
        Assert.Contains("static (__d, __baseValue) => CoerceLevel((double)__baseValue)));", generated, StringComparison.Ordinal);
    }

    [Fact]
    public void FrameworkCoerceCallbackIsMethodGroup()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using System.Windows;

            namespace Test;

            public static partial class Focus
            {
                [AttachedProperty(Coerce = nameof(CoerceLevel))]
                public static partial double GetLevel(DependencyObject obj);

                private static object CoerceLevel(DependencyObject d, object baseValue) => baseValue;
            }
            """;

        // Act
        var generated = GeneratorTestHelper.GetGeneratedSource(source);

        // Assert
        Assert.Contains("            CoerceLevel));", generated, StringComparison.Ordinal);
        Assert.DoesNotContain("static (__d, __baseValue)", generated, StringComparison.Ordinal);
    }

    [Fact]
    public void PropertyChangedAndCoerceCallbacksAreApplied()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using System.Windows;

            namespace Test;

            public static partial class Focus
            {
                [AttachedProperty(PropertyChanged = nameof(OnLevelChanged), Coerce = nameof(CoerceLevel))]
                public static partial double GetLevel(DependencyObject obj);

                private static void OnLevelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
                {
                }

                private static double CoerceLevel(double value) => value;
            }
            """;

        // Act
        var generated = GeneratorTestHelper.GetGeneratedSource(source);

        // Assert
        Assert.Contains("            default(double),", generated, StringComparison.Ordinal);
        Assert.Contains("            OnLevelChanged,", generated, StringComparison.Ordinal);
        Assert.Contains("static (__d, __baseValue) => CoerceLevel((double)__baseValue)));", generated, StringComparison.Ordinal);
    }

    [Fact]
    public void ValidateCallbackIsApplied()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using System.Windows;

            namespace Test;

            public static partial class Focus
            {
                [AttachedProperty(Validate = nameof(ValidateLevel))]
                public static partial double GetLevel(DependencyObject obj);

                private static bool ValidateLevel(double value) => true;
            }
            """;

        // Act
        var generated = GeneratorTestHelper.GetGeneratedSource(source);

        // Assert
        Assert.Contains("        null,", generated, StringComparison.Ordinal);
        Assert.Contains("static __value => ValidateLevel((double)__value));", generated, StringComparison.Ordinal);
        Assert.DoesNotContain("PropertyMetadata(", generated, StringComparison.Ordinal);
    }

    [Fact]
    public void FrameworkValidateCallbackIsMethodGroup()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using System.Windows;

            namespace Test;

            public static partial class Focus
            {
                [AttachedProperty(Validate = nameof(ValidateLevel))]
                public static partial double GetLevel(DependencyObject obj);

                private static bool ValidateLevel(object value) => true;
            }
            """;

        // Act
        var generated = GeneratorTestHelper.GetGeneratedSource(source);

        // Assert
        Assert.Contains("        ValidateLevel);", generated, StringComparison.Ordinal);
        Assert.DoesNotContain("static __value =>", generated, StringComparison.Ordinal);
    }

    [Fact]
    public void AllOptionsCompileWithoutWarning()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using System.Windows;

            namespace Test;

            public static partial class Focus
            {
                [AttachedProperty(DefaultValue = 0d, Options = FrameworkPropertyMetadataOptions.AffectsMeasure, PropertyChanged = nameof(OnLevelChanged), Coerce = nameof(CoerceLevel), Validate = nameof(ValidateLevel))]
                public static partial double GetLevel(DependencyObject obj);

                public static partial void SetLevel(DependencyObject obj, double value);

                private static void OnLevelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
                {
                }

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
            using System.Windows;

            namespace Test;

            public static partial class Focus
            {
                [AttachedProperty]
                public static partial void GetSuppress(DependencyObject obj);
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
