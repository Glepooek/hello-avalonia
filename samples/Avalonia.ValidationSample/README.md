# 数据验证示例（Validation）

> 改编自 [Avalonia.Samples 的 ValidationSample](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/MVVM/ValidationSample)。
> 本仓库版本使用 .NET 10、`FluentTheme` 和 CommunityToolkit.Mvvm。

## 演示内容

同一个“邮箱输入框”，用三种方式实现验证：

| 方式 | 实现思路 |
| --- | --- |
| DataAnnotations | `ObservableValidator` + `[Required]` / `[EmailAddress]` 特性 |
| INotifyDataErrorInfo | 手写 `INotifyDataErrorInfo`，自己维护错误字典 |
| Setter 中抛异常 | 在属性 setter 中直接抛异常，由 Avalonia 绑定系统捕获并显示 |

![DataAnnotations](_docs/option1.png)

## 运行

```powershell
dotnet run --project samples/Avalonia.ValidationSample
```

## 项目结构

```text
Avalonia.ValidationSample/
├── ViewModels/
│   ├── MainWindowViewModel.cs
│   ├── ValidationUsingDataAnnotationViewModel.cs
│   ├── ValidationUsingINotifyDataErrorInfoViewModel.cs
│   └── ValidationUsingExceptionInsideSetterViewModel.cs
└── Views/MainWindow.axaml
```

## 三种写法对比

### 1. DataAnnotations（推荐）

```csharp
[ObservableProperty]
[NotifyDataErrorInfo]
[Required]
[EmailAddress]
private string? _eMail;
```

优点：代码最少，规则声明式；缺点：只适合简单规则。

### 2. INotifyDataErrorInfo

`ObservableObject` 负责属性通知，`INotifyDataErrorInfo` 负责错误通知。适合需要动态规则或跨字段校验的场景。

### 3. Setter 中抛异常

```csharp
if (string.IsNullOrEmpty(value))
{
    throw new ArgumentNullException(nameof(EMail), "此字段为必填项");
}
```

优点：直观；缺点：异常用于流程控制，复杂场景不如前两种清晰。

## 与上游的差异

- `ReactiveUI` → `CommunityToolkit.Mvvm`
- 目标框架 `net11.0` → `net10.0`
- `Fluent2Theme` → `FluentTheme`
- 界面文字与错误提示改为中文
- 每个 `TextBox` 增加中文占位提示

## 相关链接

- [上游示例源码](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/MVVM/ValidationSample)
- [ObservableValidator 文档](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/observablevalidator)