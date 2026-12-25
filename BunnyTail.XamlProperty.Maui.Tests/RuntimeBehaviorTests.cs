namespace BunnyTail.XamlProperty;

using Microsoft.Maui.Controls;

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
        Assert.Equal(nameof(RuntimeElement.Scale), property.PropertyName);
        Assert.Equal(typeof(double), property.ReturnType);
        Assert.Equal(typeof(RuntimeElement), property.DeclaringType);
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

    [Fact]
    public void DefaultBindingModeIsApplied()
    {
        // Arrange & Act
        var property = RuntimeElement.LabelProperty;

        // Assert
        Assert.Equal(BindingMode.TwoWay, property.DefaultBindingMode);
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
    public void PropertyChangingCallbackIsInvoked()
    {
        // Arrange
        var element = CreateElement();

        // Act
        element.Scale = 3d;

        // Assert
        Assert.Equal(1, element.ChangingCount);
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
    }

    [Fact]
    public void ValidateCallbackRejectsInvalidValue()
    {
        // Arrange
        var element = CreateElement();
        element.Label = "abc";

        // Act
        // A value rejected by validateValue is ignored, and the previous value is kept
        element.Label = "too long value";

        // Assert
        Assert.Equal("abc", element.Label);
    }

    // ------------------------------------------------------------
    // Attached property
    // ------------------------------------------------------------

    [Fact]
    public void AttachedPropertyChangingCallbackIsInvokedBeforeChange()
    {
        // Arrange
        var element = CreateElement();
        RuntimeAttached.SetScale(element, 3d);

        // Act
        RuntimeAttached.SetScale(element, 5d);

        // Assert
        Assert.Equal(3d, RuntimeAttached.GetPreviousScale(element));
    }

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
        RuntimeAttached.SetLabel(element, "abc");

        // Act
        RuntimeAttached.SetLabel(element, "too long value");

        // Assert
        Assert.Equal("abc", RuntimeAttached.GetLabel(element));
    }

    [Fact]
    public void AttachedFrameworkValidateCallbackReceivesTarget()
    {
        // Arrange
        var element = CreateElement();
        RuntimeAttached.SetScale(element, 5d);
        RuntimeAttached.SetLimit(element, 3d);

        // Act
        RuntimeAttached.SetLimit(element, 8d);

        // Assert
        Assert.Equal(3d, RuntimeAttached.GetLimit(element));
    }
}

internal sealed partial class RuntimeElement : BindableObject
{
    [BindableProperty(DefaultValue = 1d, PropertyChanged = nameof(OnScaleChanged), PropertyChanging = nameof(OnScaleChanging), Coerce = nameof(CoerceScale))]
    public partial double Scale { get; set; }

    [BindableProperty(DefaultBindingMode = BindingMode.TwoWay, Validate = nameof(ValidateLabel))]
    public partial string? Label { get; set; }

    public double MaximumScale { get; set; } = 10d;

    public int MaximumLabelLength { get; set; } = 5;

    public int ChangedCount { get; private set; }

    public int ChangingCount { get; private set; }

    public double ChangingDelta { get; private set; }

    public double OldValue { get; private set; }

    public double NewValue { get; private set; }

    private void OnScaleChanged(double oldValue, double newValue)
    {
        ChangedCount++;
        OldValue = oldValue;
        NewValue = newValue;
    }

    private void OnScaleChanging(double oldValue, double newValue)
    {
        ChangingCount++;
        ChangingDelta = newValue - oldValue;
    }

    private double CoerceScale(double value) => Math.Clamp(value, 0d, MaximumScale);

    private bool ValidateLabel(string? value) => value is null || (value.Length <= MaximumLabelLength);
}

internal sealed partial class RuntimeNullableElement : BindableObject
{
    private const int DefaultSize = 1;

    [BindableProperty(DefaultValueExpression = "1")]
    public partial long? Count { get; set; }

    [BindableProperty(DefaultValueExpression = "DefaultSize")]
    public partial double? Size { get; set; }

    [BindableProperty(DefaultValueExpression = "default", PropertyChanged = nameof(OnDayChanged))]
    public partial DayOfWeek Day { get; set; }

    public int ChangedCount { get; private set; }

    [AttachedProperty(DefaultValueExpression = "1")]
    public static partial long? GetLevel(BindableObject obj);

    private void OnDayChanged() => ChangedCount++;
}

internal static partial class RuntimeAttached
{
    [AttachedProperty(DefaultValue = 1d, PropertyChanging = nameof(OnScaleChanging), Coerce = nameof(CoerceScale))]
    public static partial double GetScale(BindableObject obj);

    public static partial void SetScale(BindableObject obj, double value);

    [AttachedProperty]
    public static partial double GetPreviousScale(BindableObject obj);

    private static partial void SetPreviousScale(BindableObject obj, double value);

    [AttachedProperty(Coerce = nameof(CoerceLevel))]
    public static partial double GetLevel(BindableObject obj);

    public static partial void SetLevel(BindableObject obj, double value);

    [AttachedProperty(Validate = nameof(ValidateLabel))]
    public static partial string? GetLabel(BindableObject obj);

    public static partial void SetLabel(BindableObject obj, string? value);

    [AttachedProperty(Validate = nameof(ValidateLimit))]
    public static partial double GetLimit(BindableObject obj);

    public static partial void SetLimit(BindableObject obj, double value);

    private static void OnScaleChanging(BindableObject bindable, object oldValue, object newValue) => SetPreviousScale(bindable, GetScale(bindable));

    private static double CoerceScale(double value) => Math.Clamp(value, 0d, 10d);

    private static object CoerceLevel(BindableObject bindable, object value) => (double)value <= GetScale(bindable) ? value : GetScale(bindable);

    private static bool ValidateLabel(string? value) => (value is null) || (value.Length <= 5);

    private static bool ValidateLimit(BindableObject bindable, object value) => (double)value <= GetScale(bindable);
}
