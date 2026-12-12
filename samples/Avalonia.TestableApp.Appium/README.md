# Appium 测试示例

> 本示例改编自 [Avalonia.Samples 的 TestableApp.Appium](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/Testing/TestableApp.Appium)。
> 被测应用位于本仓库的 [`samples/Avalonia.TestableApp`](../Avalonia.TestableApp)。

## 这个示例演示什么

Appium 测试会启动真实的桌面进程，再通过操作系统的 UI 自动化接口查找控件、输入文字、点击按钮。它适合验证 Headless 测试覆盖不到的行为：

- 应用能否真正启动
- 窗口和控件是否出现在操作系统自动化树中
- 键盘、输入法等真实输入链路
- 进程启动和退出

这个示例用 Appium + WinAppDriver 测试简单计算器的加法和除零提示。

## 前置条件

1. **Windows**：本仓库的 `AppSession` 使用 `WindowsDriver`，目前只支持 Windows。
2. **WinAppDriver**：需要监听 `http://127.0.0.1:4723`。
3. **先构建应用**：测试会直接启动 `Avalonia.TestableApp.exe`。
4. **显式打开开关**：Appium 测试会接管鼠标和键盘，因此只有设置 `HELLO_AVALONIA_APPIUM=1` 才会真正执行。

## 运行

先构建被测应用：

```powershell
dotnet build samples/Avalonia.TestableApp
```

启动 WinAppDriver 后，在另一个终端运行：

```powershell
$env:HELLO_AVALONIA_APPIUM = "1"
dotnet test samples/Avalonia.TestableApp.Appium
```

未设置开关时，测试会被自动跳过，而不是失败。

## 项目结构

```text
Avalonia.TestableApp.Appium/
├── AssemblyInfo.cs      # 关闭测试并行化
└── CalculatorTests.cs   # 两个 Appium 测试
```

测试复用了仓库的公共辅助代码：

```text
tests/Avalonia.Appium.Common/
├── AppiumFactAttribute.cs  # 环境检查与跳过逻辑
├── AppSession.cs           # 启动/关闭应用、桌面锁、Unicode 输入
└── UnicodeKeyboard.cs      # 绕过输入法的输入实现
```

## 测试如何执行

### 1. `AppiumFact` 决定是否运行

```csharp
[AppiumFact(App)]
public void Should_Add_Numbers()
```

`AppiumFact` 会依次检查：

- 当前是否为 Windows；
- `HELLO_AVALONIA_APPIUM` 是否等于 `1`；
- WinAppDriver 是否正在监听 4723 端口；
- 被测应用的 exe 是否已经构建。

任何一项不满足，测试都会以跳过（Skip）结束，并给出原因。

### 2. `AppSession` 管理真实应用

```csharp
using var app = new AppSession(App);
```

`AppSession` 负责：

- 通过 WinAppDriver 启动 `Avalonia.TestableApp.exe`；
- 拿机器级桌面锁，避免多个 Appium 测试同时争抢鼠标键盘；
- 提供 `ById`、`ByName`、`TypeInto` 等便捷方法；
- 在 `Dispose` 时退出应用；如果应用没有及时退出，会强制结束进程。

### 3. 通过 AutomationId 查找控件

```csharp
var firstOperandInput = app.ById("FirstOperandInput");
var addButton = app.ById("AddButton");

firstOperandInput.Clear();
app.TypeInto(firstOperandInput, "10");
addButton.Click();
```

被测窗口的关键控件都设置了 `AutomationProperties.AutomationId`：

| 控件 | AutomationId |
| --- | --- |
| 第一个操作数输入框 | `FirstOperandInput` |
| 第二个操作数输入框 | `SecondOperandInput` |
| 加号按钮 | `AddButton` |
| 减号按钮 | `SubtractButton` |
| 乘号按钮 | `MultiplyButton` |
| 除号按钮 | `DivideButton` |
| 结果文本 | `ResultBox` |

Headless 测试使用同一批控件的 `Name` 生成字段，Appium 测试则通过 AutomationId 从外部查找，两种测试互不影响。

### 4. 为什么使用 `TypeInto` 而不是 `SendKeys`

WinAppDriver 的 `SendKeys` 发送的是虚拟键，中文输入法可能把 `abc3` 组合成拼音候选。`AppSession.TypeInto` 使用 Unicode 键盘事件，直接产生 `WM_CHAR`，可以绕过输入法组合。

## 测试用例

| 测试 | 验证内容 |
| --- | --- |
| `Should_Add_Numbers` | 输入 10 和 20，点击加号，结果应为 30。 |
| `Cannot_Divide_By_Zero` | 第二个操作数为 0 时点击除号，应显示“不能除以零！”。 |

## 与上游示例的差异

- 使用仓库共享的 `AppSession` 替代上游的 `DefaultAppFixture`，这样可以在未启用时安全跳过，并复用桌面锁和进程清理逻辑。
- 增加 `HELLO_AVALONIA_APPIUM=1` 开关，避免 `dotnet test hello-avalonia.slnx` 默认接管鼠标键盘。
- 包版本改为由 `Directory.Packages.props` 统一管理（本仓库当前为 `Appium.WebDriver` 4.4.5）。
- 被测应用使用中文界面，测试断言同步改为中文提示。
- 为关键控件补充 `AutomationProperties.AutomationId`，让 UIA 查找更稳定。

## 常见问题

### 测试全部显示为 SKIP

按顺序检查：

1. Windows 环境；
2. 是否设置了 `HELLO_AVALONIA_APPIUM=1`；
3. WinAppDriver 是否已启动并监听 4723；
4. 是否已构建 `samples/Avalonia.TestableApp`。

### 找不到应用 exe

先运行：

```powershell
dotnet build samples/Avalonia.TestableApp
```

`AppPaths` 会在 `samples/Avalonia.TestableApp/bin/Debug` 和 `bin/Release` 下查找 exe。

### 输入文字变成拼音候选

使用 `app.TypeInto(...)`，不要直接使用 WinAppDriver 的 `SendKeys`。

### 测试会接管鼠标和键盘吗

会。因此默认跳过，只有显式设置 `HELLO_AVALONIA_APPIUM=1` 才会运行。

## 相关链接

- [同仓库的 Headless XUnit 测试示例](../Avalonia.TestableApp.Headless.XUnit)
- [上游示例源码](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/Testing/TestableApp.Appium)
- [WinAppDriver 文档](https://github.com/microsoft/WinAppDriver)
- [Appium 官网](https://appium.io/)