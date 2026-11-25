using System.Linq;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Tests.Common;
using Avalonia.VisualTree;
using Xunit;

namespace Avalonia.StylingDemo.Tests
{
    public class FontTests
    {
        // The collection registered in Program.cs / TestAppBuilder maps fonts:DemoFonts to
        // Assets/Fonts. Resolving by family name proves the # token matches the font's internal
        // name table entry; a wrong name would silently fail to resolve.
        [AvaloniaFact]
        public void Embedded_font_collection_resolves_every_family_in_the_folder()
        {
            Assert.True(FontManager.Current.TryGetGlyphTypeface(
                new Typeface(new FontFamily("fonts:DemoFonts#Noto Sans SC")), out _));
            Assert.True(FontManager.Current.TryGetGlyphTypeface(
                new Typeface(new FontFamily("fonts:DemoFonts#iconfont")), out _));
        }

        // The global font is an inherited FontFamily applied to every TemplatedControl in
        // App.axaml, so a page's controls pick it up without declaring FontFamily themselves.
        // The value is the MixedFontFamily fallback chain, so the whole chain is asserted:
        // dropping or reordering a fallback fails here instead of silently changing rendering.
        [AvaloniaFact]
        public void Page_inherits_the_global_font_family()
        {
            var window = UiHelpers.Show(new Views.Pages.FontsPage());

            Assert.Equal(
                new[] { "Noto Sans SC", "Inter", "$Default" },
                window.FontFamily.FamilyNames);
        }

        // Thin, Regular, Medium and Bold are four static files of the same family: all carry
        // name-table ID1 "Noto Sans SC" and differ only by ID2 and OS/2 usWeightClass. Avalonia
        // picks between them by the requested FontWeight, so each of the four must land on its own
        // file. Renaming ID1 to "Noto Sans SC Thin" / "Noto Sans SC Medium" (which is what
        // varLib.instancer writes for the default instance and for non-standard subfamily names)
        // splits them into separate families and every such request silently falls back to
        // Regular, which no compile error would reveal.
        [AvaloniaFact]
        public void Static_files_of_the_same_family_are_matched_by_weight()
        {
            var family = new FontFamily("fonts:DemoFonts#Noto Sans SC");

            foreach (var expected in new[]
                     { FontWeight.Thin, FontWeight.Normal, FontWeight.Medium, FontWeight.Bold })
            {
                Assert.True(
                    FontManager.Current.TryGetGlyphTypeface(
                        new Typeface(family, FontStyle.Normal, expected), out var glyphTypeface),
                    $"Requesting {expected} resolved to nothing.");
                Assert.Equal(expected, glyphTypeface.Weight);
            }
        }

        // Fluent's TabItem ControlTheme asks for SemiLight (350). Our family only ships 100/400/500/700
        // and Avalonia resolves a sub-400 request by walking down from it, so 350 lands on the Thin
        // face and the tab headers render hairline-thin. App.axaml pins TabItem to Normal; dropping
        // that setter brings the bug back with no compile error and no visual test to catch it.
        [AvaloniaFact]
        public void Tab_headers_stay_on_the_regular_face()
        {
            var window = new Views.MainWindow();
            window.Show();

            var tabs = window.GetVisualDescendants().OfType<TabItem>().ToList();

            Assert.NotEmpty(tabs);
            Assert.All(tabs, tab => Assert.Equal(FontWeight.Normal, tab.FontWeight));
        }
    }
}
