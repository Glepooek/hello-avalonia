# 托盘图标示例（TrayIcon）

> 改编自 [Avalonia.Samples 的 TrayIcon](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/DesktopIntegration/TrayIcon)。
> 本仓库版本使用 .NET 10、`FluentTheme` 和 CommunityToolkit.Mvvm。

## 演示内容

这个应用没有主窗口，启动后只在系统通知区域显示一个托盘图标：

- 点击托盘图标：打开“关于”窗口，显示“通过点击托盘图标激活”
- 右键托盘图标：显示“关于”和“退出”菜单
- 选择“退出”：结束应用

![运行效果](Screenshot.png)

## 运行

```powershell
dotnet run --project samples/Avalonia.TrayIcon
```

运行后请看系统托盘的通知区域。

## 项目结构

```text
Avalonia.TrayIcon/
├── App.axaml          # 托盘图标、菜单和命令绑定
├── App.axaml.cs       # 命令实现与关闭策略
├── AboutWindow.axaml  # 点击图标后显示的窗口
└── Icon.ico           # 托盘图标资源
```

## 关键代码

### 1. 关闭模式

托盘应用通常没有主窗口，因此不能使用“最后一个窗口关闭时退出”：

```csharp
desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;
```

退出时由菜单命令显式调用 `TryShutdown()`。

### 2. 托盘图标和菜单

```xml
<TrayIcon Icon="Icon.ico"
          ToolTipText="托盘图标示例"
          Command="{Binding TrayIconClickedCommand}">
    <TrayIcon.Menu>
        <NativeMenu>
            <NativeMenuItem Header="关于(_A)" Command="{Binding ShowAboutWindowCommand}" />
            <NativeMenuItem Header="退出(_X)" Command="{Binding ExitApplicationCommand}" />
        </NativeMenu>
    </TrayIcon.Menu>
</TrayIcon>
```

托盘菜单使用 `NativeMenu`，因此在 Windows 上由系统原生菜单渲染。

## 与上游的差异

- 目标框架 `net11.0` → `net10.0`
- `Fluent2Theme` → `FluentTheme`
- 去掉未使用的 `Avalonia.Remote.Protocol` 和 DevTools 依赖
- 界面文字改为中文

## 相关链接

- [上游示例源码](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/DesktopIntegration/TrayIcon)
- [Avalonia TrayIcon 文档](https://docs.avaloniaui.net/docs/controls/trayicon)