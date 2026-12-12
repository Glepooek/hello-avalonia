# 评分控件示例（RatingControl）

> 本示例改编自 [Avalonia.Samples 的 RatingControlSample](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/CustomControls/RatingControlSample)。
> 本仓库版本使用 .NET 10、`FluentTheme` 和 CommunityToolkit.Mvvm，界面文字为中文。

## 这个示例演示什么

这个示例从零实现一个可以点击的星级评分控件，演示自定义 `TemplatedControl` 的完整流程：

- 用 `StyledProperty` 定义可样式化的 `NumberOfStars`；
- 用 `DirectProperty` 定义可双向绑定、可验证的 `Value`；
- 用 `ControlTheme` 定义控件模板；
- 用 `[TemplatePart]` 找到模板中的 `ItemsControl`；
- 用 `MultiBinding` + 转换器决定哪些星星显示为选中状态；
- 用数据验证显示错误状态。

![设计草图](_docs/Sketch.png)

![运行效果](_docs/img/result.png)

## 运行

```powershell
dotnet run --project samples/Avalonia.RatingControlSample
```

## 项目结构

```text
Avalonia.RatingControlSample/
├── Controls/
│   └── RatingControl.cs              # 自定义控件
├── Converter/
│   └── IsSmallerOrEqualConverter.cs  # 比较星星序号和当前评分
├── Themes/
│   └── RatingControlTheme.axaml      # ControlTheme 和控件模板
├── ViewModels/
│   └── MainWindowViewModel.cs
└── Views/
    └── MainWindow.axaml
```

## 关键代码

### 1. StyledProperty：星星数量

`NumberOfStars` 需要能被样式修改，因此使用 `StyledProperty`，并通过 `coerce` 保证最小值为 1：

```csharp
public static readonly StyledProperty<int> NumberOfStarsProperty =
    AvaloniaProperty.Register<RatingControl, int>(
        nameof(NumberOfStars),
        defaultValue: 5,
        coerce: CoerceNumberOfStars);
```

### 2. DirectProperty：当前评分

`Value` 不需要样式系统参与，但需要双向绑定和数据验证，因此使用 `DirectProperty`：

```csharp
public static readonly DirectProperty<RatingControl, int> ValueProperty =
    AvaloniaProperty.RegisterDirect<RatingControl, int>(
        nameof(Value),
        o => o.Value,
        (o, v) => o.Value = v,
        defaultBindingMode: BindingMode.TwoWay,
        enableDataValidation: true);
```

### 3. TemplatePart：找到模板中的控件

```csharp
[TemplatePart("PART_StarsPresenter", typeof(ItemsControl))]
public class RatingControl : TemplatedControl
```

模板被应用时，通过 `OnApplyTemplate` 找到 `PART_StarsPresenter`，并监听 `PointerReleased`：

```csharp
_starsPresenter = e.NameScope.Find("PART_StarsPresenter") as ItemsControl;
_starsPresenter.PointerReleased += StarsPresenter_PointerReleased;
```

点击星星时，把星星的 `DataContext`（序号）写入 `Value`。

### 4. ControlTheme：把外观放进主题

`Themes/RatingControlTheme.axaml` 定义了 `ControlTheme`：

```xml
<ControlTheme x:Key="{x:Type controls:RatingControl}"
              TargetType="controls:RatingControl">
    <Setter Property="Template">
        <ControlTemplate>
            ...
        </ControlTemplate>
    </Setter>
</ControlTheme>
```

然后在 `App.axaml` 中加载：

```xml
<ResourceInclude Source="/Themes/RatingControlTheme.axaml" />
```

### 5. 哪些星星显示为选中

每一颗星是一个 `Path`，通过 `MultiBinding` 比较“星星序号”和“当前评分”：

```xml
<Classes.selected>
    <MultiBinding Converter="{StaticResource IsSmallerOrEqualConverter}">
        <Binding />
        <Binding RelativeSource="{RelativeSource AncestorType=controls:RatingControl}" Path="Value" />
    </MultiBinding>
</Classes.selected>
```

## 在应用中使用

```xml
<controls:RatingControl NumberOfStars="{Binding NumberOfStars}"
                        Value="{Binding RatingValue}" />
```

ViewModel 中的 `RatingValue` 带有 `[Range(0, 5)]`，超出范围时会进入验证错误状态。

## 与上游示例的差异

- 目标框架：`net11.0` → `net10.0`
- 主题：`Fluent2Theme` → `FluentTheme`
- 包版本：由 `Directory.Packages.props` 统一管理
- 界面文字改为中文
- `[ObservableProperty]` 改为仓库现有的字段式写法

## 相关链接

- [上游示例源码](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/CustomControls/RatingControlSample)
- [Avalonia 自定义控件文档](https://docs.avaloniaui.net/docs/custom-controls/)