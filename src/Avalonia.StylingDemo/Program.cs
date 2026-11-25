using Avalonia.Logging;
using Avalonia.StylingDemo.Fonts;
using System;

namespace Avalonia.StylingDemo
{
    internal sealed class Program
    {
        [STAThread]
        public static void Main(string[] args) => BuildAvaloniaApp()
            .StartWithClassicDesktopLifetime(args);

        public static AppBuilder BuildAvaloniaApp()
            => AppBuilder.Configure<App>()
                .UsePlatformDetect()
                .WithInterFont()
                .WithDeveloperTools()
                .ConfigureFonts(fontManager =>
                {
                    fontManager.AddFontCollection(new DemoFontCollection());
                })
                .LogToTrace(LogEventLevel.Debug);
    }
}
