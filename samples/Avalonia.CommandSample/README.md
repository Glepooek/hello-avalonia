# 命令示例（Commands）

> 改编自 [Avalonia.Samples 的 CommandSample](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/MVVM/CommandSample)。
> 本仓库版本使用 CommunityToolkit.Mvvm 演示两种创建命令的方式。

## 演示内容

| 标签页 | 创建方式 |
| --- | --- |
| 手动创建 RelayCommand | 在构造函数里 `new RelayCommand(...)` |
| 源生成命令 | 使用 `[RelayCommand]` 特性自动生成命令 |

两种方式都能实现：

- 普通同步命令
- 带 `CanExecute` 的命令（输入机器人名称后才可用）
- 异步命令（执行期间自动禁用按钮）

![运行效果](_docs/command_sample_result.gif)

## 运行

```powershell
dotnet run --project samples/Avalonia.CommandSample
```

## 关键代码

### 手动创建

```csharp
OpenThePodBayDoorsFellowRobotCommand = new RelayCommand<string?>(
    OpenThePodBayDoorsFellowRobot,
    _ => CanRobotOpenTheDoor());
```

RobotName 变化时手动通知命令重新计算可用状态。

### 源生成

```csharp
[RelayCommand(CanExecute = nameof(CanRobotOpenTheDoor))]
private void OpenThePodBayDoorsFellowRobot(string? robotName) { ... }

[ObservableProperty]
[NotifyCanExecuteChangedFor(nameof(OpenThePodBayDoorsFellowRobotCommand))]
private string? _robotName;
```

## 与上游的差异

- 上游对比的是 ReactiveUI 和 CommunityToolkit；本仓库统一使用 CommunityToolkit，改为对比“手动创建”和“源生成”两种写法
- 目标框架和主题适配本仓库
- 对话文本改为中文

## 相关链接

- [上游示例源码](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/MVVM/CommandSample)
- [RelayCommand 文档](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/generators/relaycommand)