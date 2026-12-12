# 简单待办清单（SimpleToDoList）

> 改编自 [Avalonia.Samples 的 SimpleToDoList](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/CompleteApps/SimpleToDoList)。
> 本仓库版本使用 .NET 10、`FluentTheme` 和 CommunityToolkit.Mvvm，界面文字为中文。

## 演示内容

一个完整的迷你待办应用：

- 输入内容后添加待办事项；
- 勾选表示已完成；
- 点击垃圾桶按钮删除事项；
- 按 Enter 快速添加；
- 退出时把列表保存到用户 AppData，下次启动自动恢复。

![运行效果](_docs/Final_Result.png)

## 运行

```powershell
dotnet run --project samples/Avalonia.SimpleToDoList
```

## 项目结构

```text
Avalonia.SimpleToDoList/
├── Models/ToDoItem.cs              # 可序列化的数据模型
├── Services/ToDoListFileService.cs # JSON 文件读写
├── ViewModels/
│   ├── MainViewModel.cs            # 列表、添加/删除命令
│   └── ToDoItemViewModel.cs        # 单条待办事项
└── Views/MainWindow.axaml
```

## 关键代码

### 1. 添加与删除

`MainViewModel` 用 `ObservableCollection` 保存列表，用 `[RelayCommand]` 生成命令：

```csharp
[RelayCommand(CanExecute = nameof(CanAddItem))]
private void AddItem()
{
    ToDoItems.Add(new ToDoItemViewModel { Content = NewItemContent });
    NewItemContent = null;
}
```

`NewItemContent` 变化时会自动通知 `AddItemCommand` 重新计算可用状态。

### 2. 在列表中删除指定项

```xml
<Button Command="{Binding #Root.((vm:MainViewModel)DataContext).RemoveItemCommand}"
        CommandParameter="{Binding .}">
```

`CommandParameter` 传入当前 `ToDoItemViewModel`，主 ViewModel 就能从集合里移除它。

### 3. 保存与恢复

保存路径位于：

```text
%AppData%/Avalonia.SimpleToDoList/MyToDoList.txt
```

应用在 `ShutdownRequested` 中异步保存，然后再次调用 `Shutdown()` 完成退出；启动时从同一文件读取。

## 与上游的差异

- 目标框架 `net11.0` → `net10.0`
- `Fluent2Theme` → `FluentTheme`
- 去掉 DevTools 依赖
- `[ObservableProperty]` 改为仓库现有的字段式写法
- 界面文字改为中文

## 相关链接

- [上游示例源码](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/CompleteApps/SimpleToDoList)
- [CommunityToolkit.Mvvm 文档](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/)