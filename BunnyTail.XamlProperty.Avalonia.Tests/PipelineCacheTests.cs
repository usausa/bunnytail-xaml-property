namespace BunnyTail.XamlProperty;

using SourceGenerateHelper.Testing;

public sealed class PipelineCacheTests
{
    private const string Source =
        """
        using BunnyTail.XamlProperty;
        using Avalonia;

        namespace Test;

        public partial class TestElement : AvaloniaObject
        {
            [StyledProperty]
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
        using Avalonia;

        namespace Test;

        public partial class AddedElement : AvaloniaObject
        {
            [StyledProperty]
            public partial string? Text { get; set; }
        }
        """;

    private const string BaseCallbackSource =
        """
        using BunnyTail.XamlProperty;
        using Avalonia;

        namespace Test;

        public class BaseElement : AvaloniaObject
        {
            protected double CoerceScale(double value) => value;
        }

        public partial class DerivedElement : BaseElement
        {
            [StyledProperty(Coerce = nameof(CoerceScale))]
            public partial double Scale { get; set; }
        }
        """;

    private const string DiagnosticSource =
        """
        using BunnyTail.XamlProperty;
        using Avalonia;

        namespace Test;

        public partial class TestElement : AvaloniaObject
        {
            [StyledProperty(Coerce = "Missing")]
            public partial string? Text { get; set; }
        }
        """;

    private const string AttachedSource =
        """
        using BunnyTail.XamlProperty;
        using Avalonia;

        namespace Test;

        public static partial class Attached
        {
            [AttachedProperty(Coerce = nameof(CoerceLevel), Validate = nameof(ValidateLevel))]
            public static partial double GetLevel(AvaloniaObject obj);

            private static double CoerceLevel(double value) => value;

            private static bool ValidateLevel(double value) => true;
        }
        """;

    private const string AddedAttachedSource =
        """
        using BunnyTail.XamlProperty;
        using Avalonia;

        namespace Test;

        public static partial class AddedAttached
        {
            [AttachedProperty]
            public static partial double GetLevel(AvaloniaObject obj);
        }
        """;

    private const string AttachedDiagnosticSource =
        """
        using BunnyTail.XamlProperty;
        using Avalonia;

        namespace Test;

        public static partial class Attached
        {
            [AttachedProperty(DefaultValueMember = "Missing")]
            public static partial double GetLevel(AvaloniaObject obj);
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
