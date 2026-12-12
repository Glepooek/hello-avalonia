# Headless XUnit 测试示例

> 本示例改编自 [Avalonia.Samples 的 TestableApp.Headless.XUnit](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/Testing/TestableApp.Headless.XUnit)。
> 被测应用位于本仓库的 [`samples/Avalonia.TestableApp`](../Avalonia.TestableApp)，项目目标框架为 .NET 10。

## 这个示例演示什么

Headless 平台可以在没有可见窗口的情况下运行 Avalonia 应用，适合在 CI 服务器或普通测试进程中验证 UI 行为。这个示例用 xUnit v3 + `Avalonia.Headless.XUnit` 测试一个简单计算器：

- 创建 `MainWindow` 并显示（实际不会弹出窗口）
- 向输入框模拟键盘输入
- 通过键盘事件触发按钮
- 断言结果文本

相比于启动真实进程的 Appium 测试，Headless 测试更快、更稳定，也不需要 WinAppDriver。

## 运行

```powershell
dotnet test samples/Avalonia.TestableApp.Headless.XUnit
```

执行后应看到 2 个测试全部通过。

## 项目结构

```text
Avalonia.TestableApp.Headless.XUnit/
├── TestAppBuilder.cs      # 告诉测试框架如何构建无头 Avalonia 应用
└── CalculatorTests.cs     # 两个计算器 UI 测试
```

被测应用：

```text
Avalonia.TestableApp/
├── ViewModels/MainWindowViewModel.cs  # 加减乘除命令
└── Views/MainWindow.axaml             # 输入框、按钮、结果文本
```

## 工作原理

### 1. 注册测试用的 AppBuilder

```csharp
[assembly: AvaloniaTestApplication(typeof(Avalonia.TestableApp.Headless.XUnit.TestAppBuilder))]

public static class TestAppBuilder
{
    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>()
        .UseHeadless(new AvaloniaHeadlessPlatformOptions());
}
```

程序集级别的 `AvaloniaTestApplication` 特性会让测试框架使用指定的 `AppBuilder`，而 `UseHeadless(...)` 把平台替换为无头实现。

### 2. 用 `[AvaloniaFact]` 执行测试

`[AvaloniaFact]` 会把测试放到 Avalonia 的 UI 线程上执行，因此可以直接创建窗口和控件：

```csharp
[AvaloniaFact]
public void Should_Add_Numbers()
{
    var window = new MainWindow
    {
        DataContext = new MainWindowViewModel()
    };

    window.Show();

    window.FirstOperandInput.Focus();
    window.KeyTextInput("10");
    window.SecondOperandInput.Text = "20";

    window.AddButton.Focus();
    window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None);

    Assert.Equal("30", window.ResultBox.Text);
}
```

### 3. 两种输入方式

| 方式 | 用途 |
| --- | --- |
| `KeyTextInput(...)` / `KeyPressQwerty(...)` | 模拟真实键盘输入和按键，更接近用户操作。 |
| 直接设置 `TextBox.Text` | 更直接，适合只想验证绑定或命令逻辑的场景。 |

## 测试用例

| 测试 | 验证内容 |
| --- | --- |
| `Should_Add_Numbers` | 输入 10 和 20，点击加号，结果应为 30。 |
| `Cannot_Divide_By_Zero` | 除数为 0 时，应显示“不能除以零！”。 |

## 关键细节

### 为什么需要 `InternalsVisibleTo`

`MainWindow.axaml` 中带 `Name` 的控件会生成内部字段（例如 `FirstOperandInput`、`AddButton`）。测试项目通过 `InternalsVisibleTo` 访问这些字段：

```xml
<InternalsVisibleTo Include="Avalonia.TestableApp.Headless.XUnit" />
```

如果不希望暴露内部字段，也可以在测试中改用 `window.FindControl<Button>("AddButton")` 之类的查找方式。

### xUnit v3 的可执行测试项目

Avalonia.Headless.XUnit 12.x 基于 xUnit v3。项目设置 `OutputType=Exe`，运行 `dotnet test` 时会以独立测试进程执行。

## 与上游示例的差异

- 目标框架：`net11.0` → `net10.0`
- 包版本：改为由 `Directory.Packages.props` 统一管理
- 被测应用：命名空间改为 `Avalonia.TestableApp`
- 界面文字和“除以零”提示改为中文
- 测试断言同步改为中文提示

## 限制

- Headless 测试不会验证真实窗口管理、系统输入法、原生文件对话框等平台行为，这些场景需要 Appium 测试。
- 当前 `TestAppBuilder` 使用默认的无头绘制；如果需要真实像素截图，应改用包含 `UseSkia()` 的配置。
- 这些测试只覆盖本进程内的控件交互，不覆盖应用启动、进程生命周期或安装包。

## 相关链接

- [同仓库的 Appium 测试示例](../Avalonia.TestableApp.Appium)
- [上游示例源码](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/Testing/TestableApp.Headless.XUnit)
- [Avalonia Headless 文档](https://docs.avaloniaui.net/docs/concepts/headless/)