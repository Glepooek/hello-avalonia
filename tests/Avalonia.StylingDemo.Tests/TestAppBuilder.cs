using Avalonia;
using Avalonia.Headless;
using Avalonia.StylingDemo;
using Avalonia.StylingDemo.Fonts;
using Avalonia.StylingDemo.Tests;
using Avalonia.Tests.Common;

[assembly: AvaloniaTestApplication(typeof(TestAppBuilder))]

namespace Avalonia.StylingDemo.Tests
{
    public static class TestAppBuilder
    {
        // The demo registers DemoFontCollection in Program.cs, which the headless builder does not
        // run, so the same collection is registered here to keep the global font resolvable.
        public static AppBuilder BuildAvaloniaApp() =>
            HeadlessApp.Build<App>(fontManager => fontManager.AddFontCollection(new DemoFontCollection()));
    }
}
