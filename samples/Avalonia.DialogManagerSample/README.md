# 对话框管理器示例（Dialog Manager Sample）

> 本示例改编自 [Avalonia.Samples 的 DialogManagerSample](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/ViewInteraction/DialogManagerSample)。
> 本仓库版本使用 .NET 10、仓库统一管理的 Avalonia 12.2.x 包版本和 `FluentTheme`，界面文字为中文。

## 一句话理解核心设计

> **ViewModel 不直接持有窗口，而是把自己登记到一张映射表；需要操作界面时，再通过这张表找到对应的 `Visual` 和 `TopLevel`。**

这个示例要解决的不是“怎么弹窗”，而是：

**当 ViewModel 不能直接引用 View 时，它怎样仍然能够打开文件选择框、显示对话框和发送通知？**

## 这个示例解决什么问题

在 MVVM 应用中，ViewModel 不应该直接创建窗口或操作控件。但下面这些操作又都需要拿到界面对象：

- 打开文件选择框需要 `TopLevel.StorageProvider`；
- 弹出对话框需要 `Window`；
- 显示通知需要 `WindowNotificationManager`。

本示例没有让 ViewModel 直接持有这些对象，而是增加了一层很薄的桥接：

```text
ViewModel / Context
        │
        │ 通过 XAML 登记
        ▼
DialogManager 的映射表
        │
        │ 根据上下文查找
        ▼
Visual -> TopLevel -> 具体界面能力
```

## 核心设计：一张登记表，两条解耦链路

整个示例由两条链路组成。

### 链路一：交互链路

ViewModel 通过 `DialogManager` 找到自己对应的 Visual，再通过 `TopLevel` 获得文件选择、窗口或通知能力。

```text
IDialogParticipant
        │
        ▼
DialogManager
        │  Dictionary<IDialogParticipant, Visual>
        ▼
Visual
        │  TopLevel.GetTopLevel(...)
        ▼
Window / StorageProvider / WindowNotificationManager
```

### 链路二：渲染链路

对话框窗口里放入的是 ViewModel；全局 `DataTemplate` 负责决定它应该显示成哪个 View。

```text
InputDialogViewModel
        │
        │  Application.DataTemplates
        ▼
InputDialogView
```

这两条链路合起来，才让 ViewModel 既不需要引用具体 View，也不需要直接创建窗口。

## 设计在哪些文件里

| 文件 | 在设计中承担的角色 |
| --- | --- |
| `Services/DialogManager.cs` | 核心：维护上下文与 Visual 的映射表 |
| `Services/DialogHelper.cs` | 使用映射表，提供文件选择、窗口对话框和通知的扩展方法 |
| `Services/IDialogParticipant.cs` | 标记接口，表示一个上下文可以参与对话框操作 |
| `Views/MainWindow.axaml` | 登记主 ViewModel 和通知上下文 |
| `Views/InputDialogView.axaml` | 登记输入对话框 ViewModel |
| `App.axaml` | 注册 `InputDialogViewModel -> InputDialogView` 的全局 DataTemplate |
| `ViewModels/MainWindowViewModel.cs` | 展示如何调用对话框能力 |
| `ViewModels/InputDialogViewModel.cs` | 展示对话框如何返回结果 |

## 从代码看核心设计

### 1. 登记：在 XAML 中建立上下文与 Visual 的关系

`MainWindow` 把自己的 DataContext 登记到窗口上：

```xml
<Window xmlns:services="using:Avalonia.DialogManagerSample.Services"
        services:DialogManager.Register="{Binding}">
```

点击“显示信息”或“显示错误”时，实际使用的是另一个上下文 `NotificationContext`，它登记到通知管理器上：

```xml
<WindowNotificationManager
    services:DialogManager.Register="{Binding NotificationContext}" />
```

输入对话框也遵循同一模式：

```xml
<UserControl
    services:DialogManager.Register="{Binding}">
```

三处登记的含义分别是：

| 上下文 | 登记的 Visual | 用途 |
| --- | --- | --- |
| `MainWindowViewModel` | `MainWindow` | 找到主窗口和文件选择能力 |
| `NotificationContext` | `WindowNotificationManager` | 直接找到通知管理器 |
| `InputDialogViewModel` | `InputDialogView` | 找到当前对话框窗口并返回结果 |

**关键点：映射表登记的不是“ViewModel -> View”，而是“上下文 -> Visual”。**

### 2. 保存：DialogManager 维护映射表

核心数据结构位于 `Services/DialogManager.cs`：

```csharp
private static readonly Dictionary<IDialogParticipant, Visual> RegistrationMapper;
```

`DialogManager` 监听附加属性 `Register` 的变化：

- 新值不为空：把 `上下文 -> Visual` 写入映射表；
- 旧值被替换：删除旧登记；
- Visual 从可视化树移除：删除登记，避免对话框关闭后继续持有界面对象。

查询入口也只有两个：

```csharp
DialogManager.GetVisualForContext(context);
DialogManager.GetTopLevelForContext(context);
```

前者回答“这个上下文对应的界面元素是谁”，后者回答“这个界面元素属于哪个窗口”。

这是整个项目的设计核心。

### 3. 使用：DialogHelper 负责查表并执行操作

`Services/DialogHelper.cs` 把查表过程包装成 ViewModel 可以直接调用的扩展方法。

所有方法都遵循同一条路径：

```text
context
    -> DialogManager.GetVisualForContext / GetTopLevelForContext
    -> 得到具体界面对象
    -> 执行文件选择、显示窗口或发送通知
```

不同操作使用的界面对象不同：

| 扩展方法 | 查表后得到的对象 | 执行的操作 |
| --- | --- | --- |
| `OpenFileDialogAsync` | `TopLevel` | 调用 `StorageProvider.OpenFilePickerAsync` |
| `ShowDialogWindow<T>` | `Window` | 创建新窗口并调用 `ShowDialog<T>` |
| `ReturnResultFromDialogWindow` | 当前对话框 `Window` | 调用 `Close(result)` |
| `ShowNotificationMessage` | `WindowNotificationManager` | 调用 `Show(notification)` |

例如，打开文件选择框的核心代码是：

```csharp
var topLevel = DialogManager.GetTopLevelForContext(context)
               ?? throw new InvalidOperationException(
                   "No TopLevel was resolved for the given context.");

var storageFiles = await topLevel.StorageProvider.OpenFilePickerAsync(
    new FilePickerOpenOptions
    {
        AllowMultiple = selectMany,
        Title = title ?? "选择文件"
    });
```

ViewModel 最后只看到：

```csharp
var results = await this.OpenFileDialogAsync("选择一些文件");
```

它不需要知道 `TopLevel` 或 `StorageProvider` 从哪里来。

### 4. 渲染：DataTemplate 决定 ViewModel 显示成哪个 View

`ShowDialogWindow<T>` 创建的新窗口只负责放入内容：

```csharp
var dialog = new Window
{
    Title = windowTitle,
    Content = content,
    ...
};

return await dialog.ShowDialog<T>(ownerWindow);
```

这里的 `content` 是 `InputDialogViewModel`，不是 `InputDialogView`。

Avalonia 会通过 `App.axaml` 中的全局模板完成渲染：

```xml
<DataTemplate DataType="viewModels:InputDialogViewModel">
    <views:InputDialogView />
</DataTemplate>
```

因此，交互链路和渲染链路是分开的：

- `DialogManager` 负责“让 ViewModel 找到界面能力”；
- `DataTemplate` 负责“让 ViewModel 显示成具体 View”。

### 5. 完整流程：询问用户名

以“询问用户名”为例，完整调用链如下：

1. `MainWindowViewModel` 创建 `InputDialogViewModel`。
2. 调用 `ShowDialogWindow<string?>("问题", dialogViewModel)`。
3. `DialogHelper` 通过主 ViewModel 找到已登记的 `MainWindow`。
4. 新建一个 `Window`，把 `InputDialogViewModel` 作为 `Content`。
5. `App.axaml` 中的全局 `DataTemplate` 把它渲染成 `InputDialogView`。
6. `InputDialogView` 通过附加属性登记自己的 ViewModel。
7. 用户点击“确定”，调用 `ReturnResultFromDialogWindow(InputText)`。
8. `DialogHelper` 根据当前 ViewModel 找到对话框窗口，并执行 `Window.Close(result)`。
9. 调用方的 `await dialog.ShowDialog<string?>()` 拿到结果。
10. 对话框从可视化树移除，`DialogManager` 删除对应登记。

这条流程体现了设计的核心目标：

**对话框 ViewModel 不需要知道父窗口是谁，也不需要知道调用方是谁；它只需要找到自己对应的 Visual。**

## 为什么这样设计

### 为什么 `IDialogParticipant` 是空接口？

它不负责定义具体操作，只负责标记：

> “这个 ViewModel 或上下文可以作为对话框操作的发起者。”

有了这个类型，`DialogManager` 可以把不同 ViewModel 统一放进同一张登记表，`DialogHelper` 也可以为它们提供同一组扩展方法。

### 为什么登记的是 `Visual`，不是 `Window`？

因为不同操作需要的界面对象并不相同：

- 文件选择需要 `TopLevel`；
- 对话框需要 `Window`；
- 通知需要 `WindowNotificationManager`。

`Visual` 是更通用的中间层，三种对象都能通过它向上找到所属的 `TopLevel`。

### 为什么 ViewModel 可以直接调用这些扩展方法？

因为 ViewModel 已经通过 XAML 登记了自己对应的 Visual。扩展方法只需要拿到 `IDialogParticipant`，就能查表并完成操作。

ViewModel 不需要保存窗口引用，也不需要知道 View 的具体类型。

## 设计边界

这是一个轻量级、教学型的实现，不是完整的生产级对话框服务。

- 当前实现假设每个上下文只对应一个 `Visual`，适合单窗口示例。
- `DialogManager` 使用静态 `Dictionary` 保存映射；多窗口、多线程场景需要进一步设计。
- 登记的清理依赖 Visual 从可视化树卸载；如果视图被缓存并重新挂载，需要额外处理重新登记。
- `ShowDialogWindow` 要求当前 `TopLevel` 是 `Window`，因此只适用于桌面应用。
- 文件选择框依赖当前平台的存储提供程序；在不支持桌面存储的平台上会不可用。
- 如果应用需要多窗口、多对话框或更明确的依赖边界，可以进一步把 `DialogHelper` 抽取为注入的对话框服务接口。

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

## 与上游示例的差异

- 目标框架：`net11.0` -> `net10.0`
- 主题：`Fluent2Theme` -> 仓库统一的 `FluentTheme`
- 包版本：改为由 `Directory.Packages.props` 统一管理
- 界面文字：改为中文
- `[ObservableProperty]`：改为仓库现有的字段式写法（`[ObservableProperty] private string _promptText;`）

## 相关链接

- [上游示例源码](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/ViewInteraction/DialogManagerSample)
- [Avalonia TopLevel 文档](https://docs.avaloniaui.net/docs/fundamentals/top-level)
- [CommunityToolkit.Mvvm 文档](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/)