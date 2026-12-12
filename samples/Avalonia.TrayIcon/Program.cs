using Avalonia;
using Avalonia.Logging;
using System;

namespace Avalonia.TrayIcon
{
    internal sealed class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            Console.WriteLine("请查看系统通知区域中的托盘图标。");
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }

        public static AppBuilder BuildAvaloniaApp()
            => AppBuilder.Configure<App>()
                .UsePlatformDetect()
                .WithInterFont()
                .LogToTrace(LogEventLevel.Debug);
    }
}