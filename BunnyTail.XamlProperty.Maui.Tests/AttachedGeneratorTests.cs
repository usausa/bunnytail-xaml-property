namespace BunnyTail.XamlProperty;

using Microsoft.CodeAnalysis;

public sealed class AttachedGeneratorTests
{
    private const string Source =
        """
        using BunnyTail.XamlProperty;
        using Microsoft.Maui.Controls;

        namespace Test;

        public static partial class Focus
        {
            [AttachedProperty(DefaultValue = false)]
            public static partial bool GetSuppress(BindableObject obj);

            public static partial void SetSuppress(BindableObject obj, bool value);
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
        Assert.Contains("public static readonly global::Microsoft.Maui.Controls.BindableProperty SuppressProperty = global::Microsoft.Maui.Controls.BindableProperty.CreateAttached(", generated, StringComparison.Ordinal);
        Assert.Contains("\"Suppress\"", generated, StringComparison.Ordinal);
        Assert.Contains("static partial class Focus", generated, StringComparison.Ordinal);
        Assert.Contains("public static partial bool GetSuppress(global::Microsoft.Maui.Controls.BindableObject obj) => (bool)obj.GetValue(SuppressProperty);", generated, StringComparison.Ordinal);
        Assert.Contains("public static partial void SetSuppress(global::Microsoft.Maui.Controls.BindableObject obj, bool value) => obj.SetValue(SuppressProperty, value);", generated, StringComparison.Ordinal);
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial record Outer
            {
                public static partial class Focus
                {
                    [AttachedProperty(DefaultValue = false)]
                    public static partial bool GetSuppress(BindableObject obj);

                    public static partial void SetSuppress(BindableObject obj, bool value);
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public static partial class Focus
            {
                [AttachedProperty]
                public static partial bool GetSuppress(BindableObject obj);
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
    public void PropertyChangingCallbackIsApplied()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public static partial class Focus
            {
                [AttachedProperty(PropertyChanging = nameof(OnLevelChanging))]
                public static partial double GetLevel(BindableObject obj);

                private static void OnLevelChanging(BindableObject bindable, object oldValue, object newValue)
                {
                }
            }
            """;

        // Act
        var generated = GeneratorTestHelper.GetGeneratedSource(source);

        // Assert
        Assert.Contains("propertyChanging: OnLevelChanging);", generated, StringComparison.Ordinal);
    }

    [Fact]
    public void CoerceCallbackIsApplied()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public static partial class Focus
            {
                [AttachedProperty(Coerce = nameof(CoerceLevel))]
                public static partial double GetLevel(BindableObject obj);

                private static double CoerceLevel(double value) => value;
            }
            """;

        // Act
        var generated = GeneratorTestHelper.GetGeneratedSource(source);

        // Assert
        Assert.Contains("coerceValue: static (__bindable, __value) => CoerceLevel((double)__value));", generated, StringComparison.Ordinal);
    }

    [Fact]
    public void FrameworkCoerceCallbackIsMethodGroup()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public static partial class Focus
            {
                [AttachedProperty(Coerce = nameof(CoerceLevel))]
                public static partial double GetLevel(BindableObject obj);

                private static object CoerceLevel(BindableObject bindable, object value) => value;
            }
            """;

        // Act
        var generated = GeneratorTestHelper.GetGeneratedSource(source);

        // Assert
        Assert.Contains("coerceValue: CoerceLevel);", generated, StringComparison.Ordinal);
    }

    [Fact]
    public void ValidateCallbackIsApplied()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public static partial class Focus
            {
                [AttachedProperty(Validate = nameof(ValidateLevel))]
                public static partial double GetLevel(BindableObject obj);

                private static bool ValidateLevel(double value) => true;
            }
            """;

        // Act
        var generated = GeneratorTestHelper.GetGeneratedSource(source);

        // Assert
        Assert.Contains("validateValue: static (__bindable, __value) => ValidateLevel((double)__value));", generated, StringComparison.Ordinal);
    }

    [Fact]
    public void FrameworkValidateCallbackIsMethodGroup()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public static partial class Focus
            {
                [AttachedProperty(Validate = nameof(ValidateLevel))]
                public static partial double GetLevel(BindableObject obj);

                private static bool ValidateLevel(BindableObject bindable, object value) => true;
            }
            """;

        // Act
        var generated = GeneratorTestHelper.GetGeneratedSource(source);

        // Assert
        Assert.Contains("validateValue: ValidateLevel);", generated, StringComparison.Ordinal);
    }

    [Fact]
    public void AllOptionsCompileWithoutWarning()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public static partial class Focus
            {
                [AttachedProperty(DefaultValue = 0d, DefaultBindingMode = BindingMode.TwoWay, PropertyChanged = nameof(OnLevelChanged), PropertyChanging = nameof(OnLevelChanging), Coerce = nameof(CoerceLevel), Validate = nameof(ValidateLevel))]
                public static partial double GetLevel(BindableObject obj);

                public static partial void SetLevel(BindableObject obj, double value);

                private static void OnLevelChanged(BindableObject bindable, object oldValue, object newValue)
                {
                }

                private static void OnLevelChanging(BindableObject bindable, object oldValue, object newValue)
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public static partial class Focus
            {
                [AttachedProperty]
                public static partial void GetSuppress(BindableObject obj);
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
