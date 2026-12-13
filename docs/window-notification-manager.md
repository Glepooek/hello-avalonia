# WindowNotificationManager 通知 API 与样式指南

> 适用范围：Avalonia 12.2.1，以及本仓库的 `Avalonia.DialogManagerSample`。
>
> 本文把两次关于通知的说明整理成一份文档，重点说明类型继承关系、常用 API、运行行为和样式修改方式。

## 1. 先看继承关系与组合关系

### 1.1 核心类型图

```text
INotification
    ▲
    │
Notification : INotification, INotifyPropertyChanged


INotificationManager
    ▲
    │
IManagedNotificationManager : INotificationManager
    ▲
    │
WindowNotificationManager : TemplatedControl, IManagedNotificationManager
```

组合关系：

```text
WindowNotificationManager
    ├─ 继承：TemplatedControl
    ├─ 实现：IManagedNotificationManager
    │           └─ 继承：INotificationManager
    ├─ 创建并管理：NotificationCard : ContentControl
    └─ 展示：INotification 或任意 object 内容
```

关键结论：

1. `WindowNotificationManager` **不是 Window**，而是一个 `TemplatedControl`。
2. `WindowNotificationManager` 不继承 `NotificationCard`，而是**创建并组合**多个 `NotificationCard`。
3. `Notification` 是数据对象，`NotificationCard` 是视觉对象，两者不是继承关系。
4. `IManagedNotificationManager` 在 `INotificationManager` 基础上增加了显示任意内容的能力。

### 1.2 各类型职责

| 类型 | 关系 | 职责 |
| --- | --- | --- |
| `INotificationManager` | 根接口 | `Show(INotification)`、`Close(INotification)`、`CloseAll()` |
| `IManagedNotificationManager` | 继承 `INotificationManager` | 增加 `Show(object)`、`Close(object)`，支持任意内容 |
| `WindowNotificationManager` | 继承 `TemplatedControl`，实现 `IManagedNotificationManager` | 在窗口内显示、排布和关闭通知 |
| `INotification` | 通知接口 | 提供 Title、Message、Type、Expiration、OnClick、OnClose |
| `Notification` | 实现 `INotification`、`INotifyPropertyChanged` | 最常用的通知数据对象 |
| `NotificationCard` | 继承 `ContentControl` | 单条通知的实际视觉卡片 |
| `ReversibleStackPanel` | 继承 `StackPanel` | `WindowNotificationManager` 的内部通知列表容器 |
| `NotificationType` | 枚举 | Information、Success、Warning、Error |
| `NotificationPosition` | 枚举 | 六个显示位置 |

## 2. WindowNotificationManager 的 API

### 2.1 类签名

```csharp
public class WindowNotificationManager : TemplatedControl,
    IManagedNotificationManager,
    INotificationManager
```

### 2.2 构造函数

```csharp
public WindowNotificationManager()
public WindowNotificationManager(TopLevel? host)
```

`TopLevel` 构造函数会把管理器安装到窗口的装饰层，通常覆盖整个窗口。

注意：`InstallFromTopLevel` 在 12.2.1 中是私有方法，不能在业务代码里直接调用。

### 2.3 属性

| 属性 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Position` | `NotificationPosition` | `TopRight` | 通知在管理器区域内的排布位置 |
| `MaxItems` | `int` | `5` | 最多保留多少条未关闭通知 |

`Notifications` 在 12.2.1 中是 `internal`，不是公开 API。业务代码无法直接读取当前通知列表。

### 2.4 方法

```csharp
public void Show(INotification notification)
public void Show(object content)
public void Show(
    object content,
    NotificationType type,
    TimeSpan? expiration = null,
    Action? onClick = null,
    Action? onClose = null,
    string[]? classes = null)

public void Close(INotification notification)
public void Close(object content)
public void CloseAll()
```

`Show(object content)` 的规则：

- 如果 `content` 是 `INotification`，读取它的类型、停留时间和回调；
- 否则按 `NotificationType.Information` 显示；
- 默认停留时间约为 5 秒。

`classes` 会添加到内部 `NotificationCard.Classes`，适合给单条通知增加自定义样式。

## 3. Notification 数据对象

```csharp
public class Notification : INotification, INotifyPropertyChanged
{
    public string? Title { get; set; }
    public string? Message { get; set; }
    public NotificationType Type { get; set; }
    public TimeSpan Expiration { get; set; }
    public Action? OnClick { get; set; }
    public Action? OnClose { get; set; }
}
```

构造函数：

```csharp
public Notification(
    string? title,
    string? message,
    NotificationType type = NotificationType.Information,
    TimeSpan? expiration = null,
    Action? onClick = null,
    Action? onClose = null)
```

重要默认行为：

- `expiration` 为 `null` 时，构造函数使用 5 秒；
- `expiration` 为 `TimeSpan.Zero` 时，通知不自动关闭；
- 点击卡片时先执行 `OnClick`，再关闭卡片；
- 通知关闭时执行 `OnClose`；
- `Notification` 本身是实现 `INotification` 的数据对象，不负责显示。

## 4. 枚举值

### NotificationType

```text
Information
Success
Warning
Error
```

`NotificationCard` 会自动获得对应伪类：

```text
:information
:success
:warning
:error
```

### NotificationPosition

```text
TopLeft
TopRight
BottomLeft
BottomRight
TopCenter
BottomCenter
```

`WindowNotificationManager` 会获得对应伪类：

```text
:topleft
:topright
:bottomleft
:bottomright
:topcenter
:bottomcenter
```

## 5. 运行时行为

### 5.1 必须在 UI 线程调用

`Show`、`Close`、`CloseAll` 内部都会检查 UI 线程：

```csharp
Dispatcher.UIThread.VerifyAccess();
```

后台线程调用时应切回 UI 线程：

```csharp
Dispatcher.UIThread.Post(() => manager.Show("完成"));
```

### 5.2 MaxItems 的裁剪规则

`Show` 添加新通知后会检查活动卡片数量：

- 超过 `MaxItems` 时关闭最早的一条；
- 每次 `Show` 最多关闭一条；
- 运行时降低 `MaxItems` 不会立即裁剪已有通知；
- 建议保持大于 0。

### 5.3 关闭匹配规则

`Close(object content)` 会关闭 `Content.Equals(content)` 的卡片。

因此：

- `Notification` 通常按对象引用匹配；
- 字符串等内容按值匹配；
- 同一内容显示多次时，可能会一起关闭。

### 5.4 通知不会进入系统通知中心

`WindowNotificationManager` 只负责应用窗口内的通知。Avalonia 12.2.1 没有通过它提供 Windows 通知中心等系统级通知能力。

## 6. 通知的视觉结构

Fluent 主题中的 `NotificationCard` 结构可以简化为：

```text
NotificationCard
└── LayoutTransformControl#PART_LayoutTransformControl
    └── Border                  # 阴影、外边距
        └── Border              # 背景、边框、圆角
            └── DockPanel
                ├── Panel#PART_HeaderBar
                │     # 顶部类型色条
                └── ContentPresenter#PART_ContentPresenter
                      # 标题、正文或自定义内容
```

理解这个结构很重要：

- `NotificationCard.Background` 控制整张卡片背景；
- `PART_HeaderBar` 控制顶部类型色条；
- `PART_ContentPresenter` 控制内容区域；
- `NotificationCardBoxShadow` 控制阴影。

## 7. 修改样式：资源覆盖

Fluent 主题通过动态资源引用通知样式。可以在 `App.axaml` 中覆盖这些键：

| 资源键 | 类型 | 作用 |
| --- | --- | --- |
| `NotificationCardWidth` | `double` | 卡片宽度，默认 350 |
| `NotificationCardBackgroundBrush` | `IBrush` | 整张卡片背景 |
| `NotificationCardForegroundBrush` | `IBrush` | 标题和正文颜色 |
| `NotificationCardProgressBackgroundBrush` | `IBrush` | 顶部色条默认背景 |
| `NotificationCardInformationBackgroundBrush` | `IBrush` | Information 顶部色条 |
| `NotificationCardSuccessBackgroundBrush` | `IBrush` | Success 顶部色条 |
| `NotificationCardWarningBackgroundBrush` | `IBrush` | Warning 顶部色条 |
| `NotificationCardErrorBackgroundBrush` | `IBrush` | Error 顶部色条 |
| `NotificationCardBoxShadow` | `BoxShadows` | 卡片阴影 |

示例：

```xml
<Application.Resources>
    <x:Double x:Key="NotificationCardWidth">380</x:Double>

    <SolidColorBrush x:Key="NotificationCardBackgroundBrush"
                     Color="#FFF9FAFB" />
    <SolidColorBrush x:Key="NotificationCardForegroundBrush"
                     Color="#FF111827" />
    <SolidColorBrush x:Key="NotificationCardInformationBackgroundBrush"
                     Color="#FF2563EB" />
    <SolidColorBrush x:Key="NotificationCardSuccessBackgroundBrush"
                     Color="#FF16A34A" />
    <SolidColorBrush x:Key="NotificationCardWarningBackgroundBrush"
                     Color="#FFD97706" />
    <SolidColorBrush x:Key="NotificationCardErrorBackgroundBrush"
                     Color="#FFDC2626" />
</Application.Resources>
```

注意：`NotificationCardErrorBackgroundBrush` 等资源只控制顶部类型色条，不控制整张卡片背景。

## 8. 修改样式：Style 选择器

### 8.1 修改所有卡片

```xml
<Style Selector="NotificationCard">
    <Setter Property="CornerRadius" Value="12" />
    <Setter Property="BorderThickness" Value="1" />
    <Setter Property="BorderBrush" Value="#FFE5E7EB" />
</Style>
```

### 8.2 按通知类型修改

```xml
<Style Selector="NotificationCard:information">
    <Setter Property="Background" Value="#FFF8FAFC" />
    <Setter Property="BorderBrush" Value="#FFBFDBFE" />
</Style>

<Style Selector="NotificationCard:error">
    <Setter Property="Background" Value="#FFFFF1F2" />
    <Setter Property="BorderBrush" Value="#FFFECACA" />
</Style>
```

### 8.3 修改顶部色条

```xml
<Style Selector="NotificationCard /template/ Panel#PART_HeaderBar">
    <Setter Property="Height" Value="5" />
</Style>

<Style Selector="NotificationCard:error /template/ Panel#PART_HeaderBar">
    <Setter Property="Background" Value="#FFDC2626" />
</Style>
```

### 8.4 修改通知之间的间距

```xml
<Style Selector="WindowNotificationManager /template/ ReversibleStackPanel#PART_Items">
    <Setter Property="Spacing" Value="8" />
</Style>
```

### 8.5 给单条通知增加自定义类

```csharp
var notification = new Notification(
    "保存成功",
    "文件已经保存。",
    NotificationType.Success,
    TimeSpan.FromSeconds(3));

manager.Show(
    notification,
    notification.Type,
    notification.Expiration,
    notification.OnClick,
    notification.OnClose,
    classes: ["compact"]);
```

```xml
<Style Selector="NotificationCard.compact">
    <Setter Property="Width" Value="280" />
    <Setter Property="CornerRadius" Value="8" />
</Style>
```

区分：

- `:error` 是通知类型伪类，自动添加；
- `.compact` 是通过 `classes` 参数添加的普通样式类。

## 9. 修改样式：自定义内容

`WindowNotificationManager` 支持显示任意内容：

```csharp
var content = new Border
{
    Padding = new Thickness(16),
    Child = new TextBlock
    {
        Text = "这是一条自定义通知",
        FontSize = 16
    }
};

manager.Show(
    content,
    NotificationType.Information,
    TimeSpan.Zero);
```

这种方式仍会套一层 `NotificationCard`。如果想弱化默认外壳，可以用自定义类和样式：

```xml
<Style Selector="NotificationCard.raw">
    <Setter Property="Background" Value="Transparent" />
    <Setter Property="BorderThickness" Value="0" />
</Style>

<Style Selector="NotificationCard.raw /template/ Panel#PART_HeaderBar">
    <Setter Property="Height" Value="0" />
</Style>
```

```csharp
manager.Show(
    content,
    NotificationType.Information,
    TimeSpan.Zero,
    classes: ["raw"]);
```

## 10. 修改样式：自定义模板

如果资源和 Style 仍不能满足需求，可以重写 `NotificationCard` 的 `ControlTemplate`，但需要保留关键行为：

- `ContentPresenter` 用于显示内容；
- 关闭流程需要让 `IsClosing` 最终触发 `IsClosed`；
- `NotificationClosed` 事件必须被触发，否则管理器不会从列表中移除卡片。

默认模板关键部件：

```text
PART_LayoutTransformControl
PART_HeaderBar
PART_ContentPresenter
```

不建议直接覆盖默认 `ControlTheme` 而不保留关闭动画，否则通知可能看起来关闭了，但内部卡片没有真正移除。

## 11. 当前示例的集成方式

`Avalonia.DialogManagerSample` 的通知链路是：

```text
NotificationContext
    -> DialogManager 映射表
    -> WindowNotificationManager
    -> NotificationCard
```

相关位置：

- `Views/MainWindow.axaml`：登记 `NotificationContext -> WindowNotificationManager`
- `Services/DialogHelper.cs`：查表并调用 `WindowNotificationManager.Show`
- `ViewModels/Shared/NotificationContext.cs`：提供 ShowInfo / ShowError 封装
- `App.axaml`：统一配置通知资源和样式
- `Views/MainWindow.axaml`：管理器位置由 `Grid.Row`、`Grid.Column` 决定

当前示例的 `DialogHelper.ShowNotificationMessage` 默认停留时间是 3 秒，而 `Notification` 自身默认是 5 秒。

## 12. 常见误区

| 误区 | 正确理解 |
| --- | --- |
| `WindowNotificationManager` 是窗口 | 它是窗口内的 `TemplatedControl` |
| 修改 `NotificationCard` 背景就能修改顶部色条 | 顶部色条是 `PART_HeaderBar`，有独立资源键 |
| `Notification` 就是通知卡片 | `Notification` 是数据，`NotificationCard` 是视觉 |
| `MaxItems` 调小会立即裁剪 | 要等下一次 `Show` 才可能关闭最老一条 |
| `Notifications` 可以公开读取 | 12.2.1 中是 `internal` |
| 可以在后台线程直接 Show | 必须回到 UI 线程 |
| `TimeSpan.Zero` 表示立刻关闭 | 实际表示不自动关闭 |
| 当前示例会自动发送系统通知 | 只是窗口内通知，不进入系统通知中心 |

## 13. 最小示例

```xml
<Panel>
    <Grid>
        <Button Content="显示通知"
                Click="ShowNotification_Click" />
    </Grid>

    <WindowNotificationManager
        x:Name="Notifications"
        Position="TopRight"
        MaxItems="5" />
</Panel>
```

```csharp
using Avalonia.Controls.Notifications;

private void ShowNotification_Click(object? sender, RoutedEventArgs e)
{
    Notifications.Show(new Notification(
        "保存成功",
        "文件已经保存。",
        NotificationType.Success,
        TimeSpan.FromSeconds(3)));
}
```

需要关闭全部通知时：

```csharp
Notifications.CloseAll();
```