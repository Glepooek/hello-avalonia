# IDataTemplate 示例

> 本示例改编自 [Avalonia.Samples 的 IDataTemplateSample](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/DataTemplates/IDataTemplateSample)。
> 本仓库版本使用 .NET 10、`FluentTheme` 和 CommunityToolkit.Mvvm，界面文字为中文。

## 这个示例演示什么

Avalonia 的 DataTemplate 系统只要求实现一个接口 `IDataTemplate`：

```csharp
public interface IDataTemplate
{
    bool Match(object? data);
    Control? Build(object? data);
}
```

这个示例实现了一个自定义模板选择器 `ShapesTemplateSelector`：

- `Match` 判断数据是不是 `ShapeType`，以及字典里是否有对应模板；
- `Build` 根据数据找到对应的 `DataTemplate` 并创建控件。

`ComboBox` 的每一项都是 `ShapeType` 枚举值，Avalonia 会向上找到 `Window.DataTemplates` 中的选择器，把每个枚举值渲染成对应的形状图标。

![运行效果](_docs/Result.png)

## 运行

```powershell
dotnet run --project samples/Avalonia.IDataTemplateSample
```

## 项目结构

```text
Avalonia.IDataTemplateSample/
├── DataTemplates/
│   └── ShapesTemplateSelector.cs  # 自定义 IDataTemplate
├── Models/
│   └── Shapes.cs                  # ShapeType 枚举
├── ViewModels/
│   └── MainWindowViewModel.cs
└── Views/
    └── MainWindow.axaml           # 在 Window.DataTemplates 中使用选择器
```

## 关键代码

### 1. 用 `[Content]` 收集子模板

```csharp
[Content]
public Dictionary<string, IDataTemplate> AvailableTemplates { get; } = new();
```

`[Content]` 让 XAML 中直接写在选择器内部的子元素自动加入这个字典：

```xml
<dataTemplates:ShapesTemplateSelector>
    <DataTemplate x:Key="RedCircle" DataType="model:ShapeType">
        <Ellipse Width="50" Height="50" Fill="Red" />
    </DataTemplate>
    <DataTemplate x:Key="BlueSquare" DataType="model:ShapeType">
        <Rectangle Width="50" Height="50" Fill="Blue" />
    </DataTemplate>
    ...
</dataTemplates:ShapesTemplateSelector>
```

### 2. Match 决定是否接受数据

```csharp
public bool Match(object? data)
{
    var key = data?.ToString();
    return data is ShapeType
           && !string.IsNullOrEmpty(key)
           && AvailableTemplates.ContainsKey(key);
}
```

### 3. Build 创建控件

```csharp
public Control? Build(object? param)
{
    var key = param?.ToString()
        ?? throw new ArgumentNullException(nameof(param));

    return AvailableTemplates[key].Build(param);
}
```

## 数据模板的查找路径

`ShapesTemplateSelector` 放在 `Window.DataTemplates` 中。`ComboBox` 的每一项没有自己的 `ItemTemplate`，所以查找顺序会走到窗口级别，最终使用这个选择器。

如果给 `ComboBox.ItemTemplate` 单独设置模板，它会优先于 `Window.DataTemplates`，选择器就不会被使用了。

## 与上游示例的差异

- 目标框架：`net11.0` → `net10.0`
- 主题：`Fluent2Theme` → `FluentTheme`
- MVVM：`ReactiveUI` → `CommunityToolkit.Mvvm`
- 包版本：由 `Directory.Packages.props` 统一管理
- 界面文字改为中文

## 相关链接

- [上游示例源码](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/DataTemplates/IDataTemplateSample)
- [Avalonia Data Templates 文档](https://docs.avaloniaui.net/docs/basics/user-interface/data-templates)