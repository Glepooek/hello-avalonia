# 雪花控制示例（SnowflakesControl）

> 本示例改编自 [Avalonia.Samples 的 SnowflakesControlSample](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/CustomControls/SnowflakesControlSample)。
> 本仓库版本使用 .NET 10、`FluentTheme` 和 CommunityToolkit.Mvvm，界面文字为中文。

## 这个示例演示什么

这个示例实现了一个“接雪花”小游戏，重点演示**直接继承 `Control` 并自己绘制内容**：

- 重写 `Render(DrawingContext)` 画雪花；
- 用 `AffectsRender` 在属性变化时触发重绘；
- 用 `DirectProperty` 和 `StyledProperty` 暴露数据；
- 用指针事件做命中测试；
- 用自定义 `ICustomDrawOperation` 调用 SkiaSharp 绘制带光晕的分数；
- 用 `DispatcherTimer` 和 `Stopwatch` 驱动游戏计时。

![开始界面](_docs/First_run.png)

![运行效果](_docs/final_run.png)

## 运行

```powershell
dotnet run --project samples/Avalonia.SnowflakesControlSample
```

点击中间的 ► 按钮开始游戏，鼠标划过雪花即可得分。

## 项目结构

```text
Avalonia.SnowflakesControlSample/
├── Controls/
│   ├── SnowflakesControl.cs   # 自定义控件：渲染 + 交互
│   └── ScoreRenderer.cs       # 自定义 Skia 绘制操作
├── Models/
│   ├── Snowflake.cs           # 雪花的位置、速度、半径
│   └── ScoreHint.cs           # 得分提示动画
├── ViewModels/
│   └── SnowflakeGameViewModel.cs
└── Views/
    ├── MainWindow.axaml
    └── MainView.axaml
```

## 关键代码

### 1. 属性变化时自动重绘

```csharp
static SnowflakesControl()
{
    AffectsRender<SnowflakesControl>(IsRunningProperty, SnowflakesProperty, ScoreProperty);
}
```

只要这三个属性之一发生变化，Avalonia 就会重新调用 `Render`。

### 2. 暴露数据：DirectProperty 与 StyledProperty

```csharp
public static readonly DirectProperty<SnowflakesControl, IList<Snowflake>> SnowflakesProperty =
    AvaloniaProperty.RegisterDirect<SnowflakesControl, IList<Snowflake>>(
        nameof(Snowflakes),
        o => o.Snowflakes,
        (o, v) => o.Snowflakes = v);

public static readonly StyledProperty<bool> IsRunningProperty =
    AvaloniaProperty.Register<SnowflakesControl, bool>(nameof(IsRunning));
```

- `Snowflakes`、`Score` 需要双向绑定，使用 `DirectProperty`；
- `IsRunning` 只是从外部传给控件的状态，使用 `StyledProperty`。

### 3. 自己绘制雪花

```csharp
public override void Render(DrawingContext context)
{
    foreach (var snowFlake in Snowflakes)
    {
        context.DrawEllipse(
            Brushes.White,
            null,
            snowFlake.GetCenterForViewport(Bounds),
            snowFlake.Radius,
            snowFlake.Radius);
    }

    context.Custom(new ScoreRenderer(Bounds, $"得分：{Score:N0}"));

    if (IsRunning)
    {
        Dispatcher.UIThread.Post(InvalidateVisual, DispatcherPriority.Render);
        _stopwatch.Restart();
    }
}
```

### 4. 命中测试

```csharp
protected override void OnPointerMoved(PointerEventArgs e)
{
    HitTestSnowFlakes(e.GetPosition(this));
    base.OnPointerMoved(e);
}
```

每个雪花都是一个圆，因此只需要比较鼠标位置到圆心的距离和半径：

```csharp
var distance = ((Vector)(GetCenterForViewport(viewport) - point)).Length;
return distance <= Radius;
```

命中后会移除雪花、增加分数，并添加一条得分提示。

### 5. 用 SkiaSharp 绘制分数

`ScoreRenderer` 实现了 `ICustomDrawOperation`，优先使用 SkiaSharp 绘制带 DropShadow 的文字；如果当前渲染后端不支持 Skia，则退回到 Avalonia 的 `GlyphRun`。

## 注意事项

- 游戏运行时每帧都会调用 `InvalidateVisual`，CPU 占用会明显升高，这是这个演示的预期行为。
- 控件使用深色背景，因此 `App.axaml` 固定为 `Dark` 主题。
- `ScoreRenderer` 依赖 `Avalonia.Skia` / `SkiaSharp`，这些由 `Avalonia.Desktop` 传递引入。

## 与上游示例的差异

- 目标框架：`net11.0` → `net10.0`
- 主题：`Fluent2Theme` → `FluentTheme`
- 包版本：由 `Directory.Packages.props` 统一管理
- 界面文字和分数提示改为中文
- `[ObservableProperty]` 改为仓库现有的字段式写法
- 移除了 DevTools 依赖，保留核心渲染和游戏逻辑

## 相关链接

- [上游示例源码](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/CustomControls/SnowflakesControlSample)
- [Avalonia 自定义绘制文档](https://docs.avaloniaui.net/docs/custom-controls/)
- [SkiaSharp 文档](https://learn.microsoft.com/dotnet/api/skiasharp)