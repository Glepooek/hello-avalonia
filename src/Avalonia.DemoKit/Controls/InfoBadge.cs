using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;

namespace Avalonia.DemoKit.Controls;

/// <summary>
/// A small status badge used across demo pages to label a feature or its state.
/// It is a TemplatedControl so consumers can restyle it without subclassing.
/// </summary>
[TemplatePart("PART_Text", typeof(TextBlock))]
public class InfoBadge : TemplatedControl
{
    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<InfoBadge, string?>(nameof(Text), defaultValue: "Info");

    /// <summary>The short label rendered inside the badge.</summary>
    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }
}
