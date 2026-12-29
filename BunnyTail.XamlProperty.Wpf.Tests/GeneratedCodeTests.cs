namespace BunnyTail.XamlProperty;

using System.Globalization;
using System.Reflection;
using System.Windows;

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
            using System.Windows;

            namespace Test;

            public partial class BaseElement : DependencyObject
            {
                [DependencyProperty]
                public virtual partial string? Title { get; set; }

                public int Tag { get; set; }
            }

            public partial class TestElement : BaseElement
            {
                [DependencyProperty]
                partial string? Caption { get; set; }

                [DependencyProperty]
                public sealed override partial string? Title { get; set; }

                [DependencyProperty]
                public required partial string Header { get; set; }

                [DependencyProperty]
                public new partial int Tag { get; set; }

                [DependencyProperty]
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
            using System.Windows;

            namespace Test;

            public static partial class Attached
            {
                [AttachedProperty]
                public static partial int GetCount(this DependencyObject element);

                static partial void SetCount(this DependencyObject element, int value);

                [AttachedProperty]
                public static partial string? GetLabel(DependencyObject target);

                public static partial void SetLabel(DependencyObject target, string? value);
            }

            public partial struct AttachedHost
            {
                [AttachedProperty]
                public static partial int GetValue(DependencyObject obj);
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
            using System.Windows;

            public partial class TestElement : DependencyObject
            {
                [DependencyProperty]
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
            using System.Windows;

            namespace Test;

            public class RootElement : DependencyObject
            {
                public static readonly int LevelProperty = 1;

                private static int SizeProperty => 1;
            }

            public partial class BaseElement : RootElement
            {
                [DependencyProperty]
                private partial int Width { get; set; }

                [AttachedProperty]
                public static partial int GetScale(DependencyObject obj);
            }

            public partial class TestElement : BaseElement
            {
                [DependencyProperty]
                public partial int Level { get; set; }

                [DependencyProperty]
                public partial int Size { get; set; }

                [DependencyProperty]
                public partial int Width { get; set; }

                [AttachedProperty]
                public static new partial int GetScale(DependencyObject obj);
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
            using System.Windows;

            namespace Test;

            public partial class BaseElement : DependencyObject
            {
                [AttachedProperty]
                public static partial int GetLevel(DependencyObject obj);

                [DependencyProperty]
                public partial int Scale { get; set; }

                [AttachedProperty]
                private static partial int GetWidth(DependencyObject obj);

                [DependencyProperty]
                private partial int Size { get; set; }
            }

            public partial class TestElement : BaseElement
            {
                [DependencyProperty]
                public partial int Level { get; set; }

                [AttachedProperty]
                public static partial int GetScale(DependencyObject obj);

                [DependencyProperty]
                public partial int Width { get; set; }

                [AttachedProperty]
                public static partial int GetSize(DependencyObject obj);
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
            using System.Windows;
            using System.Windows.Controls;

            namespace Test;

            public partial class BaseElement : Control
            {
                [DependencyProperty]
                public new partial double MinWidth { get; set; }
            }

            public partial class TestElement : BaseElement
            {
                [DependencyProperty]
                public new partial double Width { get; set; }

                [AttachedProperty]
                public static partial double GetHeight(DependencyObject obj);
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
            using System.Windows;

            namespace Test;

            public static partial class Attached
            {
                [AttachedProperty]
                public static partial int GetCount(DependencyObject obj);

                static partial void SetCount(DependencyObject obj, string value);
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
                [DependencyProperty]
                public partial int Value { get; set; }
            }

            public partial record RecordHost
            {
                [DependencyProperty]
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
            using System.Windows;

            namespace Test;

            public partial class TestElement : DependencyObject
            {
                [DependencyProperty(DefaultValue = 1.5)]
                public partial int Truncated { get; set; }

                [DependencyProperty(DefaultValue = null)]
                public partial int NullForValue { get; set; }

                [DependencyProperty(DefaultValue = 1)]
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
            using System.Windows;

            namespace Test;

            public class Shape;

            public sealed class Circle : Shape;

            public partial class TestElement : DependencyObject
            {
                public static readonly Circle DefaultShape = new();

                public const int DefaultCount = 1;

                [DependencyProperty(DefaultValueMember = nameof(DefaultShape))]
                public partial Shape? Shape { get; set; }

                [DependencyProperty(DefaultValueMember = nameof(DefaultCount))]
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
            using System.Windows;

            namespace Test;

            public partial class TestElement : DependencyObject
            {
                private static readonly int DefaultCount = 1;

                private static readonly (int X, int Y) DefaultPair = (1, 2);

                [DependencyProperty(DefaultValueMember = nameof(DefaultCount))]
                public partial object? Tag { get; set; }

                [DependencyProperty(DefaultValueMember = nameof(DefaultCount))]
                public partial int? Count { get; set; }

                [DependencyProperty(DefaultValueMember = nameof(DefaultPair))]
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
            using System.Windows;

            namespace Test;

            public partial class TestElement : DependencyObject
            {
                private static readonly int DefaultCount = 1;

                private static readonly int? DefaultSize = 1;

                [DependencyProperty(DefaultValueMember = nameof(DefaultCount))]
                public partial long? Count { get; set; }

                [DependencyProperty(DefaultValueMember = nameof(DefaultSize))]
                public partial double? Size { get; set; }

                [AttachedProperty(DefaultValueMember = nameof(DefaultCount))]
                public static partial long? GetLevel(DependencyObject obj);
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
            using System.Windows;

            namespace Test;

            public partial class BaseElement : DependencyObject
            {
                protected int Adjust(int value) => value;
            }

            public partial class TestElement : BaseElement
            {
                public new Func<int, int> Adjust = static x => x;

                [DependencyProperty(Coerce = nameof(Adjust))]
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
            using System.Windows;

            namespace Test;

            public partial class TestElement : DependencyObject
            {
                [DependencyProperty(Coerce = nameof(Adjust))]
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
            using System.Windows;

            namespace Test;

            public partial class TestElement : DependencyObject
            {
                [DependencyProperty]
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
        var descriptors = typeof(DependencyPropertyGenerator).Assembly.GetType("BunnyTail.XamlProperty.Generator.Diagnostics", throwOnError: true)!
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
            using System.Windows;

            namespace Test;

            public partial class TestElement : DependencyObject
            {
                [DependencyProperty(PropertyChanged = "OnMissing")]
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
            using System.Windows;

            namespace Test;

            public static partial class Attached
            {
                [AttachedProperty(PropertyChanged = "OnLevelChanged", Coerce = "CoerceLevel", Validate = "ValidateLevel")]
                public static partial double GetLevel(DependencyObject obj);
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Equal(["BTXP0204", "BTXP0204", "BTXP0204"], problems);
    }

    [Fact]
    public void SameCallbackNotFoundEmitsDiagnosticOnce()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using System.Windows;

            namespace Test;

            public partial class TestElement : DependencyObject
            {
                [DependencyProperty(Coerce = "Missing", Validate = "Missing")]
                public partial int Value { get; set; }

                [AttachedProperty(Coerce = "Missing", Validate = "Missing")]
                public static partial int GetCount(DependencyObject obj);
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
            using System.Windows;

            namespace Test;

            public partial class TestElement : DependencyObject
            {
                [DependencyProperty(DefaultValue = "text")]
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
                using System.Windows;
                using Test.Defaults;
                using static Test.Defaults.Values;
                using D = Test.Defaults.Values;

                public partial class TestElement : DependencyObject
                {
                    [DependencyProperty(DefaultValueExpression = "Values.Answer")]
                    public partial int First { get; set; }

                    [DependencyProperty(DefaultValueExpression = "Answer")]
                    public partial int Second { get; set; }

                    [DependencyProperty(DefaultValueExpression = "D.Answer")]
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
                using System.Windows;
                using Test.First;

                public partial class TestElement : DependencyObject
                {
                    [DependencyProperty(DefaultValueExpression = "FirstValues.Answer")]
                    public partial int First { get; set; }
                }
            }

            namespace Test
            {
                using BunnyTail.XamlProperty;
                using Test.Second;

                public partial class TestElement
                {
                    [DependencyProperty(DefaultValueExpression = "SecondValues.Answer")]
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
                using System.Windows;
                using Test.Others;
                using D = Test.Defaults.Values;

                public partial class TestElement : DependencyObject
                {
                    [DependencyProperty]
                    public partial OtherKind First { get; set; }

                    [DependencyProperty(DefaultValueExpression = "D.Answer")]
                    public partial int Second { get; set; }

                    [AttachedProperty]
                    public static partial OtherKind GetThird(DependencyObject obj);

                    [AttachedProperty(DefaultValueExpression = "D.Answer")]
                    public static partial int GetFourth(DependencyObject obj);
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
                using System.Windows;
                using Test.Defaults;
                using D = Test.Defaults.Values;

                public static partial class Host
                {
                    [AttachedProperty(DefaultValueExpression = "Values.Answer")]
                    public static partial int GetLevel(DependencyObject obj);

                    [AttachedProperty(DefaultValueExpression = "D.Answer")]
                    public static partial int GetOther(DependencyObject obj);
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
            using System.Windows;

            namespace Test;

            public partial class TestElement : DependencyObject
            {
                [DependencyProperty(DefaultValueExpression = "\"text\"")]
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
            using System.Windows;

            namespace Test;

            public sealed class Holder
            {
                public int Size { get; init; }

                public Holder(int size)
                {
                    Size = size;
                }
            }

            public partial class TestElement : DependencyObject
            {
                [DependencyProperty(DefaultValueExpression = "Level")]
                public partial int First { get; set; }

                [DependencyProperty(DefaultValueExpression = "this.Level")]
                public partial int Second { get; set; }

                [DependencyProperty(DefaultValueExpression = "Twice(Level)")]
                public partial int Third { get; set; }

                [DependencyProperty(DefaultValueExpression = "Create()")]
                public partial int Fourth { get; set; }

                [DependencyProperty(DefaultValueExpression = "new Holder(Level)")]
                public partial Holder Fifth { get; set; }

                [DependencyProperty(DefaultValueExpression = "new(1) { Size = Level }")]
                public partial Holder Sixth { get; set; }

                [DependencyProperty(DefaultValueExpression = "[Level]")]
                public partial int[] Seventh { get; set; }

                [DependencyProperty(DefaultValueExpression = "count")]
                public partial int Eighth { get; set; }

                [DependencyProperty(DefaultValueExpression = "new Holder(1) { Size = Level }")]
                public partial Holder Ninth { get; set; }

                [DependencyProperty(DefaultValueExpression = "nameof(this.Level)")]
                public partial string Tenth { get; set; }

                [DependencyProperty(DefaultValueExpression = "-Level")]
                public partial int Eleventh { get; set; }

                [DependencyProperty(DefaultValueExpression = "new(Level)")]
                public partial Holder Twelfth { get; set; }

                [DependencyProperty(DefaultValueExpression = "TestElement.Level")]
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
            using System.Windows;

            namespace Test;

            public sealed class Holder
            {
                public int Size { get; init; }

                public Holder(int size)
                {
                    Size = size;
                }
            }

            public partial class TestElement : DependencyObject
            {
                [AttachedProperty(DefaultValueExpression = "Level")]
                public static partial int GetFirst(DependencyObject obj);

                [AttachedProperty(DefaultValueExpression = "this.Level")]
                public static partial int GetSecond(DependencyObject obj);

                [AttachedProperty(DefaultValueExpression = "Twice(Level)")]
                public static partial int GetThird(DependencyObject obj);

                [AttachedProperty(DefaultValueExpression = "Create()")]
                public static partial int GetFourth(DependencyObject obj);

                [AttachedProperty(DefaultValueExpression = "new Holder(Level)")]
                public static partial Holder GetFifth(DependencyObject obj);

                [AttachedProperty(DefaultValueExpression = "new(1) { Size = Level }")]
                public static partial Holder GetSixth(DependencyObject obj);

                [AttachedProperty(DefaultValueExpression = "[Level]")]
                public static partial int[] GetSeventh(DependencyObject obj);

                [AttachedProperty(DefaultValueExpression = "count")]
                public static partial int GetEighth(DependencyObject obj);

                [AttachedProperty(DefaultValueExpression = "new Holder(1) { Size = Level }")]
                public static partial Holder GetNinth(DependencyObject obj);

                [AttachedProperty(DefaultValueExpression = "nameof(this.Level)")]
                public static partial string GetTenth(DependencyObject obj);

                [AttachedProperty(DefaultValueExpression = "-Level")]
                public static partial int GetEleventh(DependencyObject obj);

                [AttachedProperty(DefaultValueExpression = "new(Level)")]
                public static partial Holder GetTwelfth(DependencyObject obj);

                [AttachedProperty(DefaultValueExpression = "TestElement.Level")]
                public static partial int GetThirteenth(DependencyObject obj);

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
            using System.Windows;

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

            public partial class TestElement : DependencyObject
            {
                [DependencyProperty(DefaultValueExpression = "Limit.Missing")]
                public partial int First { get; set; }

                [DependencyProperty(DefaultValueExpression = "Holder.Twice(\"text\")")]
                public partial int Second { get; set; }

                [DependencyProperty(DefaultValueExpression = "Holder.Hidden")]
                public partial int Third { get; set; }

                [DependencyProperty(DefaultValueExpression = "new Holder()")]
                public partial Holder Fourth { get; set; }

                [DependencyProperty(DefaultValueExpression = "Limit")]
                public partial byte Fifth { get; set; }

                [DependencyProperty(DefaultValueExpression = "1 +")]
                public partial int Sixth { get; set; }

                [DependencyProperty(DefaultValueExpression = "new(System.DateTime.Now)")]
                public partial System.DateTime? Seventh { get; set; }

                [DependencyProperty(DefaultValueExpression = "Holder.WriteOnly")]
                public partial int Eighth { get; set; }

                [DependencyProperty(DefaultValueExpression = "1)")]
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
            using System.Windows;

            namespace Test;

            public partial class TestElement : DependencyObject
            {
                [DependencyProperty(DefaultValueExpression = "nameof(Level)")]
                public partial string First { get; set; }

                [DependencyProperty(DefaultValueExpression = "checked(Limit + 1)")]
                public partial int Second { get; set; }

                [DependencyProperty(DefaultValueExpression = "Limit switch { 1 => 2, _ => 3 }")]
                public partial int Third { get; set; }

                [DependencyProperty(DefaultValueExpression = "Limit is var x ? x : 0")]
                public partial int Fourth { get; set; }

                [DependencyProperty(DefaultValueExpression = "int.TryParse(\"1\", out var x) ? x : 0")]
                public partial int Fifth { get; set; }

                [DependencyProperty(DefaultValueExpression = "() => { int Next() => Limit; return Next(); }")]
                public partial System.Func<int> Sixth { get; set; }

                [DependencyProperty(DefaultValueExpression = "Twice")]
                public partial System.Func<int, int> Seventh { get; set; }

                [DependencyProperty(DefaultValueExpression = "nameof(TestElement.Level)")]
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
            using System.Windows;

            namespace Test;

            public partial class TestElement : DependencyObject
            {
                [AttachedProperty(DefaultValueExpression = "nameof(Level)")]
                public static partial string GetFirst(DependencyObject obj);

                [AttachedProperty(DefaultValueExpression = "checked(Limit + 1)")]
                public static partial int GetSecond(DependencyObject obj);

                [AttachedProperty(DefaultValueExpression = "Limit switch { 1 => 2, _ => 3 }")]
                public static partial int GetThird(DependencyObject obj);

                [AttachedProperty(DefaultValueExpression = "Limit is var x ? x : 0")]
                public static partial int GetFourth(DependencyObject obj);

                [AttachedProperty(DefaultValueExpression = "int.TryParse(\"1\", out var x) ? x : 0")]
                public static partial int GetFifth(DependencyObject obj);

                [AttachedProperty(DefaultValueExpression = "() => { int Next() => Limit; return Next(); }")]
                public static partial System.Func<int> GetSixth(DependencyObject obj);

                [AttachedProperty(DefaultValueExpression = "Twice")]
                public static partial System.Func<int, int> GetSeventh(DependencyObject obj);

                [AttachedProperty(DefaultValueExpression = "nameof(TestElement.Level)")]
                public static partial string GetEighth(DependencyObject obj);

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
            using System.Windows;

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

            public partial class TestElement : DependencyObject
            {
                [DependencyProperty(DefaultValueExpression = "Limit")]
                public partial byte First { get; set; }

                [DependencyProperty(DefaultValueExpression = "Twice(1)")]
                public partial long Second { get; set; }

                [DependencyProperty(DefaultValueExpression = "Holder.Dynamic")]
                public partial int Third { get; set; }

                [DependencyProperty(DefaultValueExpression = "new(1)")]
                public partial Holder Fourth { get; set; }

                [DependencyProperty(DefaultValueExpression = "new Holder(Limit)")]
                public partial object Fifth { get; set; }

                [DependencyProperty(DefaultValueExpression = "new(1) { Size = 2 }")]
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
            using System.Windows;

            namespace Test;

            public sealed class Holder
            {
                public int Size { get; init; }

                public Holder(int size)
                {
                    Size = size;
                }
            }

            public partial class TestElement : DependencyObject
            {
                [DependencyProperty(DefaultValueExpression = "new Holder(Other.Number)")]
                public partial Holder First { get; set; }

                [DependencyProperty(DefaultValueExpression = "new Other()")]
                public partial Other Second { get; set; }

                [DependencyProperty(DefaultValueExpression = "[new Holder(Other.Number)]")]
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
            using System.Windows;

            namespace Test;

            public sealed class Holder
            {
                public int Size { get; init; }

                public Holder(int size)
                {
                    Size = size;
                }
            }

            public partial class TestElement : DependencyObject
            {
                [AttachedProperty(DefaultValueExpression = "new Holder(Other.Number)")]
                public static partial Holder GetFirst(DependencyObject obj);

                [AttachedProperty(DefaultValueExpression = "new Other()")]
                public static partial Other GetSecond(DependencyObject obj);

                [AttachedProperty(DefaultValueExpression = "[new Holder(Other.Number)]")]
                public static partial Holder[] GetThird(DependencyObject obj);

                [AttachedProperty(DefaultValueExpression = "Other.Number")]
                public static partial int GetFourth(DependencyObject obj);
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
            using System.Windows;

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

            public partial class TestElement : DependencyObject
            {
                [DependencyProperty(DefaultValueExpression = "Settings.Default")]
                public partial Settings First { get; set; }

                [DependencyProperty(DefaultValueExpression = "new Settings(1)")]
                public partial Settings Second { get; set; }

                [DependencyProperty(DefaultValueExpression = "Settings.Create(\"text\")")]
                public partial Settings Third { get; set; }

                [DependencyProperty(DefaultValueExpression = "1")]
                public partial Settings Fourth { get; set; }

                [DependencyProperty(DefaultValueExpression = "new() { Size = 1 }")]
                public partial Settings Fifth { get; set; }

                [DependencyProperty(DefaultValueExpression = "new Settings().Size")]
                public partial int Sixth { get; set; }

                [DependencyProperty(DefaultValueExpression = "Settings.Matrix")]
                public partial int[,] Seventh { get; set; }

                [DependencyProperty(DefaultValueExpression = "OtherSize")]
                public partial int Eighth { get; set; }

                [DependencyProperty(DefaultValueExpression = "1.Twice()")]
                public partial int Ninth { get; set; }

                [DependencyProperty(DefaultValueExpression = "new Settings()")]
                public partial int Tenth { get; set; }

                [DependencyProperty(DefaultValueExpression = "DerivedSettings.Default")]
                public partial Settings Eleventh { get; set; }

                [DependencyProperty(DefaultValueExpression = "[1, 2]")]
                public partial Settings[] Twelfth { get; set; }

                [DependencyProperty(DefaultValueExpression = "[1, 2]")]
                public partial System.Collections.Generic.List<Settings> Thirteenth { get; set; }

                [DependencyProperty(DefaultValueExpression = "Values.Current")]
                public partial object Fourteenth { get; set; }

                [DependencyProperty(DefaultValueExpression = "Pair.Size")]
                public partial int Fifteenth { get; set; }

                [DependencyProperty(DefaultValueExpression = "new Settings().Scale(\"text\")")]
                public partial int Sixteenth { get; set; }

                [DependencyProperty(DefaultValueExpression = "((dynamic)Other.Default).Size")]
                public partial int Seventeenth { get; set; }

                [DependencyProperty(DefaultValueExpression = "new Box { Size = OtherSize }")]
                public partial Box Eighteenth { get; set; }

                [DependencyProperty(DefaultValueExpression = "Values.Both")]
                public partial (int, int) Nineteenth { get; set; }
            }

            public partial class SameNameElement : DependencyObject
            {
                [DependencyProperty(DefaultValueExpression = "Settings.Default")]
                public partial Settings Settings { get; set; }

                [DependencyProperty(DefaultValueExpression = "Settings.Create(\"text\")")]
                public partial Settings Created { get; set; }

                [DependencyProperty(DefaultValueExpression = "Settings.Create")]
                public partial System.Func<string, Settings> Factory { get; set; }

                [DependencyProperty(DefaultValueExpression = "Other.Default")]
                public partial Other Other { get; set; }

                [DependencyProperty(DefaultValueExpression = "Other.Number")]
                public partial int Number { get; set; }
            }

            #nullable enable
            public partial class NullableElement : DependencyObject
            {
                [DependencyProperty(DefaultValueExpression = "Other.Number")]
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
            using System.Windows;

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

            public partial class TestElement : DependencyObject
            {
                [DependencyProperty(DefaultValueExpression = "Holder.Missing")]
                public partial int First { get; set; }

                [DependencyProperty(DefaultValueExpression = "Holder.Missing.Length")]
                public partial int Second { get; set; }

                [DependencyProperty(DefaultValueExpression = "Holder.Create().Missing")]
                public partial int Third { get; set; }

                [DependencyProperty(DefaultValueExpression = "int.Missing()")]
                public partial int Fourth { get; set; }

                [DependencyProperty(DefaultValueExpression = "new Holder(1) { Missing = 1 }")]
                public partial Holder Fifth { get; set; }

                [DependencyProperty(DefaultValueExpression = "new(1) { Child = { Missing = 1 } }")]
                public partial Holder Sixth { get; set; }

                [DependencyProperty(DefaultValueExpression = "new Holder(missing: 1)")]
                public partial Holder Seventh { get; set; }

                [DependencyProperty(DefaultValueExpression = "Settings.GetHashCode()")]
                public partial int Eighth { get; set; }

                [DependencyProperty(DefaultValueExpression = "new Holder(1) is { Missing: 1 }")]
                public partial bool Ninth { get; set; }

                [DependencyProperty(DefaultValueExpression = "nameof(Holder)")]
                public partial int Tenth { get; set; }

                [DependencyProperty(DefaultValueExpression = "Holder.Create()[\"text\"]")]
                public partial int Eleventh { get; set; }

                [DependencyProperty(DefaultValueExpression = "Mode.ToString()")]
                public partial string Twelfth { get; set; }

                [DependencyProperty(DefaultValueExpression = "Mode.Missing")]
                public partial Mode Mode { get; set; }

                [DependencyProperty(DefaultValueExpression = "new Holder.Missing()")]
                public partial object Fourteenth { get; set; }

                [DependencyProperty(DefaultValueExpression = "Current.Missing")]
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
            using System.Windows;

            namespace Test;

            public partial class TestElement : DependencyObject
            {
                [DependencyProperty(DefaultValueExpression = "Missing")]
                public partial int First { get; set; }

                [DependencyProperty(DefaultValueExpression = "Other.Number")]
                public partial string Second { get; set; }

                [DependencyProperty(DefaultValueExpression = "Twice(\"text\")")]
                public partial int Third { get; set; }

                [DependencyProperty(DefaultValueExpression = "null")]
                public partial Others.OtherKind Fourth { get; set; }

                private static int Twice(int value) => value * 2;
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source, OtherTypes.Source);

        // Assert
        Assert.Equal(["CS0103", "CS0029", "CS1503", "CS0037"], problems);
    }

    [Fact]
    public void DefaultValueExpressionUsesUsingsOfGeneratedNamespace()
    {
        // Arrange
        const string source =
            """
            global using Number = System.Int32;
            using BunnyTail.XamlProperty;
            using System.Windows;
            using Test.Others;
            using static Test.Others.OtherValues;
            using Kind = Test.Others.OtherKind;
            using KindList = System.Collections.Generic.List<Test.Others.OtherKind>;

            namespace Sample;

            public partial class SampleElement : DependencyObject
            {
                [DependencyProperty(DefaultValueExpression = "OtherKind.Second")]
                public partial OtherKind First { get; set; }

                [DependencyProperty(DefaultValueExpression = "Answer")]
                public partial int Second { get; set; }

                [DependencyProperty(DefaultValueExpression = "(int)Kind.Second")]
                public partial int Third { get; set; }

                [DependencyProperty(DefaultValueExpression = "new KindList()")]
                public partial System.Collections.Generic.List<OtherKind> Fourth { get; set; }

                [DependencyProperty(DefaultValueExpression = "Number.MaxValue")]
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
                using System.Windows;
                using Test.Defaults;

                public partial class TestElement : DependencyObject
                {
                    [DependencyProperty(DefaultValueExpression = "Values.Answer")]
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
            using System.Windows;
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
                public partial class TestElement : DependencyObject
                {
                    [DependencyProperty(DefaultValueExpression = "Values.Answer")]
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
                    using System.Windows;

                    public partial class TestElement : DependencyObject
                    {
                        [DependencyProperty(DefaultValueExpression = "Values.Answer")]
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
            using System.Windows;
            using Test.Others;

            namespace Sample;

            public partial class SampleElement : DependencyObject
            {
                [DependencyProperty]
                public partial OtherKind Kind { get; set; }
            }

            public class Box<T>
            {
                public class Item
                {
                }
            }

            public partial class ArrayElement : DependencyObject
            {
                [DependencyProperty]
                public partial OtherKind[] Kinds { get; set; }
            }

            public partial class ListElement : DependencyObject
            {
                [DependencyProperty]
                public partial System.Collections.Generic.List<OtherKind> Kinds { get; set; }
            }

            public partial class ItemElement : DependencyObject
            {
                [DependencyProperty]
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
            using System.Windows;
            using Test.Others;

            namespace Sample;

            public static partial class Host
            {
                [AttachedProperty]
                public static partial OtherKind GetKind(DependencyObject obj);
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
                using System.Windows;
                using Test.Others;
                using Item = System.String;

                public partial class SampleElement : DependencyObject
                {
                    [DependencyProperty]
                    public partial OtherKind First { get; set; }

                    [AttachedProperty]
                    public static partial OtherKind GetSecond(DependencyObject obj);
                }
            }

            namespace Sample
            {
                using BunnyTail.XamlProperty;
                using System.Windows;
                using Test.Others;
                using Item = System.Object;

                public partial class SampleElement
                {
                    [DependencyProperty]
                    public partial OtherKind Third { get; set; }

                    [AttachedProperty]
                    public static partial OtherKind GetFourth(DependencyObject obj);
                }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source, OtherTypes.Source);

        // Assert
        Assert.Empty(problems);
    }

    [Fact]
    public void PropertyTypeNotAllowedInTypeOfIsRegistered()
    {
        // Arrange
        const string source =
            """
            #nullable enable
            using BunnyTail.XamlProperty;
            using System.Windows;

            namespace Test;

            public partial class TestElement : DependencyObject
            {
                [DependencyProperty]
                public partial dynamic First { get; set; }

                [DependencyProperty]
                public partial Other? Second { get; set; }

                [DependencyProperty]
                public partial Others.OtherKind? Third { get; set; }

                [AttachedProperty]
                public static partial dynamic GetFourth(DependencyObject obj);

                [AttachedProperty]
                public static partial Other? GetFifth(DependencyObject obj);

                [AttachedProperty]
                public static partial Others.OtherKind? GetSixth(DependencyObject obj);
            }
            """;

        // Act
        var type = GeneratorTestHelper.LoadAssembly(source, OtherTypes.Source).GetType("Test.TestElement")!;

        // Assert
        Assert.Equal("System.Object", GetPropertyTypeName(type, "FirstProperty"));
        Assert.Equal("Test.Other", GetPropertyTypeName(type, "SecondProperty"));
        Assert.Equal("System.Nullable`1[Test.Others.OtherKind]", GetPropertyTypeName(type, "ThirdProperty"));
        Assert.Equal("System.Object", GetPropertyTypeName(type, "FourthProperty"));
        Assert.Equal("Test.Other", GetPropertyTypeName(type, "FifthProperty"));
        Assert.Equal("System.Nullable`1[Test.Others.OtherKind]", GetPropertyTypeName(type, "SixthProperty"));
    }

    private static string GetPropertyTypeName(Type type, string fieldName) =>
        ((DependencyProperty)type.GetField(fieldName)!.GetValue(null)!).PropertyType.ToString();

    [Fact]
    public void DefaultValueMemberUsingGeneratedTypeIsAccepted()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using System.Windows;

            namespace Test;

            public partial class TestElement : DependencyObject
            {
                [DependencyProperty(DefaultValueMember = nameof(DefaultNumber))]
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
            using System.Windows;

            namespace Test;

            public partial class TestElement : DependencyObject
            {
                public static readonly string LevelProperty = "x";

                [DependencyProperty]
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
            using System.Windows;

            namespace Test;

            public partial class TestElement : DependencyObject
            {
                [DependencyProperty]
                public partial int Level { get; set; }

                [AttachedProperty]
                public static partial int GetLevel(DependencyObject obj);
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
            using System.Windows;

            namespace Test;

            public partial class TestElement : DependencyObject
            {
                [DependencyProperty]
                public partial int Level { get; set; }
            }
            """;

        const string addedSource =
            """
            using BunnyTail.XamlProperty;
            using System.Windows;

            namespace Test;

            public partial class TestElement
            {
                [AttachedProperty]
                public static partial int GetLevel(DependencyObject obj);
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
            using System.Windows;

            namespace Test;

            public partial class TestElement : DependencyObject
            {
                [DependencyProperty(Coerce = nameof(baseValue))]
                public partial int Value { get; set; }

            #pragma warning disable IDE1006
                private static int baseValue(int x) => x;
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
            using System.Windows;

            namespace Test;

            public partial class TestElement : DependencyObject
            {
                [DependencyProperty(PropertyChanged = nameof(@event), Coerce = nameof(@object), Validate = nameof(@is))]
                public partial int Level { get; set; }

                [DependencyProperty(PropertyChanged = nameof(@continue), Coerce = nameof(@checked), Validate = nameof(@in))]
                public partial int Count { get; set; }

                [DependencyProperty(PropertyChanged = nameof(@new), Coerce = nameof(@fixed))]
                public partial int Size { get; set; }

                private static void @event(DependencyObject d, DependencyPropertyChangedEventArgs e)
                {
                }

                private void @continue()
                {
                }

                private void @new(int oldValue, int newValue)
                {
                }

                private static object @object(DependencyObject d, object baseValue) => baseValue;

                private int @checked(int value) => value;

                private static int @fixed(int value) => value;

                private static bool @is(object value) => true;

                private static bool @in(int value) => true;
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
            using System.Windows;

            namespace Test;

            public static partial class Attached
            {
                [AttachedProperty(PropertyChanged = nameof(@event), Coerce = nameof(@object), Validate = nameof(@is))]
                public static partial int GetLevel(DependencyObject obj);

                [AttachedProperty(Coerce = nameof(@checked), Validate = nameof(@fixed))]
                public static partial int GetCount(DependencyObject obj);

                private static void @event(DependencyObject d, DependencyPropertyChangedEventArgs e)
                {
                }

                private static object @object(DependencyObject d, object baseValue) => baseValue;

                private static bool @is(object value) => true;

                private static int @checked(int value) => value;

                private static bool @fixed(int value) => true;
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
            using System.Windows;

            namespace Test;

            public partial class TestElement : DependencyObject
            {
                private static readonly int @default = 1;

                [DependencyProperty(DefaultValueMember = nameof(@default))]
                public partial int Level { get; set; }
            }

            public static partial class Attached
            {
                private static readonly int @fixed = 1;

                [AttachedProperty(DefaultValueMember = nameof(@fixed))]
                public static partial int GetLevel(DependencyObject obj);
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
            using System.Windows;

            namespace Test;

            public class BaseElement : DependencyObject
            {
                protected void OnValueChanged(int oldValue, int newValue)
                {
                }
            }

            public partial class TestElement : BaseElement
            {
                private void OnValueChanged(string reason)
                {
                }

                [DependencyProperty(PropertyChanged = nameof(OnValueChanged))]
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
            using System.Windows;

            namespace Test;

            public class HostBase
            {
                protected static void OnLevelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
                {
                }

                protected static int CoerceLevel(int value) => value;

                protected static bool ValidateLevel(int value) => true;
            }

            public partial class Host : HostBase
            {
                [AttachedProperty(PropertyChanged = nameof(OnLevelChanged), Coerce = nameof(CoerceLevel), Validate = nameof(ValidateLevel))]
                public static partial int GetLevel(DependencyObject obj);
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
            using System.Windows;

            namespace Test;

            public partial class Host
            {
                [AttachedProperty(Coerce = nameof(CoerceLevel))]
                public static partial int GetLevel(DependencyObject obj);

                private static object CoerceLevel(DependencyObject d, object baseValue) => baseValue;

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
            using System.Windows;

            namespace Test;

            public class HostBase
            {
                protected static readonly int DefaultLevel = 1;
            }

            public partial class Host : HostBase
            {
                [AttachedProperty(DefaultValueMember = nameof(DefaultLevel))]
                public static partial int GetLevel(DependencyObject obj);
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
            using System.Windows;

            namespace Test;

            public class BaseElement : DependencyObject
            {
                protected static readonly int DefaultLevel = 1;

                protected static readonly int DefaultSize = 1;
            }

            public partial class TestElement : BaseElement
            {
                protected static new readonly string DefaultLevel = "1";

                protected static new int DefaultSize() => 1;

                protected static int DefaultSize(int value) => value;

                [DependencyProperty(DefaultValueMember = nameof(DefaultLevel))]
                public partial int Level { get; set; }

                [AttachedProperty(DefaultValueMember = nameof(DefaultSize))]
                public static partial int GetSize(DependencyObject obj);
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
            using System.Windows;

            namespace Test;

            public class RootElement : DependencyObject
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
                [DependencyProperty(DefaultValueMember = nameof(DefaultLevel))]
                public partial int Level { get; set; }

                [AttachedProperty(DefaultValueMember = "DefaultSize")]
                public static partial int GetSize(DependencyObject obj);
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
            using System.Windows;

            namespace Test;

            public partial class TestElement : DependencyObject
            {
                private readonly int defaultLevel = 1;

                private int DefaultCount => 1;

                private static int DefaultSize { set => _ = value; }

                private static int DefaultDepth() => 1;

                [DependencyProperty(DefaultValueMember = nameof(defaultLevel))]
                public partial int Level { get; set; }

                [DependencyProperty(DefaultValueMember = nameof(DefaultCount))]
                public partial int Count { get; set; }

                [DependencyProperty(DefaultValueMember = nameof(DefaultSize))]
                public partial int Size { get; set; }

                [DependencyProperty(DefaultValueMember = nameof(DefaultDepth))]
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
            using System.Windows;

            namespace Test;

            file partial class TestElement : DependencyObject
            {
                [DependencyProperty]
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
            using System.Windows;

            namespace Test;

            public class NotPartialOuter
            {
                public partial class TestElement : DependencyObject
                {
                    [DependencyProperty]
                    public partial int Value { get; set; }
                }
            }

            file partial class FileLocalOuter
            {
                public partial class TestElement : DependencyObject
                {
                    [DependencyProperty]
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
            using System.Windows;

            namespace Test;

            public static class Host
            {
                [AttachedProperty]
                public static partial int GetLevel(DependencyObject obj);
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
            using System.Windows;

            namespace Test;

            public static class Host
            {
                [AttachedProperty]
                public static partial int Level(DependencyObject obj);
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
            using System.Windows;

            namespace Test;

            public static partial class Focus
            {
                [AttachedProperty]
                public static partial bool GetSuppress(DependencyObject obj);

                public static partial void SetSuppress(DependencyObject obj, int value);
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
            using System.Windows;

            namespace Test;

            public static partial class Refs
            {
                [AttachedProperty]
                public static partial ref int GetLevel(DependencyObject obj);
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
            using System.Windows;

            namespace Test;

            public static partial class Labels
            {
                [AttachedProperty]
                public static partial string GetText(DependencyObject? obj);

                public static partial void SetText(DependencyObject? obj, string? value);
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
            using System.Windows;

            namespace Test;

            public partial class TestElement : DependencyObject
            {
                [DependencyProperty(Coerce = nameof(CoerceValue))]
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
    public void TypeNamesDifferingOnlyInCaseEmitDiagnostic()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using System.Windows;

            namespace Test;

            public partial class TestElement : DependencyObject
            {
                [DependencyProperty]
                public partial int Value { get; set; }
            }

            public partial class Testelement : DependencyObject
            {
                [DependencyProperty]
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
            using System.Windows;

            namespace Test;

            public partial class Outer
            {
                public partial class Testelement : DependencyObject
                {
                    [DependencyProperty]
                    public partial int Value { get; set; }

                    [AttachedProperty]
                    public static partial int GetCount(DependencyObject element);
                }

                public partial class TestElement : DependencyObject
                {
                    [DependencyProperty]
                    public partial int Value { get; set; }

                    [AttachedProperty]
                    public static partial int GetCount(DependencyObject element);
                }
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnostics(source);

        // Assert
        Assert.All(diagnostics, static x => Assert.Equal("BTXP0302", x.Id));
        Assert.Equal(
            [
                "[DependencyProperty] type name differs only in case from another type, and its source is not generated. type=[Test.Outer.Testelement], other=[Test.Outer.TestElement]",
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
            using System.Windows;

            namespace Test;

            public partial class Outer
            {
                public partial class TestElement : DependencyObject
                {
                    [DependencyProperty]
                    public partial int First { get; set; }

                    [AttachedProperty]
                    public static partial int GetSecond(DependencyObject element);
                }
            }

            public partial struct Outer
            {
                public partial class TestElement : DependencyObject
                {
                    [DependencyProperty]
                    public partial int Third { get; set; }

                    [AttachedProperty]
                    public static partial int GetFourth(DependencyObject element);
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
            using System.Windows;

            namespace Test
            {
                public partial class Outer
                {
                    public partial class TestElement : DependencyObject
                    {
                        [DependencyProperty]
                        public partial int Value { get; set; }
                    }
                }
            }

            namespace Test.Outer
            {
                public partial class TestElement : DependencyObject
                {
                    [DependencyProperty]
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
            using System.Windows;

            namespace Test.outer
            {
                public partial class TestElement : DependencyObject
                {
                    [DependencyProperty]
                    public partial int Value { get; set; }

                    [AttachedProperty]
                    public static partial int GetCount(DependencyObject element);
                }
            }

            namespace Test
            {
                public partial class Outer
                {
                    public partial class TestElement : DependencyObject
                    {
                        [DependencyProperty]
                        public partial int Value { get; set; }

                        [AttachedProperty]
                        public static partial int GetCount(DependencyObject element);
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
            using System.Windows;

            namespace Test.Data;

            public partial class Outer
            {
                public partial class Test_Element : DependencyObject
                {
                    [DependencyProperty]
                    public partial int Value { get; set; }

                    [AttachedProperty]
                    public static partial int GetCount(DependencyObject element);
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
            using System.Windows;

            namespace Test;

            public partial class TestElement : DependencyObject
            {
                [DependencyProperty(DefaultValue = 0d, Options = FrameworkPropertyMetadataOptions.AffectsMeasure, PropertyChanged = nameof(OnScaleChanged), Coerce = nameof(CoerceScale), Validate = nameof(ValidateScale))]
                public partial double Scale { get; set; }

                [DependencyProperty]
                public partial string? Text { get; set; }

                private void OnScaleChanged(double oldValue, double newValue)
                {
                }

                private double CoerceScale(double value) => value;

                private static bool ValidateScale(double value) => true;
            }

            public static partial class Attached
            {
                [AttachedProperty(DefaultValue = 0d, Options = FrameworkPropertyMetadataOptions.AffectsMeasure, PropertyChanged = nameof(OnLevelChanged), Coerce = nameof(CoerceLevel), Validate = nameof(ValidateLevel))]
                public static partial double GetLevel(DependencyObject element);

                public static partial void SetLevel(DependencyObject element, double value);

                private static void OnLevelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
                {
                }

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
            using System.Windows;

            namespace Test;

            public partial class TestElement : DependencyObject
            {
                [DependencyProperty]
                public partial int Value { get; set; }
            }

            public static partial class Attached
            {
                [AttachedProperty]
                public static partial int GetCount(DependencyObject element);

                public static partial void SetCount(DependencyObject element, int value);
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
