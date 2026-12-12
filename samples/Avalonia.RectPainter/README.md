# 矩形绘制示例（RectPainter）

> 改编自 [Avalonia.Samples 的 RectPainter](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/Drawing/RectPainter)。
> 本仓库版本使用 .NET 10 和 `FluentTheme`。

## 演示内容

这个示例在一个自定义控件上实现“拖拽画矩形”：

- 鼠标按下开始拖拽；
- 拖动时显示虚线框选区域；
- 松开鼠标后把矩形画到 `RenderTargetBitmap`；
- 按住 Shift / Ctrl / Alt 分别改变红、绿、蓝分量；
- 按 Esc 取消当前拖拽。

![运行效果](demo.gif)

## 运行

```powershell
dotnet run --project samples/Avalonia.RectPainter
```

## 项目结构

```text
Avalonia.RectPainter/
├── Controls/
│   └── PaintControl.cs              # 自定义绘制和鼠标/键盘交互
├── ViewModels/
│   ├── MainWindowViewModel.cs       # 状态栏文本
│   └── PaintControlViewModel.cs     # 位图、拖拽框和颜色
├── MainWindow.axaml
└── App.axaml
```

## 关键代码

### 1. 用 RenderTargetBitmap 保存绘制结果

```csharp
var newImage = new RenderTargetBitmap(_image.PixelSize, _image.Dpi);
using (var context = newImage.CreateDrawingContext())
{
    context.DrawImage(_image, ...);
    context.FillRectangle(brush, _marquee);
}
_image.Dispose();
_image = newImage;
```

每次画新矩形时，把旧位图复制到新位图，再叠加新矩形。这样矩形可以不断累积。

### 2. 拖拽时显示虚线框

```csharp
var pen = new Pen(new SolidColorBrush(Color.FromRgb(Vm.Red, Vm.Green, Vm.Blue)));
context.DrawRectangle(pen, Vm.Marquee.Translate(new Vector(0.5, 0.5)));

byte altColor = (byte)(255 - Vm.Green);
pen = new Pen(new SolidColorBrush(Color.FromRgb(altColor, altColor, altColor)), dashStyle: DashStyle.Dash);
context.DrawRectangle(pen, Vm.Marquee.Translate(new Vector(0.5, 0.5)));
```

先画一层当前颜色的边框，再叠一层对比色虚线，保证在任何背景上都看得清。

### 3. 监听键盘修改颜色

```csharp
case Key.LeftShift:
    Vm.Red = 255;
    break;
case Key.LeftCtrl:
    Vm.Green = 255;
    break;
case Key.LeftAlt:
    Vm.Blue = 255;
    break;
```

## 与上游的差异

- 目标框架 `net11.0` → `net10.0`
- `Fluent2Theme` → `FluentTheme`
- 移除未使用的 ReactiveUI 和 DevTools 依赖
- 界面文字改为中文
- 命名空间统一为 `Avalonia.RectPainter`

## 相关链接

- [上游示例源码](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/Drawing/RectPainter)
- [Avalonia 自定义绘制文档](https://docs.avaloniaui.net/docs/custom-controls/)