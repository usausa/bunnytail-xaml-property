namespace BunnyTail.XamlProperty;

using global::Avalonia;

public sealed class RuntimeBehaviorTests
{
    private static RuntimeElement CreateElement() => new();

    // ------------------------------------------------------------
    // Property
    // ------------------------------------------------------------

    [Fact]
    public void PropertyIsRegistered()
    {
        // Arrange & Act
        var property = RuntimeElement.ScaleProperty;

        // Assert
        Assert.Equal(nameof(RuntimeElement.Scale), property.Name);
        Assert.Equal(typeof(double), property.PropertyType);
        Assert.Equal(typeof(RuntimeElement), property.OwnerType);
    }

    [Fact]
    public void ValueRoundTrips()
    {
        // Arrange
        var element = CreateElement();

        // Act
        element.Scale = 5d;

        // Assert
        Assert.Equal(5d, element.Scale);
        Assert.Equal(5d, element.GetValue(RuntimeElement.ScaleProperty));
    }

    // ------------------------------------------------------------
    // Default value
    // ------------------------------------------------------------

    [Fact]
    public void DefaultValueIsApplied()
    {
        // Arrange & Act
        var element = CreateElement();

        // Assert
        Assert.Equal(1d, element.Scale);
    }

    [Fact]
    public void DefaultValueExpressionIsApplied()
    {
        // Arrange & Act
        var element = CreateElement();

        // Assert
        Assert.Equal("default", element.Title);
    }

    [Fact]
    public void DefaultValueExpressionOfOtherValueTypeIsConverted()
    {
        // Arrange & Act
        var element = new RuntimeNullableElement();

        // Assert
        Assert.Equal(1L, element.Count);
        Assert.Equal(1d, element.Size);
        Assert.Equal(DayOfWeek.Sunday, element.Day);
        Assert.Equal(1L, RuntimeNullableElement.GetLevel(element));
    }

    // ------------------------------------------------------------
    // Callback
    // ------------------------------------------------------------

    [Fact]
    public void CoerceCallbackIsApplied()
    {
        // Arrange
        var element = CreateElement();

        // Act
        element.Scale = 100d;

        // Assert
        Assert.Equal(10d, element.Scale);
    }

    [Fact]
    public void ValidateCallbackRejectsInvalidValue()
    {
        // Arrange
        var element = CreateElement();

        // Act & Assert
        element.Label = "abc";
        Assert.Equal("abc", element.Label);
        Assert.Throws<ArgumentException>(() => element.Label = "too long value");
    }

    // ------------------------------------------------------------
    // Attached property
    // ------------------------------------------------------------

    [Fact]
    public void AttachedCoerceCallbackIsApplied()
    {
        // Arrange
        var element = CreateElement();

        // Act
        RuntimeAttached.SetScale(element, 100d);

        // Assert
        Assert.Equal(10d, RuntimeAttached.GetScale(element));
    }

    [Fact]
    public void AttachedFrameworkCoerceCallbackReceivesTarget()
    {
        // Arrange
        var element = CreateElement();
        RuntimeAttached.SetScale(element, 5d);

        // Act
        RuntimeAttached.SetLevel(element, 8d);

        // Assert
        Assert.Equal(5d, RuntimeAttached.GetLevel(element));
    }

    [Fact]
    public void AttachedValidateCallbackRejectsInvalidValue()
    {
        // Arrange
        var element = CreateElement();

        // Act & Assert
        RuntimeAttached.SetLabel(element, "abc");
        Assert.Equal("abc", RuntimeAttached.GetLabel(element));
        Assert.Throws<ArgumentException>(() => RuntimeAttached.SetLabel(element, "too long value"));
    }
}

internal sealed partial class RuntimeElement : AvaloniaObject
{
    [StyledProperty(DefaultValue = 1d, Coerce = nameof(CoerceScale))]
    public partial double Scale { get; set; }

    [StyledProperty(Validate = nameof(ValidateLabel))]
    public partial string? Label { get; set; }

    [StyledProperty(DefaultValueExpression = "\"default\"")]
    public partial string? Title { get; set; }

    public double MaximumScale { get; set; } = 10d;

    private double CoerceScale(double value) => Math.Clamp(value, 0d, MaximumScale);

    private static bool ValidateLabel(string? value) => value is null || (value.Length <= 5);
}

internal sealed partial class RuntimeNullableElement : AvaloniaObject
{
    private const int DefaultSize = 1;

    [StyledProperty(DefaultValueExpression = "1")]
    public partial long? Count { get; set; }

    [StyledProperty(DefaultValueExpression = "DefaultSize")]
    public partial double? Size { get; set; }

    [StyledProperty(DefaultValueExpression = "default")]
    public partial DayOfWeek Day { get; set; }

    [AttachedProperty(DefaultValueExpression = "1")]
    public static partial long? GetLevel(AvaloniaObject obj);
}

internal static partial class RuntimeAttached
{
    [AttachedProperty(DefaultValue = 1d, Coerce = nameof(CoerceScale))]
    public static partial double GetScale(AvaloniaObject obj);

    public static partial void SetScale(AvaloniaObject obj, double value);

    [AttachedProperty(Coerce = nameof(CoerceLevel))]
    public static partial double GetLevel(AvaloniaObject obj);

    public static partial void SetLevel(AvaloniaObject obj, double value);

    [AttachedProperty(Validate = nameof(ValidateLabel))]
    public static partial string? GetLabel(AvaloniaObject obj);

    public static partial void SetLabel(AvaloniaObject obj, string? value);

    private static double CoerceScale(double value) => Math.Clamp(value, 0d, 10d);

    private static double CoerceLevel(AvaloniaObject o, double value) => Math.Min(value, GetScale(o));

    private static bool ValidateLabel(string? value) => (value is null) || (value.Length <= 5);
}
