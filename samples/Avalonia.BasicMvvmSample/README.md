# 基础 MVVM 示例

> 改编自 [Avalonia.Samples 的 BasicMvvmSample](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/MVVM/BasicMvvmSample)。
> 本仓库版本使用 .NET 10、`FluentTheme` 和 CommunityToolkit.Mvvm。

## 演示内容

两个标签页实现同一个功能：输入名字，显示问候语。

| 标签页 | 实现 |
| --- | --- |
| 手写 INotifyPropertyChanged | 自己维护字段、事件和 `PropertyChanged` |
| CommunityToolkit.Mvvm | 用 `[ObservableProperty]` 自动生成属性通知 |

![运行效果](_docs/result.png)

## 运行

```powershell
dotnet run --project samples/Avalonia.BasicMvvmSample
```

## 手写方式的关键点

- 实现 `INotifyPropertyChanged`
- 在 setter 中检查值是否变化
- 值变化后通知 `Name` 和 `Greeting`

## CommunityToolkit 方式的关键点

```csharp
[ObservableProperty]
[NotifyPropertyChangedFor(nameof(Greeting))]
private string? _name;
```

源生成器会自动生成 `Name` 属性和通知代码。

## 与上游的差异

- 上游的 `ReactiveViewModel` 改为 `ToolkitViewModel`
- `ReactiveUI` → `CommunityToolkit.Mvvm`
- 目标框架和主题适配本仓库
- 界面文字改为中文

## 相关链接

- [上游示例源码](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/MVVM/BasicMvvmSample)
- [CommunityToolkit.Mvvm 文档](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/)