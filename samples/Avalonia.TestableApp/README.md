# 被测应用：简单计算器

这个项目本身也是一个 Avalonia 示例应用，同时作为两个测试示例的被测目标：

- [Headless XUnit 测试示例](../Avalonia.TestableApp.Headless.XUnit)
- [Appium 测试示例](../Avalonia.TestableApp.Appium)

## 运行

```powershell
dotnet run --project samples/Avalonia.TestableApp
```

## 功能

窗口中有两个操作数输入框、加/减/乘/除四个按钮和一个结果文本：

- 输入两个数字后点击运算符，显示计算结果。
- 除数为 0 时显示“不能除以零！”。
- 输入框绑定到 `MainWindowViewModel` 的 `FirstOperand`、`SecondOperand`，结果绑定到 `Result`。

## 项目结构

```text
Avalonia.TestableApp/
├── App.axaml
├── Program.cs
├── ViewModels/MainWindowViewModel.cs
└── Views/
    ├── MainWindow.axaml
    └── MainWindow.axaml.cs
```

## 为测试预留的钩子

### `Name`：供 Headless 测试使用

XAML 中的 `Name` 会生成内部字段，Headless 测试可以直接访问：

```csharp
window.FirstOperandInput.Text = "10";
window.AddButton.Focus();
```

这需要被测应用把测试程序集加入 `InternalsVisibleTo`：

```xml
<InternalsVisibleTo Include="Avalonia.TestableApp.Headless.XUnit" />
```

### `AutomationProperties.AutomationId`：供 Appium 使用

Appium 从外部通过 UI 自动化树查找控件，因此关键控件同时设置了 AutomationId：

```xml
<TextBox Name="FirstOperandInput"
         AutomationProperties.AutomationId="FirstOperandInput" />
```

### 为什么要同时保留两者

| 测试类型 | 访问方式 |
| --- | --- |
| Headless | 进程内直接访问控件字段 |
| Appium | 跨进程通过 AutomationId 查找控件 |

这样同一份界面可以同时支持快速的无头测试和真实进程测试。