# 基础 DataTemplate 示例

> 本示例改编自 [Avalonia.Samples 的 BasicDataTemplateSample](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/DataTemplates/BasicDataTemplateSample)。
> 本仓库版本使用 .NET 10、`FluentTheme` 和 CommunityToolkit.Mvvm，界面文字为中文。

## 这个示例演示什么

`DataTemplate` 决定“一个数据对象应该显示成什么样”。这个示例演示四种常见写法：

1. 为基类 `Person` 定义模板；
2. 为派生类 `Student`、`Teacher` 定义更具体的模板；
3. 通过 `ContentTemplate` 按 `x:Key` 复用模板；
4. 通过 `UserControl` 复用一段界面。

![运行效果](_docs/Image_04.png)

## 运行

```powershell
dotnet run --project samples/Avalonia.BasicDataTemplateSample
```

## 项目结构

```text
Avalonia.BasicDataTemplateSample/
├── Models/
│   ├── Person.cs          # 基类，包含姓名、年龄、性别
│   ├── Student.cs         # 学生，增加年级
│   ├── Teacher.cs         # 教师，增加任教学科
│   └── Sex.cs
├── ViewModels/
│   └── MainWindowViewModel.cs
└── Views/
    ├── MainWindow.axaml   # 定义 DataTemplate
    └── PersonView.axaml   # 可复用的 Person 展示控件
```

## 关键代码

### 1. 隐式模板：按数据类型自动选择

```xml
<Window.DataTemplates>
    <DataTemplate DataType="model:Student">
        <TextBlock Text="{Binding Grade, StringFormat='我是 {0} 年级的学生'}" />
    </DataTemplate>

    <DataTemplate DataType="model:Teacher">
        <TextBlock Text="{Binding Subject}" />
    </DataTemplate>
</Window.DataTemplates>
```

当 `ListBox` 渲染 `People` 中的元素时，Avalonia 会根据元素的实际类型自动选择模板。

> 注意模板顺序：更具体的类型要放在前面。这里 `Student`、`Teacher` 都放在基类 `Person` 的显式模板之前使用。

### 2. 显式模板：通过 Key 复用

`Window.Resources` 中定义了一个带 Key 的模板：

```xml
<DataTemplate x:Key="My.DataTemplates.Person" DataType="model:Person">
    ...
</DataTemplate>
```

学生模板中通过 `DynamicResource` 引用它，避免重复写一遍 Person 的字段布局：

```xml
<ContentControl Content="{Binding}"
                ContentTemplate="{DynamicResource My.DataTemplates.Person}" />
```

### 3. 用 UserControl 复用界面

教师模板直接放入一个 `PersonView`：

```xml
<view:PersonView />
```

`PersonView` 的数据上下文会自动继承自父级，因此它可以直接绑定 `Person` 的属性。

### 4. 模型自己的 `ToString()`

如果没有任何模板匹配，控件会把对象显示为 `ToString()` 的内容：

```csharp
return $"{LastName}{FirstName}（{Age} 岁，{SexText}）";
```

## 与上游示例的差异

- 目标框架：`net11.0` → `net10.0`
- 主题：`Fluent2Theme` → `FluentTheme`
- MVVM：`ReactiveUI` → `CommunityToolkit.Mvvm`
- 包版本：由 `Directory.Packages.props` 统一管理
- 示例数据和界面文字改为中文
- 增加 `SexText` 属性，把枚举显示为中文

## 相关链接

- [上游示例源码](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/DataTemplates/BasicDataTemplateSample)
- [Avalonia Data Templates 文档](https://docs.avaloniaui.net/docs/basics/user-interface/data-templates)