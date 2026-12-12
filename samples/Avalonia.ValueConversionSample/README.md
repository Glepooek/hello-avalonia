# 值转换示例（Value Conversion）

> 改编自 [Avalonia.Samples 的 ValueConversionSample](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/MVVM/ValueConversionSample)。
> 本仓库版本使用 .NET 10、`FluentTheme` 和 CommunityToolkit.Mvvm。

## 演示内容

三种把“数据”转换成“界面值”的方式：

| 方式 | 示例 |
| --- | --- |
| `IValueConverter` | 把数字加上一个参数 |
| `IMultiValueConverter` | 根据运算符计算两个数字 |
| `FuncValueConverter` | 把颜色字符串解析成画刷 |

![运行效果](_docs/result_02.png)

## 运行

```powershell
dotnet run --project samples/Avalonia.ValueConversionSample
```

## 关键代码

### IValueConverter

```csharp
public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
{
    return (decimal?)value + (decimal?)parameter;
}
```

XAML 中通过 `ConverterParameter` 传入 `2`。

### IMultiValueConverter

把 `Operator`、`Number1`、`Number2` 三个绑定合并成一个结果：

```xml
<MultiBinding Converter="{StaticResource MathMultiConverter}" Mode="OneWay">
    <Binding Path="Operator" />
    <Binding Path="Number1" />
    <Binding Path="Number2" />
</MultiBinding>
```

### FuncValueConverter

用 `FuncValueConverter<TIn, TOut>` 快速创建只读转换器：

```csharp
public static FuncValueConverter<string?, Brush?> StringToBrushConverter { get; } =
    new(s => Color.TryParse(s, out var color) ? new SolidColorBrush(color) : null);
```

## 与上游的差异

- `ReactiveUI` → `CommunityToolkit.Mvvm`
- 目标框架和主题适配本仓库
- 界面文字改为中文

## 相关链接

- [上游示例源码](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/MVVM/ValueConversionSample)
- [Avalonia 值转换文档](https://docs.avaloniaui.net/docs/data-binding/converting-binding-values)