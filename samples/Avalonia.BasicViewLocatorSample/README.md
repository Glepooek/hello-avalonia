# 基础 ViewLocator 示例

> 本示例改编自 [Avalonia.Samples 的 BasicViewLocatorSample](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/Routing/BasicViewLocatorSample)。
> 本仓库版本使用 .NET 10、`FluentTheme` 和 CommunityToolkit.Mvvm，界面文字为中文。

## 这个示例演示什么

ViewLocator 用一个集中规则，把 **ViewModel 自动映射到对应的 View**：

```text
FirstPageViewModel  ->  FirstPageView
SecondPageViewModel ->  SecondPageView
```

这样主窗口只需要绑定 `CurrentPage`，不需要为每个页面写 `switch` 或 `DataTemplate`。

![运行效果](_docs/result.png)

## 运行

```powershell
dotnet run --project samples/Avalonia.BasicViewLocatorSample
```

## 项目结构

```text
Avalonia.BasicViewLocatorSample/
├── ViewLocator.cs                 # ViewModel -> View 的映射规则
├── ViewModels/
│   ├── PageViewModelBase.cs       # 页面公共基类
│   ├── MainWindowViewModel.cs     # 页面列表与前进/后退命令
│   ├── FirstPageViewModel.cs
│   ├── SecondPageViewModel.cs
│   └── ThirdPageViewModel.cs
└── Views/
    ├── MainWindow.axaml
    ├── FirstPageView.axaml
    └── SecondPageView.axaml
```

> 注意：上游示例故意**没有**提供 `ThirdPageView`，用来演示找不到视图时的兜底提示。本仓库保留了这个设计，你可以自己补上 `ThirdPageView` 作为练习。

## 关键代码

### 1. 注册 ViewLocator

```xml
<Application.DataTemplates>
    <local:ViewLocator />
</Application.DataTemplates>
```

把它放进 `Application.DataTemplates` 后，整个应用都能使用这个规则。

### 2. ViewModel -> View 的命名约定

```csharp
var name = data.GetType().FullName!.Replace("ViewModel", "View");
var type = Type.GetType(name);
```

例如：

```text
Avalonia.BasicViewLocatorSample.ViewModels.SecondPageViewModel
                    ↓
Avalonia.BasicViewLocatorSample.Views.SecondPageView
```

找到类型后，用 `Activator.CreateInstance` 创建视图；找不到时返回一个 `TextBlock` 显示提示。

### 3. 页面切换

`MainWindowViewModel` 维护一个页面数组：

```csharp
private readonly PageViewModelBase[] _pages =
[
    new FirstPageViewModel(),
    new SecondPageViewModel(),
    new ThirdPageViewModel(),
];
```

`CurrentPage` 变化时，`TransitioningContentControl` 会用 ViewLocator 创建对应的 View：

```xml
<TransitioningContentControl Content="{Binding CurrentPage}" />
```

前进/后退按钮通过 `RelayCommand` 控制当前位置，并根据当前页面的 `CanNavigateNext` / `CanNavigatePrevious` 自动可用或禁用。

## 导航规则

| 页面 | 上一步 | 下一步 |
| --- | --- | --- |
| 第一页 | 不可用 | 可用 |
| 第二页 | 可用 | 邮箱包含 `@` 且密码非空时可用 |
| 第三页 | 可用 | 不可用 |

## 与上游示例的差异

- 目标框架：`net11.0` → `net10.0`
- 主题：`Fluent2Theme` → `FluentTheme`
- MVVM：`ReactiveUI` → `CommunityToolkit.Mvvm`
- 包版本：由 `Directory.Packages.props` 统一管理
- 界面文字改为中文
- 去掉了 ReactiveUI 的 DataAnnotations 验证配置，保留“邮箱 + 密码”控制下一步是否可用的核心行为

## 相关链接

- [上游示例源码](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/Routing/BasicViewLocatorSample)
- [Avalonia View Locator 文档](https://docs.avaloniaui.net/docs/concepts/view-locator)