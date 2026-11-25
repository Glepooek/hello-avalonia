using Avalonia.Headless;
using Avalonia.Media;
using System;

namespace Avalonia.Tests.Common
{
    public static class HeadlessApp
    {
        // UseSkia + UseHeadlessDrawing=false is what makes CaptureRenderedFrame return real pixels;
        // the default headless drawing produces 1x1 bitmaps.
        // Apps that configure fonts in their Program.cs (font collections registered through
        // ConfigureFonts) must pass the same registration here, because the headless builder does
        // not run the app's own BuildAvaloniaApp.
        public static AppBuilder Build<TApp>(Action<FontManager>? configureFonts = null)
            where TApp : Application, new()
        {
            var builder = AppBuilder.Configure<TApp>()
                .UseSkia()
                .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });

            return configureFonts is null ? builder : builder.ConfigureFonts(configureFonts);
        }
    }
}
