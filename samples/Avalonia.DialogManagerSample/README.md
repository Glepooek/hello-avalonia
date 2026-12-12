# 对话框管理器示例（Dialog Manager Sample）

> 本示例改编自 [Avalonia.Samples 的 DialogManagerSample](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/ViewInteraction/DialogManagerSample)。
> 本仓库版本使用 .NET 10、仓库统一管理的 Avalonia 12.1.x 包版本和 `FluentTheme`，界面文字为中文。

## 这个示例解决什么问题

在 MVVM 应用中，ViewModel 不应该直接创建窗口或操作控件，但“打开文件选择框”“弹出一个输入窗口”“显示通知”又都需要拿到界面对象（`TopLevel`、`Window`、`WindowNotificationManager`）。

这个示例用三个小组件把这件事拆开：

| 组件 | 作用 |
| --- | --- |
| `IDialogParticipant` | 空接口，用来标记“这个 ViewModel 或上下文可以发起对话框”。 |
| `DialogManager` | 附加属性，把 ViewModel 和它对应的 `Visual` 登记到一张映射表里。 |
| `DialogHelper` | 扩展方法，通过映射表找到 `TopLevel`，再执行文件选择、显示窗口、发送通知等操作。 |

这样，ViewModel 只需要实现 `IDialogParticipant`，然后调用 `this.OpenFileDialogAsync()`、`this.ShowDialogWindow(...)` 即可，不需要直接引用具体的窗口类型。

## 运行

```powershell
dotnet run --project samples/Avalonia.DialogManagerSample
```

## 界面功能

| 按钮 | 行为 |
| --- | --- |
| 选择文件 | 打开系统文件选择框，可多选；选中的路径会写入右侧结果列表。 |
| 询问用户名 | 弹出一个输入对话框，返回用户输入的名字；取消时返回 `null`。 |
| 显示信息 | 在窗口右上角显示一条 Information 通知。 |
| 显示错误 | 在窗口右上角显示一条 Error 通知。 |
| 清空日志 | 清空右侧的结果列表。 |

![运行效果](_docs/result.png)

## 项目结构

```text
Avalonia.DialogManagerSample/
├── App.axaml                 # 注册 InputDialogViewModel -> InputDialogView 的全局 DataTemplate
├── Services/
│   ├── DialogManager.cs      # 附加属性 + ViewModel/Visual 映射表
│   ├── DialogHelper.cs       # 文件对话框、窗口对话框、通知的扩展方法
│   └── IDialogParticipant.cs # 标记接口
├── ViewModels/
│   ├── MainWindowViewModel.cs
│   ├── InputDialogViewModel.cs
│   ├── ViewModelBase.cs
│   └── Shared/NotificationContext.cs
└── Views/
    ├── MainWindow.axaml
    └── InputDialogView.axaml
```

## 核心代码

### 1. 在 XAML 中登记 ViewModel

`MainWindow` 把自身的 `DataContext`（也就是 `MainWindowViewModel`）登记给 `DialogManager`：

```xml
<Window xmlns:services="using:Avalonia.DialogManagerSample.Services"
        services:DialogManager.Register="{Binding}">
```

通知管理器则登记另一个上下文 `NotificationContext`：

```xml
<WindowNotificationManager services:DialogManager.Register="{Binding NotificationContext}" />
```

`DialogManager` 监听附加属性的变化：

- 新值不为空：把 `ViewModel -> Visual` 写入映射表。
- 旧值不为空：从映射表移除。
- Visual 从可视化树移除时：自动取消登记，避免对话框关闭后残留引用。

### 2. 通过扩展方法操作对话框

`DialogHelper` 会先根据 ViewModel 找到登记过的 Visual，再通过 `TopLevel.GetTopLevel(...)` 找到窗口：

```csharp
var results = await this.OpenFileDialogAsync("选择一些文件");
```

```csharp
var dialogViewModel = new InputDialogViewModel("请输入你的名字：", Environment.UserName);
var userName = await this.ShowDialogWindow<string?>("问题", dialogViewModel);
```

### 3. 对话框如何返回结果

输入对话框的 ViewModel 实现 `IDialogParticipant`，它的 `InputDialogView` 同样通过 `services:DialogManager.Register="{Binding}"` 完成登记。点击“确定”时：

```csharp
this.ReturnResultFromDialogWindow(InputText);
```

`ReturnResultFromDialogWindow` 找到当前对话框窗口并调用 `Window.Close(result)`，`await dialog.ShowDialog<string?>(ownerWindow)` 就会拿到这个结果。

## “询问用户名”的完整流程

1. `MainWindowViewModel` 创建 `InputDialogViewModel`。
2. `ShowDialogWindow<string?>` 找到主窗口，创建一个新的 `Window`，把 ViewModel 作为 `Content`。
3. `App.axaml` 中注册的全局 `DataTemplate` 把 `InputDialogViewModel` 渲染成 `InputDialogView`。
4. `InputDialogView` 登记自己的 ViewModel。
5. 用户点击“确定”或“取消”，`ReturnResultFromDialogWindow` 关闭对话框并返回结果。
6. 对话框从可视化树移除，`DialogManager` 自动取消登记。

## 与上游示例的差异

- 目标框架：`net11.0` → `net10.0`
- 主题：`Fluent2Theme` → 仓库统一的 `FluentTheme`
- 包版本：改为由 `Directory.Packages.props` 统一管理
- 界面文字：改为中文
- `[ObservableProperty]`：改为仓库现有的字段式写法（`[ObservableProperty] private string _promptText;`）

## 注意事项

- `DialogManager` 使用静态 `Dictionary` 保存映射，适合演示和单窗口场景；多窗口、多线程场景需要进一步设计。
- `ShowDialogWindow` 要求当前 `TopLevel` 是 `Window`，因此只适用于桌面应用。
- 文件选择框依赖当前平台的存储提供程序；在不支持桌面存储的平台上会不可用。

## 相关链接

- [上游示例源码](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/ViewInteraction/DialogManagerSample)
- [Avalonia TopLevel 文档](https://docs.avaloniaui.net/docs/fundamentals/top-level)
- [CommunityToolkit.Mvvm 文档](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/)