namespace BunnyTail.XamlProperty;

using System.Diagnostics.CodeAnalysis;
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class BaseElement : BindableObject
            {
                [BindableProperty]
                public virtual partial string? Title { get; set; }

                public int Tag { get; set; }
            }

            public partial class TestElement : BaseElement
            {
                [BindableProperty]
                partial string? Caption { get; set; }

                [BindableProperty]
                public sealed override partial string? Title { get; set; }

                [BindableProperty]
                public required partial string Header { get; set; }

                [BindableProperty]
                public new partial int Tag { get; set; }

                [BindableProperty]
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public static partial class Attached
            {
                [AttachedProperty]
                public static partial int GetCount(this BindableObject element);

                static partial void SetCount(this BindableObject element, int value);

                [AttachedProperty]
                public static partial string? GetLabel(BindableObject target);

                public static partial void SetLabel(BindableObject target, string? value);
            }

            public partial struct AttachedHost
            {
                [AttachedProperty]
                public static partial int GetValue(BindableObject obj);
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
            using Microsoft.Maui.Controls;

            public partial class TestElement : BindableObject
            {
                [BindableProperty]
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public class RootElement : BindableObject
            {
                public static readonly int LevelProperty = 1;

                private static int SizeProperty => 1;
            }

            public partial class BaseElement : RootElement
            {
                [BindableProperty]
                private partial int Width { get; set; }

                [AttachedProperty]
                public static partial int GetScale(BindableObject obj);
            }

            public partial class TestElement : BaseElement
            {
                [BindableProperty]
                public partial int Level { get; set; }

                [BindableProperty]
                public partial int Size { get; set; }

                [BindableProperty]
                public partial int Width { get; set; }

                [AttachedProperty]
                public static new partial int GetScale(BindableObject obj);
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class BaseElement : BindableObject
            {
                [AttachedProperty]
                public static partial int GetLevel(BindableObject obj);

                [BindableProperty]
                public partial int Scale { get; set; }

                [AttachedProperty]
                private static partial int GetWidth(BindableObject obj);

                [BindableProperty]
                private partial int Size { get; set; }
            }

            public partial class TestElement : BaseElement
            {
                [BindableProperty]
                public partial int Level { get; set; }

                [AttachedProperty]
                public static partial int GetScale(BindableObject obj);

                [BindableProperty]
                public partial int Width { get; set; }

                [AttachedProperty]
                public static partial int GetSize(BindableObject obj);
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class BaseElement : View
            {
                [BindableProperty]
                public new partial double MinimumWidthRequest { get; set; }
            }

            public partial class TestElement : BaseElement
            {
                [BindableProperty]
                public new partial double WidthRequest { get; set; }

                [AttachedProperty]
                public static partial double GetHeightRequest(BindableObject obj);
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public static partial class Attached
            {
                [AttachedProperty]
                public static partial int GetCount(BindableObject obj);

                static partial void SetCount(BindableObject obj, string value);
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
                [BindableProperty]
                public partial int Value { get; set; }
            }

            public partial record RecordHost
            {
                [BindableProperty]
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty(DefaultValue = 1.5)]
                public partial int Truncated { get; set; }

                [BindableProperty(DefaultValue = null)]
                public partial int NullForValue { get; set; }

                [BindableProperty(DefaultValue = 1)]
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public class Shape;

            public sealed class Circle : Shape;

            public partial class TestElement : BindableObject
            {
                public static readonly Circle DefaultShape = new();

                public const int DefaultCount = 1;

                [BindableProperty(DefaultValueMember = nameof(DefaultShape))]
                public partial Shape? Shape { get; set; }

                [BindableProperty(DefaultValueMember = nameof(DefaultCount))]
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                private static readonly int DefaultCount = 1;

                private static readonly (int X, int Y) DefaultPair = (1, 2);

                [BindableProperty(DefaultValueMember = nameof(DefaultCount))]
                public partial object? Tag { get; set; }

                [BindableProperty(DefaultValueMember = nameof(DefaultCount))]
                public partial int? Count { get; set; }

                [BindableProperty(DefaultValueMember = nameof(DefaultPair))]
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                private static readonly int DefaultCount = 1;

                private static readonly int? DefaultSize = 1;

                [BindableProperty(DefaultValueMember = nameof(DefaultCount))]
                public partial long? Count { get; set; }

                [BindableProperty(DefaultValueMember = nameof(DefaultSize))]
                public partial double? Size { get; set; }

                [AttachedProperty(DefaultValueMember = nameof(DefaultCount))]
                public static partial long? GetLevel(BindableObject obj);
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class BaseElement : BindableObject
            {
                protected int Adjust(int value) => value;
            }

            public partial class TestElement : BaseElement
            {
                public new Func<int, int> Adjust = static x => x;

                [BindableProperty(Coerce = nameof(Adjust))]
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty(Coerce = nameof(Adjust))]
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
        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal("BTXP0002", diagnostic.Id);
        Assert.True(diagnostic.Location.IsInSource);
        Assert.Equal("Text", diagnostic.Location.SourceTree.GetText(TestContext.Current.CancellationToken).ToString(diagnostic.Location.SourceSpan));
    }

    [Fact]
    public void ErrorsCannotBeSuppressed()
    {
        // Arrange
        var descriptors = typeof(BindablePropertyGenerator).Assembly.GetType("BunnyTail.XamlProperty.Generator.Diagnostics", throwOnError: true)!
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty(PropertyChanged = "OnMissing")]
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public static partial class Attached
            {
                [AttachedProperty(PropertyChanged = nameof(OnLevelChanged), PropertyChanging = "OnLevelChanging", Coerce = "CoerceLevel", Validate = "ValidateLevel")]
                public static partial double GetLevel(BindableObject obj);

                [AttachedProperty(PropertyChanged = "OnCountChanged")]
                public static partial double GetCount(BindableObject obj);

                private static void OnLevelChanged(BindableObject bindable, object oldValue, object newValue)
                {
                }
            }
            """;

        // Act
        var problems = GeneratorTestHelper.GetProblemIds(source);

        // Assert
        Assert.Equal(["BTXP0204", "BTXP0204", "BTXP0204", "BTXP0204"], problems);
    }

    [Fact]
    public void SameCallbackNotFoundEmitsDiagnosticOnce()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty(Coerce = "Missing", Validate = "Missing")]
                public partial int Value { get; set; }

                [AttachedProperty(Coerce = "Missing", Validate = "Missing")]
                public static partial int GetCount(BindableObject obj);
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty(DefaultValue = "text")]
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
                using Microsoft.Maui.Controls;
                using Test.Defaults;
                using static Test.Defaults.Values;
                using D = Test.Defaults.Values;

                public partial class TestElement : BindableObject
                {
                    [BindableProperty(DefaultValueExpression = "Values.Answer")]
                    public partial int First { get; set; }

                    [BindableProperty(DefaultValueExpression = "Answer")]
                    public partial int Second { get; set; }

                    [BindableProperty(DefaultValueExpression = "D.Answer")]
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
                using Microsoft.Maui.Controls;
                using Test.First;

                public partial class TestElement : BindableObject
                {
                    [BindableProperty(DefaultValueExpression = "FirstValues.Answer")]
                    public partial int First { get; set; }
                }
            }

            namespace Test
            {
                using BunnyTail.XamlProperty;
                using Test.Second;

                public partial class TestElement
                {
                    [BindableProperty(DefaultValueExpression = "SecondValues.Answer")]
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
                using Microsoft.Maui.Controls;
                using Test.Others;
                using D = Test.Defaults.Values;

                public partial class TestElement : BindableObject
                {
                    [BindableProperty]
                    public partial OtherKind First { get; set; }

                    [BindableProperty(DefaultValueExpression = "D.Answer")]
                    public partial int Second { get; set; }

                    [AttachedProperty]
                    public static partial OtherKind GetThird(BindableObject obj);

                    [AttachedProperty(DefaultValueExpression = "D.Answer")]
                    public static partial int GetFourth(BindableObject obj);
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
                using Microsoft.Maui.Controls;
                using Test.Defaults;
                using D = Test.Defaults.Values;

                public static partial class Host
                {
                    [AttachedProperty(DefaultValueExpression = "Values.Answer")]
                    public static partial int GetLevel(BindableObject obj);

                    [AttachedProperty(DefaultValueExpression = "D.Answer")]
                    public static partial int GetOther(BindableObject obj);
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty(DefaultValueExpression = "\"text\"")]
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public sealed class Holder
            {
                public int Size { get; init; }

                public Holder(int size)
                {
                    Size = size;
                }
            }

            public partial class TestElement : BindableObject
            {
                [BindableProperty(DefaultValueExpression = "Level")]
                public partial int First { get; set; }

                [BindableProperty(DefaultValueExpression = "this.Level")]
                public partial int Second { get; set; }

                [BindableProperty(DefaultValueExpression = "Twice(Level)")]
                public partial int Third { get; set; }

                [BindableProperty(DefaultValueExpression = "Create()")]
                public partial int Fourth { get; set; }

                [BindableProperty(DefaultValueExpression = "new Holder(Level)")]
                public partial Holder Fifth { get; set; }

                [BindableProperty(DefaultValueExpression = "new(1) { Size = Level }")]
                public partial Holder Sixth { get; set; }

                [BindableProperty(DefaultValueExpression = "[Level]")]
                public partial int[] Seventh { get; set; }

                [BindableProperty(DefaultValueExpression = "count")]
                public partial int Eighth { get; set; }

                [BindableProperty(DefaultValueExpression = "new Holder(1) { Size = Level }")]
                public partial Holder Ninth { get; set; }

                [BindableProperty(DefaultValueExpression = "nameof(this.Level)")]
                public partial string Tenth { get; set; }

                [BindableProperty(DefaultValueExpression = "-Level")]
                public partial int Eleventh { get; set; }

                [BindableProperty(DefaultValueExpression = "new(Level)")]
                public partial Holder Twelfth { get; set; }

                [BindableProperty(DefaultValueExpression = "TestElement.Level")]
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public sealed class Holder
            {
                public int Size { get; init; }

                public Holder(int size)
                {
                    Size = size;
                }
            }

            public partial class TestElement : BindableObject
            {
                [AttachedProperty(DefaultValueExpression = "Level")]
                public static partial int GetFirst(BindableObject obj);

                [AttachedProperty(DefaultValueExpression = "this.Level")]
                public static partial int GetSecond(BindableObject obj);

                [AttachedProperty(DefaultValueExpression = "Twice(Level)")]
                public static partial int GetThird(BindableObject obj);

                [AttachedProperty(DefaultValueExpression = "Create()")]
                public static partial int GetFourth(BindableObject obj);

                [AttachedProperty(DefaultValueExpression = "new Holder(Level)")]
                public static partial Holder GetFifth(BindableObject obj);

                [AttachedProperty(DefaultValueExpression = "new(1) { Size = Level }")]
                public static partial Holder GetSixth(BindableObject obj);

                [AttachedProperty(DefaultValueExpression = "[Level]")]
                public static partial int[] GetSeventh(BindableObject obj);

                [AttachedProperty(DefaultValueExpression = "count")]
                public static partial int GetEighth(BindableObject obj);

                [AttachedProperty(DefaultValueExpression = "new Holder(1) { Size = Level }")]
                public static partial Holder GetNinth(BindableObject obj);

                [AttachedProperty(DefaultValueExpression = "nameof(this.Level)")]
                public static partial string GetTenth(BindableObject obj);

                [AttachedProperty(DefaultValueExpression = "-Level")]
                public static partial int GetEleventh(BindableObject obj);

                [AttachedProperty(DefaultValueExpression = "new(Level)")]
                public static partial Holder GetTwelfth(BindableObject obj);

                [AttachedProperty(DefaultValueExpression = "TestElement.Level")]
                public static partial int GetThirteenth(BindableObject obj);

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
            using Microsoft.Maui.Controls;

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

            public partial class TestElement : BindableObject
            {
                [BindableProperty(DefaultValueExpression = "Limit.Missing")]
                public partial int First { get; set; }

                [BindableProperty(DefaultValueExpression = "Holder.Twice(\"text\")")]
                public partial int Second { get; set; }

                [BindableProperty(DefaultValueExpression = "Holder.Hidden")]
                public partial int Third { get; set; }

                [BindableProperty(DefaultValueExpression = "new Holder()")]
                public partial Holder Fourth { get; set; }

                [BindableProperty(DefaultValueExpression = "Limit")]
                public partial byte Fifth { get; set; }

                [BindableProperty(DefaultValueExpression = "1 +")]
                public partial int Sixth { get; set; }

                [BindableProperty(DefaultValueExpression = "new(System.DateTime.Now)")]
                public partial System.DateTime? Seventh { get; set; }

                [BindableProperty(DefaultValueExpression = "Holder.WriteOnly")]
                public partial int Eighth { get; set; }

                [BindableProperty(DefaultValueExpression = "1)")]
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty(DefaultValueExpression = "nameof(Level)")]
                public partial string First { get; set; }

                [BindableProperty(DefaultValueExpression = "checked(Limit + 1)")]
                public partial int Second { get; set; }

                [BindableProperty(DefaultValueExpression = "Limit switch { 1 => 2, _ => 3 }")]
                public partial int Third { get; set; }

                [BindableProperty(DefaultValueExpression = "Limit is var x ? x : 0")]
                public partial int Fourth { get; set; }

                [BindableProperty(DefaultValueExpression = "int.TryParse(\"1\", out var x) ? x : 0")]
                public partial int Fifth { get; set; }

                [BindableProperty(DefaultValueExpression = "() => { int Next() => Limit; return Next(); }")]
                public partial System.Func<int> Sixth { get; set; }

                [BindableProperty(DefaultValueExpression = "Twice")]
                public partial System.Func<int, int> Seventh { get; set; }

                [BindableProperty(DefaultValueExpression = "nameof(TestElement.Level)")]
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [AttachedProperty(DefaultValueExpression = "nameof(Level)")]
                public static partial string GetFirst(BindableObject obj);

                [AttachedProperty(DefaultValueExpression = "checked(Limit + 1)")]
                public static partial int GetSecond(BindableObject obj);

                [AttachedProperty(DefaultValueExpression = "Limit switch { 1 => 2, _ => 3 }")]
                public static partial int GetThird(BindableObject obj);

                [AttachedProperty(DefaultValueExpression = "Limit is var x ? x : 0")]
                public static partial int GetFourth(BindableObject obj);

                [AttachedProperty(DefaultValueExpression = "int.TryParse(\"1\", out var x) ? x : 0")]
                public static partial int GetFifth(BindableObject obj);

                [AttachedProperty(DefaultValueExpression = "() => { int Next() => Limit; return Next(); }")]
                public static partial System.Func<int> GetSixth(BindableObject obj);

                [AttachedProperty(DefaultValueExpression = "Twice")]
                public static partial System.Func<int, int> GetSeventh(BindableObject obj);

                [AttachedProperty(DefaultValueExpression = "nameof(TestElement.Level)")]
                public static partial string GetEighth(BindableObject obj);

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
            using Microsoft.Maui.Controls;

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

            public partial class TestElement : BindableObject
            {
                [BindableProperty(DefaultValueExpression = "Limit")]
                public partial byte First { get; set; }

                [BindableProperty(DefaultValueExpression = "Twice(1)")]
                public partial long Second { get; set; }

                [BindableProperty(DefaultValueExpression = "Holder.Dynamic")]
                public partial int Third { get; set; }

                [BindableProperty(DefaultValueExpression = "new(1)")]
                public partial Holder Fourth { get; set; }

                [BindableProperty(DefaultValueExpression = "new Holder(Limit)")]
                public partial object Fifth { get; set; }

                [BindableProperty(DefaultValueExpression = "new(1) { Size = 2 }")]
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public sealed class Holder
            {
                public int Size { get; init; }

                public Holder(int size)
                {
                    Size = size;
                }
            }

            public partial class TestElement : BindableObject
            {
                [BindableProperty(DefaultValueExpression = "new Holder(Other.Number)")]
                public partial Holder First { get; set; }

                [BindableProperty(DefaultValueExpression = "new Other()")]
                public partial Other Second { get; set; }

                [BindableProperty(DefaultValueExpression = "[new Holder(Other.Number)]")]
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public sealed class Holder
            {
                public int Size { get; init; }

                public Holder(int size)
                {
                    Size = size;
                }
            }

            public partial class TestElement : BindableObject
            {
                [AttachedProperty(DefaultValueExpression = "new Holder(Other.Number)")]
                public static partial Holder GetFirst(BindableObject obj);

                [AttachedProperty(DefaultValueExpression = "new Other()")]
                public static partial Other GetSecond(BindableObject obj);

                [AttachedProperty(DefaultValueExpression = "[new Holder(Other.Number)]")]
                public static partial Holder[] GetThird(BindableObject obj);

                [AttachedProperty(DefaultValueExpression = "Other.Number")]
                public static partial int GetFourth(BindableObject obj);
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
            using Microsoft.Maui.Controls;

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

            public partial class TestElement : BindableObject
            {
                [BindableProperty(DefaultValueExpression = "Settings.Default")]
                public partial Settings First { get; set; }

                [BindableProperty(DefaultValueExpression = "new Settings(1)")]
                public partial Settings Second { get; set; }

                [BindableProperty(DefaultValueExpression = "Settings.Create(\"text\")")]
                public partial Settings Third { get; set; }

                [BindableProperty(DefaultValueExpression = "1")]
                public partial Settings Fourth { get; set; }

                [BindableProperty(DefaultValueExpression = "new() { Size = 1 }")]
                public partial Settings Fifth { get; set; }

                [BindableProperty(DefaultValueExpression = "new Settings().Size")]
                public partial int Sixth { get; set; }

                [BindableProperty(DefaultValueExpression = "Settings.Matrix")]
                public partial int[,] Seventh { get; set; }

                [BindableProperty(DefaultValueExpression = "OtherSize")]
                public partial int Eighth { get; set; }

                [BindableProperty(DefaultValueExpression = "1.Twice()")]
                public partial int Ninth { get; set; }

                [BindableProperty(DefaultValueExpression = "new Settings()")]
                public partial int Tenth { get; set; }

                [BindableProperty(DefaultValueExpression = "DerivedSettings.Default")]
                public partial Settings Eleventh { get; set; }

                [BindableProperty(DefaultValueExpression = "[1, 2]")]
                public partial Settings[] Twelfth { get; set; }

                [BindableProperty(DefaultValueExpression = "[1, 2]")]
                public partial System.Collections.Generic.List<Settings> Thirteenth { get; set; }

                [BindableProperty(DefaultValueExpression = "Values.Current")]
                public partial object Fourteenth { get; set; }

                [BindableProperty(DefaultValueExpression = "Pair.Size")]
                public partial int Fifteenth { get; set; }

                [BindableProperty(DefaultValueExpression = "new Settings().Scale(\"text\")")]
                public partial int Sixteenth { get; set; }

                [BindableProperty(DefaultValueExpression = "((dynamic)Other.Default).Size")]
                public partial int Seventeenth { get; set; }

                [BindableProperty(DefaultValueExpression = "new Box { Size = OtherSize }")]
                public partial Box Eighteenth { get; set; }

                [BindableProperty(DefaultValueExpression = "Values.Both")]
                public partial (int, int) Nineteenth { get; set; }
            }

            public partial class SameNameElement : BindableObject
            {
                [BindableProperty(DefaultValueExpression = "Settings.Default")]
                public partial Settings Settings { get; set; }

                [BindableProperty(DefaultValueExpression = "Settings.Create(\"text\")")]
                public partial Settings Created { get; set; }

                [BindableProperty(DefaultValueExpression = "Settings.Create")]
                public partial System.Func<string, Settings> Factory { get; set; }

                [BindableProperty(DefaultValueExpression = "Other.Default")]
                public partial Other Other { get; set; }

                [BindableProperty(DefaultValueExpression = "Other.Number")]
                public partial int Number { get; set; }
            }

            #nullable enable
            public partial class NullableElement : BindableObject
            {
                [BindableProperty(DefaultValueExpression = "Other.Number")]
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
            using Microsoft.Maui.Controls;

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

            public partial class TestElement : BindableObject
            {
                [BindableProperty(DefaultValueExpression = "Holder.Missing")]
                public partial int First { get; set; }

                [BindableProperty(DefaultValueExpression = "Holder.Missing.Length")]
                public partial int Second { get; set; }

                [BindableProperty(DefaultValueExpression = "Holder.Create().Missing")]
                public partial int Third { get; set; }

                [BindableProperty(DefaultValueExpression = "int.Missing()")]
                public partial int Fourth { get; set; }

                [BindableProperty(DefaultValueExpression = "new Holder(1) { Missing = 1 }")]
                public partial Holder Fifth { get; set; }

                [BindableProperty(DefaultValueExpression = "new(1) { Child = { Missing = 1 } }")]
                public partial Holder Sixth { get; set; }

                [BindableProperty(DefaultValueExpression = "new Holder(missing: 1)")]
                public partial Holder Seventh { get; set; }

                [BindableProperty(DefaultValueExpression = "Settings.GetHashCode()")]
                public partial int Eighth { get; set; }

                [BindableProperty(DefaultValueExpression = "new Holder(1) is { Missing: 1 }")]
                public partial bool Ninth { get; set; }

                [BindableProperty(DefaultValueExpression = "nameof(Holder)")]
                public partial int Tenth { get; set; }

                [BindableProperty(DefaultValueExpression = "Holder.Create()[\"text\"]")]
                public partial int Eleventh { get; set; }

                [BindableProperty(DefaultValueExpression = "Mode.ToString()")]
                public partial string Twelfth { get; set; }

                [BindableProperty(DefaultValueExpression = "Mode.Missing")]
                public partial Mode Mode { get; set; }

                [BindableProperty(DefaultValueExpression = "new Holder.Missing()")]
                public partial object Fourteenth { get; set; }

                [BindableProperty(DefaultValueExpression = "Current.Missing")]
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty(DefaultValueExpression = "Missing")]
                public partial int First { get; set; }

                [BindableProperty(DefaultValueExpression = "Other.Number")]
                public partial string Second { get; set; }

                [BindableProperty(DefaultValueExpression = "Twice(\"text\")")]
                public partial int Third { get; set; }

                [BindableProperty(DefaultValueExpression = "null")]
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
            using Microsoft.Maui.Controls;
            using Test.Others;
            using static Test.Others.OtherValues;
            using Kind = Test.Others.OtherKind;
            using KindList = System.Collections.Generic.List<Test.Others.OtherKind>;

            namespace Sample;

            public partial class SampleElement : BindableObject
            {
                [BindableProperty(DefaultValueExpression = "OtherKind.Second")]
                public partial OtherKind First { get; set; }

                [BindableProperty(DefaultValueExpression = "Answer")]
                public partial int Second { get; set; }

                [BindableProperty(DefaultValueExpression = "(int)Kind.Second")]
                public partial int Third { get; set; }

                [BindableProperty(DefaultValueExpression = "new KindList()")]
                public partial System.Collections.Generic.List<OtherKind> Fourth { get; set; }

                [BindableProperty(DefaultValueExpression = "Number.MaxValue")]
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
                using Microsoft.Maui.Controls;
                using Test.Defaults;

                public partial class TestElement : BindableObject
                {
                    [BindableProperty(DefaultValueExpression = "Values.Answer")]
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
            using Microsoft.Maui.Controls;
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
                public partial class TestElement : BindableObject
                {
                    [BindableProperty(DefaultValueExpression = "Values.Answer")]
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
                    using Microsoft.Maui.Controls;

                    public partial class TestElement : BindableObject
                    {
                        [BindableProperty(DefaultValueExpression = "Values.Answer")]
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
            using Microsoft.Maui.Controls;
            using Test.Others;

            namespace Sample;

            public partial class SampleElement : BindableObject
            {
                [BindableProperty]
                public partial OtherKind Kind { get; set; }
            }

            public class Box<T>
            {
                public class Item
                {
                }
            }

            public partial class ArrayElement : BindableObject
            {
                [BindableProperty]
                public partial OtherKind[] Kinds { get; set; }
            }

            public partial class ListElement : BindableObject
            {
                [BindableProperty]
                public partial System.Collections.Generic.List<OtherKind> Kinds { get; set; }
            }

            public partial class ItemElement : BindableObject
            {
                [BindableProperty]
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
            using Microsoft.Maui.Controls;
            using Test.Others;

            namespace Sample;

            public static partial class Host
            {
                [AttachedProperty]
                public static partial OtherKind GetKind(BindableObject obj);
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
                using Microsoft.Maui.Controls;
                using Test.Others;
                using Item = System.String;

                public partial class SampleElement : BindableObject
                {
                    [BindableProperty]
                    public partial OtherKind First { get; set; }

                    [AttachedProperty]
                    public static partial OtherKind GetSecond(BindableObject obj);
                }
            }

            namespace Sample
            {
                using BunnyTail.XamlProperty;
                using Microsoft.Maui.Controls;
                using Test.Others;
                using Item = System.Object;

                public partial class SampleElement
                {
                    [BindableProperty]
                    public partial OtherKind Third { get; set; }

                    [AttachedProperty]
                    public static partial OtherKind GetFourth(BindableObject obj);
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty]
                public partial dynamic First { get; set; }

                [BindableProperty]
                public partial Other? Second { get; set; }

                [BindableProperty]
                public partial Others.OtherKind? Third { get; set; }

                [AttachedProperty]
                public static partial dynamic GetFourth(BindableObject obj);

                [AttachedProperty]
                public static partial Other? GetFifth(BindableObject obj);

                [AttachedProperty]
                public static partial Others.OtherKind? GetSixth(BindableObject obj);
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
        ((BindableProperty)type.GetField(fieldName)!.GetValue(null)!).ReturnType.ToString();

    [Fact]
    public void ReturnTypeOfOtherGeneratorKeepsRequiredMembers()
    {
        // Arrange
        const string source =
            """
            #nullable enable
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty]
                public partial Other? First { get; set; }

                [AttachedProperty]
                public static partial Other? GetSecond(BindableObject obj);
            }
            """;
        var required = typeof(BindableProperty).GetMethod(nameof(BindableProperty.Create))!.GetParameters()[1].GetCustomAttribute<DynamicallyAccessedMembersAttribute>()!.MemberTypes;

        // Act
        var methods = GeneratorTestHelper.LoadAssembly(source, OtherTypes.Source).GetTypes()
            .Where(static x => x.Name.EndsWith("__ReturnType", StringComparison.Ordinal))
            .Select(static x => x.GetMethod("Of")!)
            .ToList();

        // Assert
        Assert.Equal([required, required], methods.Select(static x => x.GetGenericArguments()[0].GetCustomAttribute<DynamicallyAccessedMembersAttribute>()!.MemberTypes));
        Assert.Equal([required, required], methods.Select(static x => x.ReturnParameter.GetCustomAttribute<DynamicallyAccessedMembersAttribute>()!.MemberTypes));
    }

    [Fact]
    public void ReturnTypeHelperIsGeneratedOnlyForTypeOfOtherGenerator()
    {
        // Arrange
        const string source =
            """
            #nullable enable
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty]
                public partial int? First { get; set; }

                [BindableProperty]
                public partial string? Second { get; set; }

                [AttachedProperty]
                public static partial int? GetThird(BindableObject obj);
            }
            """;

        // Act
        var generated = GeneratorTestHelper.GetGeneratedSource(source);

        // Assert
        Assert.DoesNotContain("__ReturnType", generated, StringComparison.Ordinal);
    }

    [Fact]
    public void DefaultValueMemberUsingGeneratedTypeIsAccepted()
    {
        // Arrange
        const string source =
            """
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty(DefaultValueMember = nameof(DefaultNumber))]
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                public static readonly string LevelProperty = "x";

                [BindableProperty]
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty]
                public partial int Level { get; set; }

                [AttachedProperty]
                public static partial int GetLevel(BindableObject obj);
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty]
                public partial int Level { get; set; }
            }
            """;

        const string addedSource =
            """
            using BunnyTail.XamlProperty;
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement
            {
                [AttachedProperty]
                public static partial int GetLevel(BindableObject obj);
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty(Coerce = nameof(value))]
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty(PropertyChanged = nameof(@event), Coerce = nameof(@object), Validate = nameof(@is))]
                public partial int Level { get; set; }

                [BindableProperty(PropertyChanged = nameof(@continue), Coerce = nameof(@checked), Validate = nameof(@in))]
                public partial int Count { get; set; }

                [BindableProperty(PropertyChanging = nameof(@new), Coerce = nameof(@fixed), Validate = nameof(@as))]
                public partial int Size { get; set; }

                private static void @event(BindableObject bindable, object oldValue, object newValue)
                {
                }

                private void @continue()
                {
                }

                private void @new(int oldValue, int newValue)
                {
                }

                private static object @object(BindableObject bindable, object value) => value;

                private int @checked(int value) => value;

                private static int @fixed(int value) => value;

                private static bool @is(BindableObject bindable, object value) => true;

                private bool @in(int value) => true;

                private static bool @as(int value) => true;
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public static partial class Attached
            {
                [AttachedProperty(PropertyChanged = nameof(@event), PropertyChanging = nameof(@try), Coerce = nameof(@object), Validate = nameof(@is))]
                public static partial int GetLevel(BindableObject obj);

                [AttachedProperty(Coerce = nameof(@checked), Validate = nameof(@fixed))]
                public static partial int GetCount(BindableObject obj);

                private static void @event(BindableObject bindable, object oldValue, object newValue)
                {
                }

                private static void @try(BindableObject bindable, object oldValue, object newValue)
                {
                }

                private static object @object(BindableObject bindable, object value) => value;

                private static bool @is(BindableObject bindable, object value) => true;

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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                private static readonly int @default = 1;

                [BindableProperty(DefaultValueMember = nameof(@default))]
                public partial int Level { get; set; }
            }

            public static partial class Attached
            {
                private static readonly int @fixed = 1;

                [AttachedProperty(DefaultValueMember = nameof(@fixed))]
                public static partial int GetLevel(BindableObject obj);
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public class BaseElement : BindableObject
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

                [BindableProperty(PropertyChanged = nameof(OnValueChanged))]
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public class HostBase
            {
                protected static void OnLevelChanged(BindableObject bindable, object oldValue, object newValue)
                {
                }

                protected static void OnLevelChanging(BindableObject bindable, object oldValue, object newValue)
                {
                }

                protected static int CoerceLevel(int value) => value;

                protected static bool ValidateLevel(int value) => true;
            }

            public partial class Host : HostBase
            {
                [AttachedProperty(PropertyChanged = nameof(OnLevelChanged), PropertyChanging = nameof(OnLevelChanging), Coerce = nameof(CoerceLevel), Validate = nameof(ValidateLevel))]
                public static partial int GetLevel(BindableObject obj);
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class Host
            {
                [AttachedProperty(Coerce = nameof(CoerceLevel), Validate = nameof(ValidateLevel))]
                public static partial int GetLevel(BindableObject obj);

                private static object CoerceLevel(BindableObject bindable, object value) => value;

                private int CoerceLevel(int value) => value;

                private static bool ValidateLevel(BindableObject bindable, object value) => true;

                private bool ValidateLevel(int value) => true;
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public class HostBase
            {
                protected static readonly int DefaultLevel = 1;
            }

            public partial class Host : HostBase
            {
                [AttachedProperty(DefaultValueMember = nameof(DefaultLevel))]
                public static partial int GetLevel(BindableObject obj);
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public class BaseElement : BindableObject
            {
                protected static readonly int DefaultLevel = 1;

                protected static readonly int DefaultSize = 1;
            }

            public partial class TestElement : BaseElement
            {
                protected static new readonly string DefaultLevel = "1";

                protected static new int DefaultSize() => 1;

                protected static int DefaultSize(int value) => value;

                [BindableProperty(DefaultValueMember = nameof(DefaultLevel))]
                public partial int Level { get; set; }

                [AttachedProperty(DefaultValueMember = nameof(DefaultSize))]
                public static partial int GetSize(BindableObject obj);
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public class RootElement : BindableObject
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
                [BindableProperty(DefaultValueMember = nameof(DefaultLevel))]
                public partial int Level { get; set; }

                [AttachedProperty(DefaultValueMember = "DefaultSize")]
                public static partial int GetSize(BindableObject obj);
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                private readonly int defaultLevel = 1;

                private int DefaultCount => 1;

                private static int DefaultSize { set => _ = value; }

                private static int DefaultDepth() => 1;

                [BindableProperty(DefaultValueMember = nameof(defaultLevel))]
                public partial int Level { get; set; }

                [BindableProperty(DefaultValueMember = nameof(DefaultCount))]
                public partial int Count { get; set; }

                [BindableProperty(DefaultValueMember = nameof(DefaultSize))]
                public partial int Size { get; set; }

                [BindableProperty(DefaultValueMember = nameof(DefaultDepth))]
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
            using Microsoft.Maui.Controls;

            namespace Test;

            file partial class TestElement : BindableObject
            {
                [BindableProperty]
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public class NotPartialOuter
            {
                public partial class TestElement : BindableObject
                {
                    [BindableProperty]
                    public partial int Value { get; set; }
                }
            }

            file partial class FileLocalOuter
            {
                public partial class TestElement : BindableObject
                {
                    [BindableProperty]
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public static class Host
            {
                [AttachedProperty]
                public static partial int GetLevel(BindableObject obj);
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public static class Host
            {
                [AttachedProperty]
                public static partial int Level(BindableObject obj);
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public static partial class Focus
            {
                [AttachedProperty]
                public static partial bool GetSuppress(BindableObject obj);

                public static partial void SetSuppress(BindableObject obj, int value);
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public static partial class Refs
            {
                [AttachedProperty]
                public static partial ref int GetLevel(BindableObject obj);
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public static partial class Labels
            {
                [AttachedProperty]
                public static partial string GetText(BindableObject? obj);

                public static partial void SetText(BindableObject? obj, string? value);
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty(Coerce = nameof(CoerceValue))]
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty]
                public partial int Value { get; set; }
            }

            public partial class Testelement : BindableObject
            {
                [BindableProperty]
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class Outer
            {
                public partial class Testelement : BindableObject
                {
                    [BindableProperty]
                    public partial int Value { get; set; }

                    [AttachedProperty]
                    public static partial int GetCount(BindableObject element);
                }

                public partial class TestElement : BindableObject
                {
                    [BindableProperty]
                    public partial int Value { get; set; }

                    [AttachedProperty]
                    public static partial int GetCount(BindableObject element);
                }
            }
            """;

        // Act
        var diagnostics = GeneratorTestHelper.GetDiagnostics(source);

        // Assert
        Assert.All(diagnostics, static x => Assert.Equal("BTXP0302", x.Id));
        Assert.Equal(
            [
                "[BindableProperty] type name differs only in case from another type, and its source is not generated. type=[Test.Outer.Testelement], other=[Test.Outer.TestElement]",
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class Outer
            {
                public partial class TestElement : BindableObject
                {
                    [BindableProperty]
                    public partial int First { get; set; }

                    [AttachedProperty]
                    public static partial int GetSecond(BindableObject element);
                }
            }

            public partial struct Outer
            {
                public partial class TestElement : BindableObject
                {
                    [BindableProperty]
                    public partial int Third { get; set; }

                    [AttachedProperty]
                    public static partial int GetFourth(BindableObject element);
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
            using Microsoft.Maui.Controls;

            namespace Test
            {
                public partial class Outer
                {
                    public partial class TestElement : BindableObject
                    {
                        [BindableProperty]
                        public partial int Value { get; set; }
                    }
                }
            }

            namespace Test.Outer
            {
                public partial class TestElement : BindableObject
                {
                    [BindableProperty]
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
            using Microsoft.Maui.Controls;

            namespace Test.outer
            {
                public partial class TestElement : BindableObject
                {
                    [BindableProperty]
                    public partial int Value { get; set; }

                    [AttachedProperty]
                    public static partial int GetCount(BindableObject element);
                }
            }

            namespace Test
            {
                public partial class Outer
                {
                    public partial class TestElement : BindableObject
                    {
                        [BindableProperty]
                        public partial int Value { get; set; }

                        [AttachedProperty]
                        public static partial int GetCount(BindableObject element);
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
            using Microsoft.Maui.Controls;

            namespace Test.Data;

            public partial class Outer
            {
                public partial class Test_Element : BindableObject
                {
                    [BindableProperty]
                    public partial int Value { get; set; }

                    [AttachedProperty]
                    public static partial int GetCount(BindableObject element);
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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty(DefaultValue = 0d, DefaultBindingMode = BindingMode.TwoWay, PropertyChanged = nameof(OnScaleChanged), PropertyChanging = nameof(OnScaleChanging), Coerce = nameof(CoerceScale), Validate = nameof(ValidateScale))]
                public partial double Scale { get; set; }

                [BindableProperty]
                public partial string? Text { get; set; }

                private void OnScaleChanged(double oldValue, double newValue)
                {
                }

                private void OnScaleChanging(double oldValue, double newValue)
                {
                }

                private double CoerceScale(double value) => value;

                private static bool ValidateScale(double value) => true;
            }

            public static partial class Attached
            {
                [AttachedProperty(DefaultValue = 0d, DefaultBindingMode = BindingMode.TwoWay, PropertyChanged = nameof(OnLevelChanged), PropertyChanging = nameof(OnLevelChanging), Coerce = nameof(CoerceLevel), Validate = nameof(ValidateLevel))]
                public static partial double GetLevel(BindableObject element);

                public static partial void SetLevel(BindableObject element, double value);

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
            using Microsoft.Maui.Controls;

            namespace Test;

            public partial class TestElement : BindableObject
            {
                [BindableProperty]
                public partial int Value { get; set; }
            }

            public static partial class Attached
            {
                [AttachedProperty]
                public static partial int GetCount(BindableObject element);

                public static partial void SetCount(BindableObject element, int value);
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
