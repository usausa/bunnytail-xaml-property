namespace BunnyTail.XamlProperty;

using System.Globalization;
using System.Reflection;

using BunnyTail.XamlProperty.Generator;

using Microsoft.CodeAnalysis;

public sealed class GeneratedCodeTests
{
    // ------------------------------------------------------------
    // Declaration
    // ------------------------------------------------------------

    [Fact]
    public void PropertyDeclarationIsRepeated()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class BaseElement : AvaloniaObject
            {
                [StyledProperty]
                public virtual partial string? Title { get; set; }

                public int Tag { get; set; }
            }

            public partial class TestElement : BaseElement
            {
                [StyledProperty]
                partial string? Caption { get; set; }

                [StyledProperty]
                public sealed override partial string? Title { get; set; }

                [StyledProperty]
                public required partial string Header { get; set; }

                [StyledProperty]
                public new partial int Tag { get; set; }

                [StyledProperty]
                public partial int @class { get; set; }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void AttachedAccessorDeclarationIsRepeated()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public static partial class Attached
            {
                [AttachedProperty]
                public static partial int GetCount(this AvaloniaObject element);

                static partial void SetCount(this AvaloniaObject element, int value);

                [AttachedProperty]
                public static partial string? GetLabel(AvaloniaObject target);

                public static partial void SetLabel(AvaloniaObject target, string? value);
            }

            public partial struct AttachedHost
            {
                [AttachedProperty]
                public static partial int GetValue(AvaloniaObject obj);
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void TypeWithoutNamespaceIsSupported()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            public partial class TestElement : AvaloniaObject
            {
                [StyledProperty]
                public partial int Value { get; set; }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void FieldHidesOnlyAccessibleBaseMember()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public class RootElement : AvaloniaObject
            {
                public static readonly int LevelProperty = 1;

                private static int SizeProperty => 1;
            }

            public partial class BaseElement : RootElement
            {
                [StyledProperty]
                private partial int Width { get; set; }

                [AttachedProperty]
                public static partial int GetScale(AvaloniaObject obj);
            }

            public partial class TestElement : BaseElement
            {
                [StyledProperty]
                public partial int Level { get; set; }

                [StyledProperty]
                public partial int Size { get; set; }

                [StyledProperty]
                public partial int Width { get; set; }

                [AttachedProperty]
                public static new partial int GetScale(AvaloniaObject obj);
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void FieldHidesFieldOfOtherAttributeInBaseType()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class BaseElement : AvaloniaObject
            {
                [AttachedProperty]
                public static partial int GetLevel(AvaloniaObject obj);

                [StyledProperty]
                public partial int Scale { get; set; }

                [AttachedProperty]
                private static partial int GetWidth(AvaloniaObject obj);

                [StyledProperty]
                private partial int Size { get; set; }
            }

            public partial class TestElement : BaseElement
            {
                [StyledProperty]
                public partial int Level { get; set; }

                [AttachedProperty]
                public static partial int GetScale(AvaloniaObject obj);

                [StyledProperty]
                public partial int Width { get; set; }

                [AttachedProperty]
                public static partial int GetSize(AvaloniaObject obj);
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void FieldHidesFieldOfFrameworkBaseType()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;
            using Avalonia.Controls;

            namespace Test;

            public partial class BaseElement : Control
            {
                [StyledProperty]
                public new partial double MinWidth { get; set; }
            }

            public partial class TestElement : BaseElement
            {
                [StyledProperty]
                public new partial double Width { get; set; }

                [AttachedProperty]
                public static partial double GetHeight(AvaloniaObject obj);
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void Btxp0005SetterNotMatchingGetterEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public static partial class Attached
            {
                [AttachedProperty]
                public static partial int GetCount(AvaloniaObject obj);

                static partial void SetCount(AvaloniaObject obj, string value);
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnostics(source);

        // Assert
        Assert.Equal(["BTXP0005"], diagnostics.Select(static x => x.Id));
    }

    [Fact]
    public void Btxp0103StructOrRecordHostEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;

            namespace Test;

            public partial struct StructHost
            {
                [StyledProperty]
                public partial int Value { get; set; }
            }

            public partial record RecordHost
            {
                [StyledProperty]
                public partial int Value { get; set; }
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnosticsWithoutVerify(source);

        // Assert
        Assert.Equal(["BTXP0103", "BTXP0103"], diagnostics.Select(static x => x.Id));
    }

    // ------------------------------------------------------------
    // Default value
    // ------------------------------------------------------------

    [Fact]
    public void Btxp0202DefaultValueNotConvertibleEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class TestElement : AvaloniaObject
            {
                [StyledProperty(DefaultValue = 1.5)]
                public partial int Truncated { get; set; }

                [StyledProperty(DefaultValue = null)]
                public partial int NullForValue { get; set; }

                [StyledProperty(DefaultValue = 1)]
                public partial double Widened { get; set; }
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnosticsWithoutVerify(source);

        // Assert
        Assert.Equal(["BTXP0202", "BTXP0202"], diagnostics.Select(static x => x.Id));
    }

    [Fact]
    public void DefaultValueMemberOfDerivedTypeIsAccepted()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public class Shape;

            public sealed class Circle : Shape;

            public partial class TestElement : AvaloniaObject
            {
                public static readonly Circle DefaultShape = new();

                public const int DefaultCount = 1;

                [StyledProperty(DefaultValueMember = nameof(DefaultShape))]
                public partial Shape? Shape { get; set; }

                [StyledProperty(DefaultValueMember = nameof(DefaultCount))]
                public partial double Count { get; set; }
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnosticsWithoutVerify(source);

        // Assert
        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal("BTXP0203", diagnostic.Id);
        Assert.Contains("DefaultCount", diagnostic.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
    }

    [Fact]
    public void DefaultValueMemberOfBoxedOrNullableTypeIsAccepted()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class TestElement : AvaloniaObject
            {
                private static readonly int DefaultCount = 1;

                private static readonly (int X, int Y) DefaultPair = (1, 2);

                [StyledProperty(DefaultValueMember = nameof(DefaultCount))]
                public partial object? Tag { get; set; }

                [StyledProperty(DefaultValueMember = nameof(DefaultCount))]
                public partial int? Count { get; set; }

                [StyledProperty(DefaultValueMember = nameof(DefaultPair))]
                public partial (int, int)? Pair { get; set; }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void DefaultValueMemberOfOtherValueTypeEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class TestElement : AvaloniaObject
            {
                private static readonly int DefaultCount = 1;

                private static readonly int? DefaultSize = 1;

                [StyledProperty(DefaultValueMember = nameof(DefaultCount))]
                public partial long? Count { get; set; }

                [StyledProperty(DefaultValueMember = nameof(DefaultSize))]
                public partial double? Size { get; set; }

                [AttachedProperty(DefaultValueMember = nameof(DefaultCount))]
                public static partial long? GetLevel(AvaloniaObject obj);
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnosticsWithoutVerify(source);

        // Assert
        Assert.Equal(["BTXP0203", "BTXP0203", "BTXP0203"], diagnostics.Select(static x => x.Id));
    }

    // ------------------------------------------------------------
    // Callback
    // ------------------------------------------------------------

    [Fact]
    public void Btxp0204CallbackHiddenByDelegateFieldEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using System;

            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class BaseElement : AvaloniaObject
            {
                protected int Adjust(int value) => value;
            }

            public partial class TestElement : BaseElement
            {
                public new Func<int, int> Adjust = static x => x;

                [StyledProperty(Coerce = nameof(Adjust))]
                public partial int Value { get; set; }
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnosticsWithoutVerify(source);

        // Assert
        Assert.Equal(["BTXP0204"], diagnostics.Select(static x => x.Id));
    }

    [Fact]
    public void CallbackWithDifferentTupleNamesIsAccepted()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class TestElement : AvaloniaObject
            {
                [StyledProperty(Coerce = nameof(Adjust))]
                public partial (int A, int B) Pair { get; set; }

                private (int, int) Adjust((int, int) value) => value;
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    // ------------------------------------------------------------
    // Reporting
    // ------------------------------------------------------------

    [Fact]
    public void DiagnosticIsReportedOnPropertyName()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class TestElement : AvaloniaObject
            {
                [StyledProperty]
                public string? Text { get; set; }
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnostics(source);

        // Assert
        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal("BTXP0002", diagnostic.Id);
        Assert.True(diagnostic.Location.IsInSource);
        Assert.Equal("Text", diagnostic.Location.SourceTree.GetText(TestContext.Current.CancellationToken).ToString(diagnostic.Location.SourceSpan));
    }

    [Fact]
    public void ErrorsCannotBeSuppressed()
    {
        // Arrange
        var descriptors = typeof(StyledPropertyGenerator).Assembly.GetType("BunnyTail.XamlProperty.Generator.Diagnostics", throwOnError: true)!
            .GetProperties(BindingFlags.Public | BindingFlags.Static)
            .Where(static x => x.PropertyType == typeof(DiagnosticDescriptor))
            .Select(static x => (DiagnosticDescriptor)x.GetValue(null)!)
            .ToList();

        // Assert
        Assert.All(
            descriptors.Where(static x => x.DefaultSeverity == DiagnosticSeverity.Error),
            static x => Assert.Equal([WellKnownDiagnosticTags.NotConfigurable, WellKnownDiagnosticTags.Compiler], x.CustomTags));
    }

    // ------------------------------------------------------------
    // Fallback and lookup
    // ------------------------------------------------------------

    [Fact]
    public void CallbackNotFoundLeavesOnlyTheDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class TestElement : AvaloniaObject
            {
                [StyledProperty(Coerce = "OnMissing")]
                public partial int Value { get; set; }

                public static object Use() => ValueProperty;
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Equal(["BTXP0204"], problems);
    }

    [Fact]
    public void AttachedCallbackNotFoundLeavesOnlyTheDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public static partial class Attached
            {
                [AttachedProperty(Coerce = "CoerceLevel", Validate = "ValidateLevel")]
                public static partial double GetLevel(AvaloniaObject obj);
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Equal(["BTXP0204", "BTXP0204"], problems);
    }

    [Fact]
    public void SameCallbackNotFoundEmitsDiagnosticOnce()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class TestElement : AvaloniaObject
            {
                [StyledProperty(Coerce = "Missing", Validate = "Missing")]
                public partial int Value { get; set; }

                [AttachedProperty(Coerce = "Missing", Validate = "Missing")]
                public static partial int GetCount(AvaloniaObject obj);
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnostics(source);

        // Assert
        Assert.Equal(["BTXP0204", "BTXP0204"], diagnostics.Select(static x => x.Id));
    }

    [Fact]
    public void InvalidDefaultValueLeavesOnlyTheDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class TestElement : AvaloniaObject
            {
                [StyledProperty(DefaultValue = "text")]
                public partial int Value { get; set; }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Equal(["BTXP0202"], problems);
    }

    [Fact]
    public void DefaultValueExpressionUsesUsingsOfDeclaration()
    {
        // Arrange
        const string source =
            """
            namespace Test.Defaults
            {
                public static class Values
                {
                    public const int Answer = 42;
                }
            }

            namespace Test
            {
                using BunnyTail.XamlProperty;
                using Avalonia;
                using Test.Defaults;
                using static Test.Defaults.Values;
                using D = Test.Defaults.Values;

                public partial class TestElement : AvaloniaObject
                {
                    [StyledProperty(DefaultValueExpression = "Values.Answer")]
                    public partial int First { get; set; }

                    [StyledProperty(DefaultValueExpression = "Answer")]
                    public partial int Second { get; set; }

                    [StyledProperty(DefaultValueExpression = "D.Answer")]
                    public partial int Third { get; set; }
                }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void DefaultValueExpressionUsesUsingsOfEachPartialDeclaration()
    {
        // Arrange
        const string source =
            """
            namespace Test.First
            {
                public static class FirstValues
                {
                    public const int Answer = 1;
                }
            }

            namespace Test.Second
            {
                public static class SecondValues
                {
                    public const int Answer = 2;
                }
            }

            namespace Test
            {
                using BunnyTail.XamlProperty;
                using Avalonia;
                using Test.First;

                public partial class TestElement : AvaloniaObject
                {
                    [StyledProperty(DefaultValueExpression = "FirstValues.Answer")]
                    public partial int First { get; set; }
                }
            }

            namespace Test
            {
                using BunnyTail.XamlProperty;
                using Test.Second;

                public partial class TestElement
                {
                    [StyledProperty(DefaultValueExpression = "SecondValues.Answer")]
                    public partial int Second { get; set; }
                }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void DefaultValueExpressionUsesAliasAfterPropertyOfGeneratedType()
    {
        // Arrange
        const string source =
            """
            namespace Test.Defaults
            {
                public static class Values
                {
                    public const int Answer = 42;
                }
            }

            namespace Test
            {
                using BunnyTail.XamlProperty;
                using Avalonia;
                using Test.Others;
                using D = Test.Defaults.Values;

                public partial class TestElement : AvaloniaObject
                {
                    [StyledProperty]
                    public partial OtherKind First { get; set; }

                    [StyledProperty(DefaultValueExpression = "D.Answer")]
                    public partial int Second { get; set; }

                    [AttachedProperty]
                    public static partial OtherKind GetThird(AvaloniaObject obj);

                    [AttachedProperty(DefaultValueExpression = "D.Answer")]
                    public static partial int GetFourth(AvaloniaObject obj);
                }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source, OtherTypes.Source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void AttachedDefaultValueExpressionUsesUsingsOfDeclaration()
    {
        // Arrange
        const string source =
            """
            namespace Test.Defaults
            {
                public static class Values
                {
                    public const int Answer = 42;
                }
            }

            namespace Test
            {
                using BunnyTail.XamlProperty;
                using Avalonia;
                using Test.Defaults;
                using D = Test.Defaults.Values;

                public static partial class Host
                {
                    [AttachedProperty(DefaultValueExpression = "Values.Answer")]
                    public static partial int GetLevel(AvaloniaObject obj);

                    [AttachedProperty(DefaultValueExpression = "D.Answer")]
                    public static partial int GetOther(AvaloniaObject obj);
                }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void DefaultValueExpressionOfOtherTypeEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class TestElement : AvaloniaObject
            {
                [StyledProperty(DefaultValueExpression = "\"text\"")]
                public partial int Value { get; set; }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Equal(["BTXP0202"], problems);
    }

    [Fact]
    public void DefaultValueExpressionUsingInstanceMemberEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public sealed class Holder
            {
                public int Size { get; init; }

                public Holder(int size)
                {
                    Size = size;
                }
            }

            public partial class TestElement : AvaloniaObject
            {
                [StyledProperty(DefaultValueExpression = "Level")]
                public partial int First { get; set; }

                [StyledProperty(DefaultValueExpression = "this.Level")]
                public partial int Second { get; set; }

                [StyledProperty(DefaultValueExpression = "Twice(Level)")]
                public partial int Third { get; set; }

                [StyledProperty(DefaultValueExpression = "Create()")]
                public partial int Fourth { get; set; }

                [StyledProperty(DefaultValueExpression = "new Holder(Level)")]
                public partial Holder Fifth { get; set; }

                [StyledProperty(DefaultValueExpression = "new(1) { Size = Level }")]
                public partial Holder Sixth { get; set; }

                [StyledProperty(DefaultValueExpression = "[Level]")]
                public partial int[] Seventh { get; set; }

                [StyledProperty(DefaultValueExpression = "count")]
                public partial int Eighth { get; set; }

                [StyledProperty(DefaultValueExpression = "new Holder(1) { Size = Level }")]
                public partial Holder Ninth { get; set; }

                [StyledProperty(DefaultValueExpression = "nameof(this.Level)")]
                public partial string Tenth { get; set; }

                [StyledProperty(DefaultValueExpression = "-Level")]
                public partial int Eleventh { get; set; }

                [StyledProperty(DefaultValueExpression = "new(Level)")]
                public partial Holder Twelfth { get; set; }

                [StyledProperty(DefaultValueExpression = "TestElement.Level")]
                public partial int Thirteenth { get; set; }

                private readonly int count = 1;

                public int Level { get; set; }

                private int Create() => Level + count;

                private static int Twice(int value) => value * 2;
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Equal(["BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202"], problems);
    }

    [Fact]
    public void AttachedDefaultValueExpressionUsingInstanceMemberEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public sealed class Holder
            {
                public int Size { get; init; }

                public Holder(int size)
                {
                    Size = size;
                }
            }

            public partial class TestElement : AvaloniaObject
            {
                [AttachedProperty(DefaultValueExpression = "Level")]
                public static partial int GetFirst(AvaloniaObject obj);

                [AttachedProperty(DefaultValueExpression = "this.Level")]
                public static partial int GetSecond(AvaloniaObject obj);

                [AttachedProperty(DefaultValueExpression = "Twice(Level)")]
                public static partial int GetThird(AvaloniaObject obj);

                [AttachedProperty(DefaultValueExpression = "Create()")]
                public static partial int GetFourth(AvaloniaObject obj);

                [AttachedProperty(DefaultValueExpression = "new Holder(Level)")]
                public static partial Holder GetFifth(AvaloniaObject obj);

                [AttachedProperty(DefaultValueExpression = "new(1) { Size = Level }")]
                public static partial Holder GetSixth(AvaloniaObject obj);

                [AttachedProperty(DefaultValueExpression = "[Level]")]
                public static partial int[] GetSeventh(AvaloniaObject obj);

                [AttachedProperty(DefaultValueExpression = "count")]
                public static partial int GetEighth(AvaloniaObject obj);

                [AttachedProperty(DefaultValueExpression = "new Holder(1) { Size = Level }")]
                public static partial Holder GetNinth(AvaloniaObject obj);

                [AttachedProperty(DefaultValueExpression = "nameof(this.Level)")]
                public static partial string GetTenth(AvaloniaObject obj);

                [AttachedProperty(DefaultValueExpression = "-Level")]
                public static partial int GetEleventh(AvaloniaObject obj);

                [AttachedProperty(DefaultValueExpression = "new(Level)")]
                public static partial Holder GetTwelfth(AvaloniaObject obj);

                [AttachedProperty(DefaultValueExpression = "TestElement.Level")]
                public static partial int GetThirteenth(AvaloniaObject obj);

                private readonly int count = 1;

                public int Level { get; set; }

                private int Create() => Level + count;

                private static int Twice(int value) => value * 2;
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Equal(["BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202"], problems);
    }

    [Fact]
    public void DefaultValueExpressionWithErrorEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public sealed class Holder
            {
                public static int Hidden { private get; set; }

                public static int WriteOnly
                {
                    set { }
                }

                public Holder(int size)
                {
                }

                public static int Twice(int value) => value * 2;
            }

            public partial class TestElement : AvaloniaObject
            {
                [StyledProperty(DefaultValueExpression = "Limit.Missing")]
                public partial int First { get; set; }

                [StyledProperty(DefaultValueExpression = "Holder.Twice(\"text\")")]
                public partial int Second { get; set; }

                [StyledProperty(DefaultValueExpression = "Holder.Hidden")]
                public partial int Third { get; set; }

                [StyledProperty(DefaultValueExpression = "new Holder()")]
                public partial Holder Fourth { get; set; }

                [StyledProperty(DefaultValueExpression = "Limit")]
                public partial byte Fifth { get; set; }

                [StyledProperty(DefaultValueExpression = "1 +")]
                public partial int Sixth { get; set; }

                [StyledProperty(DefaultValueExpression = "new(System.DateTime.Now)")]
                public partial System.DateTime? Seventh { get; set; }

                [StyledProperty(DefaultValueExpression = "Holder.WriteOnly")]
                public partial int Eighth { get; set; }

                [StyledProperty(DefaultValueExpression = "1)")]
                public partial int Ninth { get; set; }

                private static readonly int Limit = 1;
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Equal(["BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202"], problems);
    }

    [Fact]
    public void DefaultValueExpressionOfAnyFormIsAccepted()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class TestElement : AvaloniaObject
            {
                [StyledProperty(DefaultValueExpression = "nameof(Level)")]
                public partial string First { get; set; }

                [StyledProperty(DefaultValueExpression = "checked(Limit + 1)")]
                public partial int Second { get; set; }

                [StyledProperty(DefaultValueExpression = "Limit switch { 1 => 2, _ => 3 }")]
                public partial int Third { get; set; }

                [StyledProperty(DefaultValueExpression = "Limit is var x ? x : 0")]
                public partial int Fourth { get; set; }

                [StyledProperty(DefaultValueExpression = "int.TryParse(\"1\", out var x) ? x : 0")]
                public partial int Fifth { get; set; }

                [StyledProperty(DefaultValueExpression = "() => { int Next() => Limit; return Next(); }")]
                public partial System.Func<int> Sixth { get; set; }

                [StyledProperty(DefaultValueExpression = "Twice")]
                public partial System.Func<int, int> Seventh { get; set; }

                [StyledProperty(DefaultValueExpression = "nameof(TestElement.Level)")]
                public partial string Eighth { get; set; }

                public int Level { get; set; }

                private static int Limit => 1;

                private static int Twice(int value) => value * 2;
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void AttachedDefaultValueExpressionOfAnyFormIsAccepted()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class TestElement : AvaloniaObject
            {
                [AttachedProperty(DefaultValueExpression = "nameof(Level)")]
                public static partial string GetFirst(AvaloniaObject obj);

                [AttachedProperty(DefaultValueExpression = "checked(Limit + 1)")]
                public static partial int GetSecond(AvaloniaObject obj);

                [AttachedProperty(DefaultValueExpression = "Limit switch { 1 => 2, _ => 3 }")]
                public static partial int GetThird(AvaloniaObject obj);

                [AttachedProperty(DefaultValueExpression = "Limit is var x ? x : 0")]
                public static partial int GetFourth(AvaloniaObject obj);

                [AttachedProperty(DefaultValueExpression = "int.TryParse(\"1\", out var x) ? x : 0")]
                public static partial int GetFifth(AvaloniaObject obj);

                [AttachedProperty(DefaultValueExpression = "() => { int Next() => Limit; return Next(); }")]
                public static partial System.Func<int> GetSixth(AvaloniaObject obj);

                [AttachedProperty(DefaultValueExpression = "Twice")]
                public static partial System.Func<int, int> GetSeventh(AvaloniaObject obj);

                [AttachedProperty(DefaultValueExpression = "nameof(TestElement.Level)")]
                public static partial string GetEighth(AvaloniaObject obj);

                public int Level { get; set; }

                private static int Limit => 1;

                private static int Twice(int value) => value * 2;
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void DefaultValueExpressionConvertsLikeCSharp()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public sealed class Holder
            {
                public static dynamic Dynamic => 1;

                public int Size { get; init; }

                public Holder(int size)
                {
                    Size = size;
                }
            }

            public partial class TestElement : AvaloniaObject
            {
                [StyledProperty(DefaultValueExpression = "Limit")]
                public partial byte First { get; set; }

                [StyledProperty(DefaultValueExpression = "Twice(1)")]
                public partial long Second { get; set; }

                [StyledProperty(DefaultValueExpression = "Holder.Dynamic")]
                public partial int Third { get; set; }

                [StyledProperty(DefaultValueExpression = "new(1)")]
                public partial Holder Fourth { get; set; }

                [StyledProperty(DefaultValueExpression = "new Holder(Limit)")]
                public partial object Fifth { get; set; }

                [StyledProperty(DefaultValueExpression = "new(1) { Size = 2 }")]
                public partial Holder Sixth { get; set; }

                private const int Limit = 1;

                private static int Twice(int value) => value * 2;
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void DefaultValueExpressionUsingGeneratedTypeIsAccepted()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public sealed class Holder
            {
                public int Size { get; init; }

                public Holder(int size)
                {
                    Size = size;
                }
            }

            public partial class TestElement : AvaloniaObject
            {
                [StyledProperty(DefaultValueExpression = "new Holder(Other.Number)")]
                public partial Holder First { get; set; }

                [StyledProperty(DefaultValueExpression = "new Other()")]
                public partial Other Second { get; set; }

                [StyledProperty(DefaultValueExpression = "[new Holder(Other.Number)]")]
                public partial Holder[] Third { get; set; }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source, OtherTypes.Source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void AttachedDefaultValueExpressionUsingGeneratedTypeIsAccepted()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public sealed class Holder
            {
                public int Size { get; init; }

                public Holder(int size)
                {
                    Size = size;
                }
            }

            public partial class TestElement : AvaloniaObject
            {
                [AttachedProperty(DefaultValueExpression = "new Holder(Other.Number)")]
                public static partial Holder GetFirst(AvaloniaObject obj);

                [AttachedProperty(DefaultValueExpression = "new Other()")]
                public static partial Other GetSecond(AvaloniaObject obj);

                [AttachedProperty(DefaultValueExpression = "[new Holder(Other.Number)]")]
                public static partial Holder[] GetThird(AvaloniaObject obj);

                [AttachedProperty(DefaultValueExpression = "Other.Number")]
                public static partial int GetFourth(AvaloniaObject obj);
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source, OtherTypes.Source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void DefaultValueExpressionUsingGeneratedMemberIsAccepted()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class Settings
            {
                public Settings()
                {
                }

                public static Settings Create(int size) => new();

                public int Scale(int value) => value;
            }

            public class DerivedSettings : Settings
            {
            }

            public sealed class Pair<T>
            {
            }

            public sealed class Box
            {
                public int Size { get; set; }
            }

            public static class Values
            {
                public static Other Current => Other.Default;

                public static (Settings, Settings) Both => default;
            }

            public partial class TestElement : AvaloniaObject
            {
                [StyledProperty(DefaultValueExpression = "Settings.Default")]
                public partial Settings First { get; set; }

                [StyledProperty(DefaultValueExpression = "new Settings(1)")]
                public partial Settings Second { get; set; }

                [StyledProperty(DefaultValueExpression = "Settings.Create(\"text\")")]
                public partial Settings Third { get; set; }

                [StyledProperty(DefaultValueExpression = "1")]
                public partial Settings Fourth { get; set; }

                [StyledProperty(DefaultValueExpression = "new() { Size = 1 }")]
                public partial Settings Fifth { get; set; }

                [StyledProperty(DefaultValueExpression = "new Settings().Size")]
                public partial int Sixth { get; set; }

                [StyledProperty(DefaultValueExpression = "Settings.Matrix")]
                public partial int[,] Seventh { get; set; }

                [StyledProperty(DefaultValueExpression = "OtherSize")]
                public partial int Eighth { get; set; }

                [StyledProperty(DefaultValueExpression = "1.Twice()")]
                public partial int Ninth { get; set; }

                [StyledProperty(DefaultValueExpression = "new Settings()")]
                public partial int Tenth { get; set; }

                [StyledProperty(DefaultValueExpression = "DerivedSettings.Default")]
                public partial Settings Eleventh { get; set; }

                [StyledProperty(DefaultValueExpression = "[1, 2]")]
                public partial Settings[] Twelfth { get; set; }

                [StyledProperty(DefaultValueExpression = "[1, 2]")]
                public partial System.Collections.Generic.List<Settings> Thirteenth { get; set; }

                [StyledProperty(DefaultValueExpression = "Values.Current")]
                public partial object Fourteenth { get; set; }

                [StyledProperty(DefaultValueExpression = "Pair.Size")]
                public partial int Fifteenth { get; set; }

                [StyledProperty(DefaultValueExpression = "new Settings().Scale(\"text\")")]
                public partial int Sixteenth { get; set; }

                [StyledProperty(DefaultValueExpression = "((dynamic)Other.Default).Size")]
                public partial int Seventeenth { get; set; }

                [StyledProperty(DefaultValueExpression = "new Box { Size = OtherSize }")]
                public partial Box Eighteenth { get; set; }

                [StyledProperty(DefaultValueExpression = "Values.Both")]
                public partial (int, int) Nineteenth { get; set; }
            }

            public partial class SameNameElement : AvaloniaObject
            {
                [StyledProperty(DefaultValueExpression = "Settings.Default")]
                public partial Settings Settings { get; set; }

                [StyledProperty(DefaultValueExpression = "Settings.Create(\"text\")")]
                public partial Settings Created { get; set; }

                [StyledProperty(DefaultValueExpression = "Settings.Create")]
                public partial System.Func<string, Settings> Factory { get; set; }

                [StyledProperty(DefaultValueExpression = "Other.Default")]
                public partial Other Other { get; set; }

                [StyledProperty(DefaultValueExpression = "Other.Number")]
                public partial int Number { get; set; }
            }

            #nullable enable
            public partial class NullableElement : AvaloniaObject
            {
                [StyledProperty(DefaultValueExpression = "Other.Number")]
                public partial int Number { get; set; }

                public Other? Other { get; set; }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source, OtherTypes.Source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void DefaultValueExpressionUsingUndefinedMemberEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public enum Mode
            {
                First
            }

            public sealed class Holder
            {
                public int Size { get; init; }

                public Holder Child { get; init; }

                public Holder(int size)
                {
                    Size = size;
                }

                public static Holder Create() => new(1);
            }

            public partial class Settings
            {
            }

            public partial class TestElement : AvaloniaObject
            {
                [StyledProperty(DefaultValueExpression = "Holder.Missing")]
                public partial int First { get; set; }

                [StyledProperty(DefaultValueExpression = "Holder.Missing.Length")]
                public partial int Second { get; set; }

                [StyledProperty(DefaultValueExpression = "Holder.Create().Missing")]
                public partial int Third { get; set; }

                [StyledProperty(DefaultValueExpression = "int.Missing()")]
                public partial int Fourth { get; set; }

                [StyledProperty(DefaultValueExpression = "new Holder(1) { Missing = 1 }")]
                public partial Holder Fifth { get; set; }

                [StyledProperty(DefaultValueExpression = "new(1) { Child = { Missing = 1 } }")]
                public partial Holder Sixth { get; set; }

                [StyledProperty(DefaultValueExpression = "new Holder(missing: 1)")]
                public partial Holder Seventh { get; set; }

                [StyledProperty(DefaultValueExpression = "Settings.GetHashCode()")]
                public partial int Eighth { get; set; }

                [StyledProperty(DefaultValueExpression = "new Holder(1) is { Missing: 1 }")]
                public partial bool Ninth { get; set; }

                [StyledProperty(DefaultValueExpression = "nameof(Holder)")]
                public partial int Tenth { get; set; }

                [StyledProperty(DefaultValueExpression = "Holder.Create()[\"text\"]")]
                public partial int Eleventh { get; set; }

                [StyledProperty(DefaultValueExpression = "Mode.ToString()")]
                public partial string Twelfth { get; set; }

                [StyledProperty(DefaultValueExpression = "Mode.Missing")]
                public partial Mode Mode { get; set; }

                [StyledProperty(DefaultValueExpression = "new Holder.Missing()")]
                public partial object Fourteenth { get; set; }

                [StyledProperty(DefaultValueExpression = "Current.Missing")]
                public partial int Fifteenth { get; set; }

                public Settings Current { get; set; }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source, OtherTypes.Source);

        // Assert
        Assert.Equal(["BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202", "BTXP0202"], problems);
    }

    [Fact]
    public void DefaultValueExpressionNotCompletedIsCompilerError()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class TestElement : AvaloniaObject
            {
                [StyledProperty(DefaultValueExpression = "Missing")]
                public partial int First { get; set; }

                [StyledProperty(DefaultValueExpression = "Other.Number")]
                public partial string Second { get; set; }

                [StyledProperty(DefaultValueExpression = "Twice(\"text\")")]
                public partial int Third { get; set; }

                [StyledProperty(DefaultValueExpression = "null")]
                public partial Others.OtherKind Fourth { get; set; }

                private static int Twice(int value) => value * 2;
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source, OtherTypes.Source);

        // Assert
        Assert.Equal(["CS0103", "CS1503", "CS1503", "CS1503"], problems);
    }

    [Fact]
    public void DefaultValueExpressionUsesUsingsOfGeneratedNamespace()
    {
        // Arrange
        const string source =
            """
            global using Number = System.Int32;
            using BunnyTail.XamlProperty;
            using Avalonia;
            using Test.Others;
            using static Test.Others.OtherValues;
            using Kind = Test.Others.OtherKind;
            using KindList = System.Collections.Generic.List<Test.Others.OtherKind>;

            namespace Sample;

            public partial class SampleElement : AvaloniaObject
            {
                [StyledProperty(DefaultValueExpression = "OtherKind.Second")]
                public partial OtherKind First { get; set; }

                [StyledProperty(DefaultValueExpression = "Answer")]
                public partial int Second { get; set; }

                [StyledProperty(DefaultValueExpression = "(int)Kind.Second")]
                public partial int Third { get; set; }

                [StyledProperty(DefaultValueExpression = "new KindList()")]
                public partial System.Collections.Generic.List<OtherKind> Fourth { get; set; }

                [StyledProperty(DefaultValueExpression = "Number.MaxValue")]
                public partial int Fifth { get; set; }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source, OtherTypes.Source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void UsingInNamespaceComesBeforeParentNamespace()
    {
        // Arrange
        const string source =
            """
            namespace Test
            {
                public static class Values
                {
                }
            }

            namespace Test.Defaults
            {
                public static class Values
                {
                    public const int Answer = 42;
                }
            }

            namespace Test.Views
            {
                using BunnyTail.XamlProperty;
                using Avalonia;
                using Test.Defaults;

                public partial class TestElement : AvaloniaObject
                {
                    [StyledProperty(DefaultValueExpression = "Values.Answer")]
                    public partial int Value { get; set; }
                }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void UsingOfFileComesAfterParentNamespace()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;
            using Test.Defaults;

            namespace Test
            {
                public static class Values
                {
                    public const int Answer = 42;
                }
            }

            namespace Test.Defaults
            {
                public static class Values
                {
                }
            }

            namespace Test.Views
            {
                public partial class TestElement : AvaloniaObject
                {
                    [StyledProperty(DefaultValueExpression = "Values.Answer")]
                    public partial int Value { get; set; }
                }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void RelativeUsingOfOuterNamespaceIsAccepted()
    {
        // Arrange
        const string source =
            """
            namespace Test.Defaults
            {
                public static class Values
                {
                    public const int Answer = 42;
                }
            }

            namespace Test
            {
                using Defaults;

                namespace Views
                {
                    using BunnyTail.XamlProperty;
                    using Avalonia;

                    public partial class TestElement : AvaloniaObject
                    {
                        [StyledProperty(DefaultValueExpression = "Values.Answer")]
                        public partial int Value { get; set; }
                    }
                }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void GeneratedPropertyTypeUsesUsingsOfDeclaration()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;
            using Test.Others;

            namespace Sample;

            public partial class SampleElement : AvaloniaObject
            {
                [StyledProperty]
                public partial OtherKind Kind { get; set; }
            }

            public class Box<T>
            {
                public class Item
                {
                }
            }

            public partial class ArrayElement : AvaloniaObject
            {
                [StyledProperty]
                public partial OtherKind[] Kinds { get; set; }
            }

            public partial class ListElement : AvaloniaObject
            {
                [StyledProperty]
                public partial System.Collections.Generic.List<OtherKind> Kinds { get; set; }
            }

            public partial class ItemElement : AvaloniaObject
            {
                [StyledProperty]
                public partial Box<OtherKind>.Item Item { get; set; }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source, OtherTypes.Source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void AttachedGeneratedPropertyTypeUsesUsingsOfDeclaration()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;
            using Test.Others;

            namespace Sample;

            public static partial class Host
            {
                [AttachedProperty]
                public static partial OtherKind GetKind(AvaloniaObject obj);
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source, OtherTypes.Source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void AliasWithoutDefaultValueExpressionIsNotRepeated()
    {
        // Arrange
        const string source =
            """
            namespace Sample
            {
                using BunnyTail.XamlProperty;
                using Avalonia;
                using Test.Others;
                using Item = System.String;

                public partial class SampleElement : AvaloniaObject
                {
                    [StyledProperty]
                    public partial OtherKind First { get; set; }

                    [AttachedProperty]
                    public static partial OtherKind GetSecond(AvaloniaObject obj);
                }
            }

            namespace Sample
            {
                using BunnyTail.XamlProperty;
                using Avalonia;
                using Test.Others;
                using Item = System.Object;

                public partial class SampleElement
                {
                    [StyledProperty]
                    public partial OtherKind Third { get; set; }

                    [AttachedProperty]
                    public static partial OtherKind GetFourth(AvaloniaObject obj);
                }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source, OtherTypes.Source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void DefaultValueMemberUsingGeneratedTypeIsAccepted()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class TestElement : AvaloniaObject
            {
                [StyledProperty(DefaultValueMember = nameof(DefaultNumber))]
                public partial int Number { get; set; }

                private static int DefaultNumber => Other.Number;
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source, OtherTypes.Source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void FieldNameTakenByUserMemberEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class TestElement : AvaloniaObject
            {
                public static readonly string LevelProperty = "x";

                [StyledProperty]
                public partial int Level { get; set; }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Equal(["BTXP0301"], problems);
    }

    [Fact]
    public void SameNameOfPropertyAndAttachedPropertyEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class TestElement : AvaloniaObject
            {
                [StyledProperty]
                public partial int Level { get; set; }

                [AttachedProperty]
                public static partial int GetLevel(AvaloniaObject obj);
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Equal(["BTXP0301"], problems);
    }

    [Fact]
    public void SameNameInOtherFileEmitsDiagnosticOnce()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class TestElement : AvaloniaObject
            {
                [StyledProperty]
                public partial int Level { get; set; }
            }
            """;

        const string addedSource =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class TestElement
            {
                [AttachedProperty]
                public static partial int GetLevel(AvaloniaObject obj);
            }
            """;

        // Act
        var result = GeneratorTestHelper.RunIncremental(source, addedSource);

        // Assert
        var diagnostic = Assert.Single(result.SecondResult.Diagnostics);
        Assert.Equal("BTXP0301", diagnostic.Id);
    }

    [Fact]
    public void CallbackNamedLikeLambdaParameterIsCalled()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class TestElement : AvaloniaObject
            {
                [StyledProperty(Coerce = nameof(value))]
                public partial int Value { get; set; }

            #pragma warning disable IDE1006
                private static int value(int x) => x;
            #pragma warning restore IDE1006
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void CallbackNamedLikeKeywordIsCalled()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class TestElement : AvaloniaObject
            {
                [StyledProperty(Coerce = nameof(@object), Validate = nameof(@is))]
                public partial int Level { get; set; }

                [StyledProperty(Coerce = nameof(@checked))]
                public partial int Count { get; set; }

                [StyledProperty(Coerce = nameof(@fixed))]
                public partial int Size { get; set; }

                private static int @object(AvaloniaObject o, int value) => value;

                private int @checked(int value) => value;

                private static int @fixed(int value) => value;

                private static bool @is(int value) => true;
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void AttachedCallbackNamedLikeKeywordIsCalled()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public static partial class Attached
            {
                [AttachedProperty(Coerce = nameof(@object), Validate = nameof(@is))]
                public static partial int GetLevel(AvaloniaObject obj);

                [AttachedProperty(Coerce = nameof(@checked))]
                public static partial int GetCount(AvaloniaObject obj);

                private static int @object(AvaloniaObject o, int value) => value;

                private static bool @is(int value) => true;

                private static int @checked(int value) => value;
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void DefaultValueMemberNamedLikeKeywordIsUsed()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class TestElement : AvaloniaObject
            {
                private static readonly int @default = 1;

                [StyledProperty(DefaultValueMember = nameof(@default))]
                public partial int Level { get; set; }
            }

            public static partial class Attached
            {
                private static readonly int @fixed = 1;

                [AttachedProperty(DefaultValueMember = nameof(@fixed))]
                public static partial int GetLevel(AvaloniaObject obj);
            }
            """;

        // Act
        var generated = GeneratorTestHelper.GetGeneratedSource(source);

        // Assert
        Assert.Contains("@default", generated, StringComparison.Ordinal);
        Assert.Contains("@fixed", generated, StringComparison.Ordinal);
    }

    [Fact]
    public void OverloadInDerivedTypeDoesNotHideBaseCallback()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public class BaseElement : AvaloniaObject
            {
                protected static int CoerceValue(int value) => value;
            }

            public partial class TestElement : BaseElement
            {
                private static string CoerceValue(string reason) => reason;

                [StyledProperty(Coerce = nameof(CoerceValue))]
                public partial int Value { get; set; }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void AttachedCallbackInBaseTypeIsResolved()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public class HostBase
            {
                protected static int CoerceLevel(int value) => value;

                protected static bool ValidateLevel(int value) => true;
            }

            public partial class Host : HostBase
            {
                [AttachedProperty(Coerce = nameof(CoerceLevel), Validate = nameof(ValidateLevel))]
                public static partial int GetLevel(AvaloniaObject obj);
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void AttachedInstanceOverloadIsIgnored()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class Host
            {
                [AttachedProperty(Coerce = nameof(CoerceLevel))]
                public static partial int GetLevel(AvaloniaObject obj);

                private static int CoerceLevel(AvaloniaObject o, int value) => value;

                private int CoerceLevel(int value) => value;
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void AttachedDefaultValueMemberInBaseTypeIsResolved()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public class HostBase
            {
                protected static readonly int DefaultLevel = 1;
            }

            public partial class Host : HostBase
            {
                [AttachedProperty(DefaultValueMember = nameof(DefaultLevel))]
                public static partial int GetLevel(AvaloniaObject obj);
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void HiddenDefaultValueMemberInBaseTypeEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public class BaseElement : AvaloniaObject
            {
                protected static readonly int DefaultLevel = 1;

                protected static readonly int DefaultSize = 1;
            }

            public partial class TestElement : BaseElement
            {
                protected static new readonly string DefaultLevel = "1";

                protected static new int DefaultSize() => 1;

                protected static int DefaultSize(int value) => value;

                [StyledProperty(DefaultValueMember = nameof(DefaultLevel))]
                public partial int Level { get; set; }

                [AttachedProperty(DefaultValueMember = nameof(DefaultSize))]
                public static partial int GetSize(AvaloniaObject obj);
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnosticsWithoutVerify(source);

        // Assert
        Assert.Equal(["BTXP0203", "BTXP0203"], diagnostics.Select(static x => x.Id));
    }

    [Fact]
    public void InaccessibleDefaultValueMemberInBaseTypeIsIgnored()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public class RootElement : AvaloniaObject
            {
                protected static readonly int DefaultLevel = 1;

                private static readonly int DefaultSize = 1;
            }

            public class BaseElement : RootElement
            {
                private static new readonly string DefaultLevel = "1";
            }

            public partial class TestElement : BaseElement
            {
                [StyledProperty(DefaultValueMember = nameof(DefaultLevel))]
                public partial int Level { get; set; }

                [AttachedProperty(DefaultValueMember = "DefaultSize")]
                public static partial int GetSize(AvaloniaObject obj);
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnosticsWithoutVerify(source);

        // Assert
        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal("BTXP0203", diagnostic.Id);
        Assert.Contains("DefaultSize", diagnostic.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
    }

    [Fact]
    public void DefaultValueMemberOtherThanStaticValueEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class TestElement : AvaloniaObject
            {
                private readonly int defaultLevel = 1;

                private int DefaultCount => 1;

                private static int DefaultSize { set => _ = value; }

                private static int DefaultDepth() => 1;

                [StyledProperty(DefaultValueMember = nameof(defaultLevel))]
                public partial int Level { get; set; }

                [StyledProperty(DefaultValueMember = nameof(DefaultCount))]
                public partial int Count { get; set; }

                [StyledProperty(DefaultValueMember = nameof(DefaultSize))]
                public partial int Size { get; set; }

                [StyledProperty(DefaultValueMember = nameof(DefaultDepth))]
                public partial int Depth { get; set; }
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnosticsWithoutVerify(source);

        // Assert
        Assert.Equal(["BTXP0203", "BTXP0203", "BTXP0203", "BTXP0203"], diagnostics.Select(static x => x.Id));
    }

    [Fact]
    public void FileLocalContainingTypeEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            file partial class TestElement : AvaloniaObject
            {
                [StyledProperty]
                public partial int Value { get; set; }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        // A file-local type can not get the implementation from another file
        Assert.Equal(["BTXP0101", "CS9248"], problems);
    }

    [Fact]
    public void OuterTypeNotPartialOrFileLocalEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public class NotPartialOuter
            {
                public partial class TestElement : AvaloniaObject
                {
                    [StyledProperty]
                    public partial int Value { get; set; }
                }
            }

            file partial class FileLocalOuter
            {
                public partial class TestElement : AvaloniaObject
                {
                    [StyledProperty]
                    public partial int Value { get; set; }
                }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Equal(["BTXP0101", "BTXP0101", "CS9248", "CS9248"], problems);
    }

    [Fact]
    public void AttachedContainingTypeNotPartialEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public static class Host
            {
                [AttachedProperty]
                public static partial int GetLevel(AvaloniaObject obj);
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnostics(source);

        // Assert
        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal("BTXP0101", diagnostic.Id);
    }

    [Fact]
    public void AttachedInvalidAccessorInTypeNotPartialEmitsDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public static class Host
            {
                [AttachedProperty]
                public static partial int Level(AvaloniaObject obj);
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Equal(["BTXP0004", "CS8795", "CS0751"], problems);
    }

    [Fact]
    public void InvalidSetMethodGetsThrowingImplementation()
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

                public static partial void SetSuppress(AvaloniaObject obj, int value);
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Equal(["BTXP0005"], problems);
    }

    [Fact]
    public void RefReturnGetterGetsThrowingImplementation()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public static partial class Refs
            {
                [AttachedProperty]
                public static partial ref int GetLevel(AvaloniaObject obj);
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Equal(["BTXP0004"], problems);
    }

    [Fact]
    public void NullableAttachedTargetCompilesWithoutWarning()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public static partial class Labels
            {
                [AttachedProperty]
                public static partial string GetText(AvaloniaObject? obj);

                public static partial void SetText(AvaloniaObject? obj, string? value);
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void ObsoleteCallbackCompilesWithoutWarning()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class TestElement : AvaloniaObject
            {
                [StyledProperty(Coerce = nameof(CoerceValue))]
                public partial int Value { get; set; }

                [System.Obsolete("old")]
                private static int CoerceValue(int value) => value;
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void NullableAnnotationsOfCallbacksCompileWithoutWarning()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class TestElement : AvaloniaObject
            {
                [StyledProperty(Coerce = nameof(CoerceText), Validate = nameof(IsValidText))]
                public partial string? Text { get; set; }

                private static string CoerceText(string value) => value.Trim();

                private static bool IsValidText(string value) => value.Length < 10;

                [StyledProperty(DefaultValue = "", Coerce = nameof(CoerceName))]
                public partial string Name { get; set; }

                private static string? CoerceName(string? value) => value;

                [StyledProperty(Coerce = nameof(CoerceTitle))]
                public partial string? Title { get; set; }

                private static string CoerceTitle(AvaloniaObject o, string value) => value;

                [StyledProperty(DefaultValue = "")]
                [System.Diagnostics.CodeAnalysis.AllowNull]
                public partial string Label { get; set; }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void NullableAnnotationsOfAttachedCallbacksCompileWithoutWarning()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public static partial class Attached
            {
                [AttachedProperty(Coerce = nameof(CoerceText), Validate = nameof(IsValidText))]
                public static partial string? GetText(AvaloniaObject obj);

                private static string CoerceText(string value) => value.Trim();

                private static bool IsValidText(string value) => value.Length < 10;

                [AttachedProperty(DefaultValue = "", Coerce = nameof(CoerceName))]
                public static partial string GetName(AvaloniaObject obj);

                private static string? CoerceName(string? value) => value;

                [AttachedProperty(Coerce = nameof(CoerceTitle))]
                public static partial string? GetTitle(AvaloniaObject obj);

                private static string CoerceTitle(AvaloniaObject o, string value) => value;
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void TypeNamesDifferingOnlyInCaseEmitDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class TestElement : AvaloniaObject
            {
                [StyledProperty]
                public partial int Value { get; set; }
            }

            public partial class Testelement : AvaloniaObject
            {
                [StyledProperty]
                public partial int Value { get; set; }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Equal(["BTXP0302", "CS9248"], problems);
    }

    [Fact]
    public void TypeNamesDifferingOnlyInCaseAreShownWithOuterType()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class Outer
            {
                public partial class Testelement : AvaloniaObject
                {
                    [StyledProperty]
                    public partial int Value { get; set; }

                    [AttachedProperty]
                    public static partial int GetCount(AvaloniaObject element);
                }

                public partial class TestElement : AvaloniaObject
                {
                    [StyledProperty]
                    public partial int Value { get; set; }

                    [AttachedProperty]
                    public static partial int GetCount(AvaloniaObject element);
                }
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnostics(source);

        // Assert
        Assert.All(diagnostics, static x => Assert.Equal("BTXP0302", x.Id));
        Assert.Equal(
            [
                "[StyledProperty] type name differs only in case from another type, and its source is not generated. type=[Test.Outer.Testelement], other=[Test.Outer.TestElement]",
                "[AttachedProperty] type name differs only in case from another type, and its source is not generated. type=[Test.Outer.Testelement], other=[Test.Outer.TestElement]"
            ],
            diagnostics.Select(static x => x.GetMessage(CultureInfo.InvariantCulture)));
    }

    [Fact]
    public void ContainingTypesOfDifferentKindAreCompilerError()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class Outer
            {
                public partial class TestElement : AvaloniaObject
                {
                    [StyledProperty]
                    public partial int First { get; set; }

                    [AttachedProperty]
                    public static partial int GetSecond(AvaloniaObject element);
                }
            }

            public partial struct Outer
            {
                public partial class TestElement : AvaloniaObject
                {
                    [StyledProperty]
                    public partial int Third { get; set; }

                    [AttachedProperty]
                    public static partial int GetFourth(AvaloniaObject element);
                }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Equal(["CS0261", "CS9248", "CS8795"], problems);
    }

    [Fact]
    public void NamespaceAndTypeWithSameNameAreAllGenerated()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test
            {
                public partial class Outer
                {
                    public partial class TestElement : AvaloniaObject
                    {
                        [StyledProperty]
                        public partial int Value { get; set; }
                    }
                }
            }

            namespace Test.Outer
            {
                public partial class TestElement : AvaloniaObject
                {
                    [StyledProperty]
                    public partial int Value { get; set; }
                }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Equal(["CS0101"], problems);
    }

    [Fact]
    public void TypesDifferingOnlyInCaseAndNestingAreAllGenerated()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test.outer
            {
                public partial class TestElement : AvaloniaObject
                {
                    [StyledProperty]
                    public partial int Value { get; set; }

                    [AttachedProperty]
                    public static partial int GetCount(AvaloniaObject element);
                }
            }

            namespace Test
            {
                public partial class Outer
                {
                    public partial class TestElement : AvaloniaObject
                    {
                        [StyledProperty]
                        public partial int Value { get; set; }

                        [AttachedProperty]
                        public static partial int GetCount(AvaloniaObject element);
                    }
                }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void GeneratedFileNameSeparatesNestedTypeFromNamespace()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test.Data;

            public partial class Outer
            {
                public partial class Test_Element : AvaloniaObject
                {
                    [StyledProperty]
                    public partial int Value { get; set; }

                    [AttachedProperty]
                    public static partial int GetCount(AvaloniaObject element);
                }
            }
            """;

        // Act
        var names = GeneratorTestHelper.GetGeneratedFileNames(source);

        // Assert
        Assert.Contains("Test_Data_Outer+Test-Element.g.cs", names);
        Assert.Contains("Test_Data_Outer+Test-Element.Attached.g.cs", names);
    }

    // ------------------------------------------------------------
    // Output
    // ------------------------------------------------------------

    [Fact]
    public void GeneratedCodeCompilesWithCSharp13()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;
            using Avalonia.Data;

            namespace Test;

            public partial class TestElement : AvaloniaObject
            {
                [StyledProperty(DefaultValue = 0d, Inherits = true, DefaultBindingMode = BindingMode.TwoWay, EnableDataValidation = true, Coerce = nameof(CoerceScale), Validate = nameof(ValidateScale))]
                public partial double Scale { get; set; }

                [StyledProperty]
                public partial string? Text { get; set; }

                private double CoerceScale(double value) => value;

                private static bool ValidateScale(double value) => true;
            }

            public static partial class Attached
            {
                [AttachedProperty(DefaultValue = 0d, Inherits = true, DefaultBindingMode = BindingMode.TwoWay, Coerce = nameof(CoerceLevel), Validate = nameof(ValidateLevel))]
                public static partial double GetLevel(AvaloniaObject element);

                public static partial void SetLevel(AvaloniaObject element, double value);

                private static double CoerceLevel(double value) => value;

                private static bool ValidateLevel(double value) => true;
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIdsWithCSharp13(source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void UserCodeCompilesWithoutImplementationOutput()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Avalonia;

            namespace Test;

            public partial class TestElement : AvaloniaObject
            {
                [StyledProperty]
                public partial int Value { get; set; }
            }

            public static partial class Attached
            {
                [AttachedProperty]
                public static partial int GetCount(AvaloniaObject element);

                public static partial void SetCount(AvaloniaObject element, int value);
            }

            public static class Program
            {
                public static object[] Run() => [TestElement.ValueProperty, Attached.CountProperty];
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIdsWithoutImplementationOutput(source);

        // Assert
        Assert.Empty(problems);
    }
}
