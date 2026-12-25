namespace BunnyTail.XamlProperty;

using SourceGenerateHelper.Testing;

public sealed class PipelineCacheTests
{
    private const string Source =
        """
        using BunnyTail.XamlProperty;
        using Microsoft.Maui.Controls;

        namespace Test;

        public partial class TestElement : BindableObject
        {
            [BindableProperty]
            public partial string? Text { get; set; }
        }
        """;

    private const string UnrelatedSource =
        """

        internal sealed class Unrelated;
        """;

    private const string AddedTargetSource =
        """
        using BunnyTail.XamlProperty;
        using Microsoft.Maui.Controls;

        namespace Test;

        public partial class AddedElement : BindableObject
        {
            [BindableProperty]
            public partial string? Text { get; set; }
        }
        """;

    private const string BaseCallbackSource =
        """
        using BunnyTail.XamlProperty;
        using Microsoft.Maui.Controls;

        namespace Test;

        public class BaseElement : BindableObject
        {
            protected void OnChanged()
            {
            }
        }

        public partial class DerivedElement : BaseElement
        {
            [BindableProperty(PropertyChanged = nameof(OnChanged))]
            public partial string? Text { get; set; }
        }
        """;

    private const string DiagnosticSource =
        """
        using BunnyTail.XamlProperty;
        using Microsoft.Maui.Controls;

        namespace Test;

        public partial class TestElement : BindableObject
        {
            [BindableProperty(PropertyChanged = "Missing")]
            public partial string? Text { get; set; }
        }
        """;

    private const string AttachedSource =
        """
        using BunnyTail.XamlProperty;
        using Microsoft.Maui.Controls;

        namespace Test;

        public static partial class Attached
        {
            [AttachedProperty(Coerce = nameof(CoerceLevel), Validate = nameof(ValidateLevel))]
            public static partial double GetLevel(BindableObject obj);

            private static double CoerceLevel(double value) => value;

            private static bool ValidateLevel(double value) => true;
        }
        """;

    private const string AddedAttachedSource =
        """
        using BunnyTail.XamlProperty;
        using Microsoft.Maui.Controls;

        namespace Test;

        public static partial class AddedAttached
        {
            [AttachedProperty]
            public static partial double GetLevel(BindableObject obj);
        }
        """;

    private const string AttachedDiagnosticSource =
        """
        using BunnyTail.XamlProperty;
        using Microsoft.Maui.Controls;

        namespace Test;

        public static partial class Attached
        {
            [AttachedProperty(DefaultValueMember = "Missing")]
            public static partial double GetLevel(BindableObject obj);
        }
        """;

    // ------------------------------------------------------------
    // Cache
    // ------------------------------------------------------------

    [Fact]
    public void UnrelatedEditKeepsModelCached()
    {
        // Arrange & Act
        var result = GeneratorTestHelper.RunIncrementalEdit(Source, "\n" + Source + UnrelatedSource);

        // Assert
        Assert.Equal(result.FirstGeneratedText, result.SecondGeneratedText);
        Assert.NotEmpty(result.OutputReasons);
        Assert.DoesNotContain(result.OutputReasons, static x => x.IsChanged());
    }

    [Fact]
    public void EditAboveDiagnosticKeepsCodeCached()
    {
        // Arrange & Act
        var result = GeneratorTestHelper.RunIncrementalEdit(DiagnosticSource, "\n" + DiagnosticSource);

        // Assert
        Assert.Equal(result.FirstGeneratedText, result.SecondGeneratedText);
        Assert.Single(result.OutputReasons, static x => x.IsChanged());
        Assert.Contains(result.OutputReasons, static x => !x.IsChanged());
    }

    [Fact]
    public void TargetEditRebuildsModel()
    {
        // Arrange & Act
        var result = GeneratorTestHelper.RunIncremental(Source, AddedTargetSource);

        // Assert
        Assert.Contains(result.OutputReasons, static x => x.IsChanged());
    }

    [Fact]
    public void UnrelatedEditKeepsBaseCallbackModelCached()
    {
        // Arrange & Act
        var result = GeneratorTestHelper.RunIncrementalEdit(BaseCallbackSource, "\n" + BaseCallbackSource + UnrelatedSource);

        // Assert
        Assert.Equal(result.FirstGeneratedText, result.SecondGeneratedText);
        Assert.NotEmpty(result.OutputReasons);
        Assert.DoesNotContain(result.OutputReasons, static x => x.IsChanged());
    }

    [Fact]
    public void UnrelatedEditKeepsAttachedModelCached()
    {
        // Arrange & Act
        var result = GeneratorTestHelper.RunIncrementalEdit(AttachedSource, "\n" + AttachedSource + UnrelatedSource);

        // Assert
        Assert.Equal(result.FirstGeneratedText, result.SecondGeneratedText);
        Assert.NotEmpty(result.OutputReasons);
        Assert.DoesNotContain(result.OutputReasons, static x => x.IsChanged());
    }

    [Fact]
    public void EditAboveAttachedDiagnosticKeepsCodeCached()
    {
        // Arrange & Act
        var result = GeneratorTestHelper.RunIncrementalEdit(AttachedDiagnosticSource, "\n" + AttachedDiagnosticSource);

        // Assert
        Assert.Equal(result.FirstGeneratedText, result.SecondGeneratedText);
        Assert.Single(result.OutputReasons, static x => x.IsChanged());
        Assert.Contains(result.OutputReasons, static x => !x.IsChanged());
    }

    [Fact]
    public void AttachedTargetEditRebuildsModel()
    {
        // Arrange & Act
        var result = GeneratorTestHelper.RunIncremental(AttachedSource, AddedAttachedSource);

        // Assert
        Assert.Contains(result.OutputReasons, static x => x.IsChanged());
    }
}
