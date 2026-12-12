# 扩展日期选择器示例（CalendarDatePickerEx）

> 改编自 [Avalonia.Samples 的 CalendarDatePickerEx](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/CustomControls/CalendarDatePickerEx)。
> 本仓库版本使用 .NET 10、`FluentTheme` 和 CommunityToolkit.Mvvm。

## 演示内容

这个示例继承内置的 `CalendarDatePicker`，实现一个增强版日期选择器：

- 支持“昨天 / 今天 / 明天”快捷按钮
- 支持简写日期输入（如 `+1`、`3w.2`、`w40.3`）
- 输入无效时保留文本并显示验证错误
- 通过自定义 `ControlTheme` 扩展内置控件的外观

[查看演示视频](_docs/Result.webm)

## 运行

```powershell
dotnet run --project samples/Avalonia.CalendarDatePickerEx
```

## 简写日期

| 输入 | 含义 |
| --- | --- |
| `0` | 今天 |
| `-1` | 昨天 |
| `+1` | 明天 |
| `0w` | 本周 |
| `3w.2` | 三周后的星期二 |
| `w40.3` | 第 40 周的星期三 |
| `w3/26` | 2026 年第 3 周的星期一 |

## 项目结构

```text
Avalonia.CalendarDatePickerEx/
├── Controls/
│   └── CalendarDatePickerEx.cs        # 继承 CalendarDatePicker
├── Helper/
│   ├── DateTimeHelper.cs              # 日期计算
│   └── ShorthandDateConverter.cs      # 简写日期转换
├── Themes/
│   └── CalendarDatePickerExTheme.axaml
├── ViewModels/MainWindowViewModel.cs
└── Views/MainWindow.axaml
```

## 关键代码

### 1. 继承内置控件

```csharp
public class CalendarDatePickerEx : CalendarDatePicker
{
    static CalendarDatePickerEx()
    {
        TextConverterProperty.OverrideDefaultValue(
            typeof(CalendarDatePickerEx), ShorthandDateConverter.Instance);
    }
}
```

### 2. 快捷选择日期

```csharp
public void SelectDayOffset(int offset)
{
    if (DateTimeHelper.TryAddDays(DateTime.Today, offset, out var selectedDate))
    {
        SetCurrentValue(SelectedDateProperty, selectedDate);
        ClearValidationError();
    }
}
```

### 3. 处理无效输入

```csharp
protected override void OnDateValidationError(CalendarDatePickerDateValidationErrorEventArgs e)
{
    base.OnDateValidationError(e);

    SetCurrentValue(SelectedDateProperty, null);
    UpdateDataValidation(TextProperty, BindingValueType.DataValidationError, e.Exception);
}
```

这样无效文本不会悄悄丢失，用户可以看到并修正它。

### 4. 自定义主题

`Themes/CalendarDatePickerExTheme.axaml` 定义了一个新的 `ControlTheme`，并在模板中加入了三个快捷按钮：

```xml
<Button Command="{Binding $parent[controls:CalendarDatePickerEx].SelectDayOffset}"
        CommandParameter="-1"
        Content="昨天" />
```

## 与上游的差异

- `Fluent2Theme` → `FluentTheme`
- 去掉 DevTools 依赖
- 包版本由 `Directory.Packages.props` 统一管理
- `[ObservableProperty]` 改为仓库现有的字段式写法
- 界面文字改为中文
- 上游使用的 `IsWeekNumberVisible` 属性在 Avalonia 12.2 才加入；本仓库使用 12.1.x，因此移除了该设置，简写日期解析本身不受影响

## 相关链接

- [上游示例源码](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/CustomControls/CalendarDatePickerEx)
- [Avalonia CalendarDatePicker 文档](https://docs.avaloniaui.net/docs/controls/calendar-date-picker)