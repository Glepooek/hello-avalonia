# FuncDataTemplate 示例

> 本示例改编自 [Avalonia.Samples 的 FuncDataTemplateSample](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/DataTemplates/FuncDataTemplateSample)。
> 本仓库版本使用 .NET 10、`FluentTheme` 和 CommunityToolkit.Mvvm，界面文字为中文。

## 这个示例演示什么

`FuncDataTemplate<T>` 让你**用 C# 代码创建 DataTemplate**，而不是在 XAML 中写一段固定界面。它需要两个函数：

- `match`：判断这个模板能否处理当前数据；
- `build`：根据数据创建并返回一个控件。

这个示例用 `FuncDataTemplate<Person>` 根据性别动态生成不同的图标：男性、女性和其他性别分别使用不同的 `Path` 图形。

![运行效果](_docs/Result.png)

## 运行

```powershell
dotnet run --project samples/Avalonia.FuncDataTemplateSample
```

## 项目结构

```text
Avalonia.FuncDataTemplateSample/
├── DataTemplates/
│   └── DataTemplateProvider.cs  # FuncDataTemplate 的定义
├── Models/
│   ├── Person.cs
│   └── Sex.cs
├── ViewModels/
│   └── MainWindowViewModel.cs
└── Views/
    └── MainWindow.axaml         # 通过 x:Static 引用 FuncDataTemplate
```

## 关键代码

### 1. 定义 FuncDataTemplate

```csharp
public static FuncDataTemplate<Person> GenderDataTemplate { get; }
    = new FuncDataTemplate<Person>(
        person => person is not null,
        BuildGenderPresenter);
```

`BuildGenderPresenter` 会根据 `Person.Sex` 返回一个 `Path`：

```csharp
private static Control BuildGenderPresenter(Person person)
{
    var path = new Path
    {
        Width = 32,
        Height = 32,
        Stretch = Stretch.Uniform,
        [!ToolTip.TipProperty] = new Binding(nameof(person.SexText)),
    };

    switch (person.Sex)
    {
        case Sex.Diverse: ... break;
        case Sex.Female:  ... break;
        case Sex.Male:    ... break;
        default: return new TextBlock { Text = "不支持" };
    }

    return path;
}
```

### 2. 在 XAML 中引用

因为模板是静态属性，可以用 `x:Static` 直接引用：

```xml
<ContentControl Content="{Binding}"
                ContentTemplate="{x:Static dataTemplates:DataTemplateProvider.GenderDataTemplate}" />
```

`ContentControl.Content` 是当前的 `Person`，`ContentTemplate` 是上面的 `FuncDataTemplate<Person>`，所以 `build` 函数会收到这个 `Person`。

## 什么时候使用 FuncDataTemplate

适合以下场景：

- 模板内容需要根据数据用 C# 动态生成；
- 想复用一段“创建控件”的代码；
- 模板本身不会随运行时状态变化（静态属性即可）。

如果界面结构固定，优先使用 XAML 中的 `DataTemplate` 会更直观。

## 与上游示例的差异

- 目标框架：`net11.0` → `net10.0`
- 主题：`Fluent2Theme` → `FluentTheme`
- MVVM：`ReactiveUI` → `CommunityToolkit.Mvvm`
- 包版本：由 `Directory.Packages.props` 统一管理
- 示例数据和界面文字改为中文
- `ToolTip` 改为显示 `SexText`，并增加中文兜底提示“不支持”

## 相关链接

- [上游示例源码](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/DataTemplates/FuncDataTemplateSample)
- [Avalonia Data Templates 文档](https://docs.avaloniaui.net/docs/basics/user-interface/data-templates)