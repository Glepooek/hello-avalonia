using System;
using Avalonia.Media.Fonts;

namespace Avalonia.StylingDemo.Fonts;

/// <summary>
/// Registers the Assets/Fonts directory as an embedded font collection so its fonts can be
/// referenced by family name without individual resource keys. The URI scheme "fonts:DemoFonts"
/// maps to the asset folder, and XAML refers to a font as fonts:DemoFonts#FamilyName where
/// FamilyName is the font's internal name table entry (not the file name).
/// </summary>
public sealed class DemoFontCollection : EmbeddedFontCollection
{
    public DemoFontCollection() : base(
        new Uri("fonts:DemoFonts", UriKind.Absolute),
        new Uri("avares://Avalonia.StylingDemo/Assets/Fonts", UriKind.Absolute))
    {
    }
}
