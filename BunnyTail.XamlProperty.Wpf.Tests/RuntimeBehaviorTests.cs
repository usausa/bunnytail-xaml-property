namespace BunnyTail.XamlProperty;

using System.Windows;
using System.Windows.Media;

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
        Assert.Same(Brushes.SteelBlue, element.BarBrush);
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
    public void PropertyChangedCallbackIsInvoked()
    {
        // Arrange
        var element = CreateElement();

        // Act
        element.Scale = 3d;

        // Assert
        Assert.Equal(1, element.ChangedCount);
        Assert.Equal(1d, element.OldValue);
        Assert.Equal(3d, element.NewValue);
    }

    [Fact]
    public void CoerceCallbackIsApplied()
    {
        // Arrange
        var element = CreateElement();

        // Act
        element.Scale = 100d;

        // Assert
        Assert.Equal(10d, element.Scale);
        Assert.Equal(10d, element.NewValue);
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

internal sealed partial class RuntimeElement : DependencyObject
{
    [DependencyProperty(DefaultValue = 1d, PropertyChanged = nameof(OnScaleChanged), Coerce = nameof(CoerceScale))]
    public partial double Scale { get; set; }

    [DependencyProperty(DefaultValueExpression = "global::System.Windows.Media.Brushes.SteelBlue")]
    public partial Brush? BarBrush { get; set; }

    [DependencyProperty(Validate = nameof(ValidateLabel))]
    public partial string? Label { get; set; }

    public double MaximumScale { get; set; } = 10d;

    public int ChangedCount { get; private set; }

    public double OldValue { get; private set; }

    public double NewValue { get; private set; }

    private void OnScaleChanged(double oldValue, double newValue)
    {
        ChangedCount++;
        OldValue = oldValue;
        NewValue = newValue;
    }

    private double CoerceScale(double value) => Math.Clamp(value, 0d, MaximumScale);

    private static bool ValidateLabel(string? value) => value is null || (value.Length <= 5);
}

internal sealed partial class RuntimeNullableElement : DependencyObject
{
    private const int DefaultSize = 1;

    [DependencyProperty(DefaultValueExpression = "1")]
    public partial long? Count { get; set; }

    [DependencyProperty(DefaultValueExpression = "DefaultSize")]
    public partial double? Size { get; set; }

    [DependencyProperty(DefaultValueExpression = "default", PropertyChanged = nameof(OnDayChanged))]
    public partial DayOfWeek Day { get; set; }

    public int ChangedCount { get; private set; }

    [AttachedProperty(DefaultValueExpression = "1")]
    public static partial long? GetLevel(DependencyObject obj);

    private void OnDayChanged() => ChangedCount++;
}

internal static partial class RuntimeAttached
{
    [AttachedProperty(DefaultValue = 1d, Coerce = nameof(CoerceScale))]
    public static partial double GetScale(DependencyObject obj);

    public static partial void SetScale(DependencyObject obj, double value);

    [AttachedProperty(Coerce = nameof(CoerceLevel))]
    public static partial double GetLevel(DependencyObject obj);

    public static partial void SetLevel(DependencyObject obj, double value);

    [AttachedProperty(Validate = nameof(ValidateLabel))]
    public static partial string? GetLabel(DependencyObject obj);

    public static partial void SetLabel(DependencyObject obj, string? value);

    private static double CoerceScale(double value) => Math.Clamp(value, 0d, 10d);

    private static object CoerceLevel(DependencyObject d, object baseValue) => (double)baseValue <= GetScale(d) ? baseValue : GetScale(d);

    private static bool ValidateLabel(string? value) => (value is null) || (value.Length <= 5);
}
