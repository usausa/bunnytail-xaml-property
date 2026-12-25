namespace BunnyTail.XamlProperty;

public sealed class DiagnosticTests
{
    // ------------------------------------------------------------
    // Definition (00xx)
    // ------------------------------------------------------------

    [Fact]
    public void Btxp0001StaticPropertyEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty]
                public static partial string? Text { get; set; }
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnostics(source);

        // Assert
        Assert.Contains(diagnostics, static x => x.Id == "BTXP0001");
    }

    [Fact]
    public void Btxp0002NotPartialEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty]
                public string? Text { get; set; }
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnostics(source);

        // Assert
        Assert.Contains(diagnostics, static x => x.Id == "BTXP0002");
    }

    [Fact]
    public void Btxp0003AccessorModifierEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty]
                public partial string? Text { get; private set; }
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnostics(source);

        // Assert
        Assert.Contains(diagnostics, static x => x.Id == "BTXP0003");
    }

    // ------------------------------------------------------------
    // Type (01xx)
    // ------------------------------------------------------------

    [Fact]
    public void Btxp0101ContainingTypeNotPartialEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public class TestElement : BindableObject
            {
                [BindableProperty]
                public partial string? Text { get; set; }
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnostics(source);

        // Assert
        Assert.Contains(diagnostics, static x => x.Id == "BTXP0101");
    }

    [Fact]
    public void Btxp0102GenericTypeEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement<T> : BindableObject
            {
                [BindableProperty]
                public partial string? Text { get; set; }
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnostics(source);

        // Assert
        Assert.Contains(diagnostics, static x => x.Id == "BTXP0102");
    }

    [Fact]
    public void Btxp0103NotBindableObjectEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;

            namespace Test;

            public class OtherBase
            {
            }

            public partial class TestElement : OtherBase
            {
                [BindableProperty]
                public partial string? Text { get; set; }
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnostics(source);

        // Assert
        Assert.Contains(diagnostics, static x => x.Id == "BTXP0103");
    }

    [Fact]
    public void UnknownBaseTypeEmitsNoDiagnostic()
    {
        // Arrange
        // The base type may be declared in another partial declaration that is generated from XAML
        const string source =
            """
            using BunnyTail.XamlProperty;

            namespace Test;

            public partial class TestElement
            {
                [BindableProperty]
                public partial string? Text { get; set; }
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnosticsWithoutVerify(source);

        // Assert
        Assert.DoesNotContain(diagnostics, static x => x.Id == "BTXP0103");
    }

    // ------------------------------------------------------------
    // Attribute argument (02xx)
    // ------------------------------------------------------------

    [Fact]
    public void Btxp0201DefaultValueConflictEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty(DefaultValue = "abc", DefaultValueExpression = "\"abc\"")]
                public partial string? Text { get; set; }
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnostics(source);

        // Assert
        Assert.Contains(diagnostics, static x => x.Id == "BTXP0201");
    }

    [Fact]
    public void Btxp0202InvalidDefaultValueEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty(DefaultValue = new int[] { 1, 2 })]
                public partial int[]? Values { get; set; }
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnostics(source);

        // Assert
        Assert.Contains(diagnostics, static x => x.Id == "BTXP0202");
    }

    [Fact]
    public void Btxp0203InvalidDefaultValueMemberEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                private static readonly int DefaultText = 1;

                [BindableProperty(DefaultValueMember = nameof(DefaultText))]
                public partial string? Text { get; set; }
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnosticsWithoutVerify(source);

        // Assert
        Assert.Contains(diagnostics, static x => x.Id == "BTXP0203");
    }

    [Fact]
    public void Btxp0204InaccessibleBaseCallbackEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public class BaseElement : BindableObject
            {
                private void OnChanged()
                {
                }
            }

            public partial class TestElement : BaseElement
            {
                [BindableProperty(PropertyChanged = "OnChanged")]
                public partial string? Text { get; set; }
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnostics(source);

        // Assert
        Assert.Contains(diagnostics, static x => x.Id == "BTXP0204");
    }

    [Fact]
    public void Btxp0204CallbackNotFoundEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty(PropertyChanged = "OnTextChanged")]
                public partial string? Text { get; set; }
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnostics(source);

        // Assert
        Assert.Contains(diagnostics, static x => x.Id == "BTXP0204");
    }

    [Fact]
    public void Btxp0205InvalidCallbackSignatureEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty(PropertyChanged = nameof(OnTextChanged))]
                public partial string? Text { get; set; }

                private void OnTextChanged(int value)
                {
                }
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnostics(source);

        // Assert
        Assert.Contains(diagnostics, static x => x.Id == "BTXP0205");
    }

    [Fact]
    public void Btxp0205InvalidCoerceSignatureEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty(Coerce = nameof(CoerceText))]
                public partial string? Text { get; set; }

                private void CoerceText(string? value)
                {
                }
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnostics(source);

        // Assert
        Assert.Contains(diagnostics, static x => x.Id == "BTXP0205");
    }

    [Fact]
    public void Btxp0204AttachedCallbackNotFoundEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public static partial class Attached
            {
                [AttachedProperty(PropertyChanging = "OnLevelChanging", Coerce = "CoerceLevel", Validate = "ValidateLevel")]
                public static partial double GetLevel(BindableObject obj);
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnostics(source);

        // Assert
        Assert.Equal(["BTXP0204", "BTXP0204", "BTXP0204"], diagnostics.Select(static x => x.Id));
    }

    [Fact]
    public void Btxp0205AttachedInstanceCallbackEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class Host
            {
                [AttachedProperty(PropertyChanging = nameof(OnLevelChanging), Coerce = nameof(CoerceLevel), Validate = nameof(ValidateLevel))]
                public static partial double GetLevel(BindableObject obj);

                private void OnLevelChanging(double oldValue, double newValue)
                {
                }

                private double CoerceLevel(double value) => value;

                private bool ValidateLevel(double value) => true;
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnostics(source);

        // Assert
        Assert.Equal(["BTXP0205", "BTXP0205", "BTXP0205"], diagnostics.Select(static x => x.Id));
    }

    [Fact]
    public void Btxp0205AttachedInvalidCallbackSignatureEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public static partial class Attached
            {
                [AttachedProperty(PropertyChanging = nameof(OnLevelChanging), Coerce = nameof(CoerceLevel), Validate = nameof(ValidateLevel))]
                public static partial double GetLevel(BindableObject obj);

                [AttachedProperty(Coerce = nameof(CoerceCount))]
                public static partial double GetCount(BindableObject obj);

                private static void OnLevelChanging(BindableObject bindable, double oldValue, double newValue)
                {
                }

                private static int CoerceLevel(int value) => value;

                private static bool ValidateLevel(int value) => true;

                private static object CoerceCount<T>(BindableObject bindable, object value) => value;
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnostics(source);

        // Assert
        Assert.Equal(["BTXP0205", "BTXP0205", "BTXP0205", "BTXP0205"], diagnostics.Select(static x => x.Id));
    }

    [Fact]
    public void Btxp0205AttachedAmbiguousCallbackEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public static partial class Attached
            {
                [AttachedProperty(Coerce = nameof(CoerceLevel), Validate = nameof(ValidateLevel))]
                public static partial double GetLevel(BindableObject obj);

                private static object CoerceLevel(BindableObject bindable, object value) => value;

                private static double CoerceLevel(double value) => value;

                private static bool ValidateLevel(BindableObject bindable, object value) => true;

                private static bool ValidateLevel(double value) => true;
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnostics(source);

        // Assert
        Assert.Equal(["BTXP0205", "BTXP0205"], diagnostics.Select(static x => x.Id));
    }

    // ------------------------------------------------------------
    // Valid
    // ------------------------------------------------------------

    [Fact]
    public void ValidDefinitionEmitsNoDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty(DefaultValue = 0d, DefaultBindingMode = BindingMode.TwoWay, PropertyChanged = nameof(OnScaleChanged), Coerce = nameof(CoerceScale), Validate = nameof(ValidateScale))]
                public partial double Scale { get; set; }

                private void OnScaleChanged(double oldValue, double newValue)
                {
                }

                private double CoerceScale(double value) => value;

                private bool ValidateScale(double value) => true;
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnostics(source);

        // Assert
        Assert.Empty(diagnostics);
    }
}
