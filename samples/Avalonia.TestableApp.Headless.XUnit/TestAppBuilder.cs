using Avalonia;
using Avalonia.Headless;
using Avalonia.TestableApp;

[assembly: AvaloniaTestApplication(typeof(Avalonia.TestableApp.Headless.XUnit.TestAppBuilder))]

namespace Avalonia.TestableApp.Headless.XUnit
{
    public static class TestAppBuilder
    {
        public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions());
    }
}