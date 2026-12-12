# 坦克大战示例（BattleCity）

> 改编自 [Avalonia.Samples 的 BattleCity](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/Drawing/BattleCity)。
> 本仓库版本使用 .NET 10 和 `FluentTheme`。

## 演示内容

这是一个简化的“坦克大战”小游戏，重点演示如何使用 Avalonia 的布局、数据模板和动画绘制游戏场景：

- `ItemsControl` + `Canvas` 摆放游戏对象；
- `DataTemplate` 根据对象类型渲染地形、玩家和敌方坦克；
- `IValueConverter` 把网格坐标、朝向、地形类型转换成界面值；
- `Animation` 实现玩家坦克的呼吸和摇摆效果；
- `DispatcherTimer` 以 60 FPS 驱动游戏逻辑。

![运行效果](demo.gif)

## 运行

```powershell
dotnet run --project samples/Avalonia.BattleCity
```

使用键盘方向键移动玩家坦克（↑ ↓ ← →）。

## 项目结构

```text
Avalonia.BattleCity/
├── MainWindow.axaml          # ItemsControl + Canvas + DataTemplate
├── Keyboard.cs               # 记录当前按下的按键
├── Infrastructure/
│   ├── CellToScreenConverter.cs
│   ├── DirectionToMatrixConverter.cs
│   ├── TerrainTileConverter.cs
│   └── ZIndexConverter.cs
└── Model/
    ├── Game.cs               # 每帧更新玩家和敌方坦克
    ├── GameField.cs          # 地图、地形和游戏对象集合
    ├── Player.cs / Tank.cs
    └── TerrainTile.cs
```

## 关键代码

### 1. 用 ItemsControl + Canvas 摆放对象

```xml
<ItemsControl ItemsSource="{Binding GameObjects}">
    <ItemsControl.ItemsPanel>
        <ItemsPanelTemplate>
            <Canvas />
        </ItemsPanelTemplate>
    </ItemsControl.ItemsPanel>
</ItemsControl>
```

每个对象的屏幕位置由样式绑定到 `Canvas.Left` / `Canvas.Top`：

```xml
<Style Selector="ItemsControl > ContentPresenter">
    <Setter Property="Canvas.Left" Value="{Binding Location.X}" />
    <Setter Property="Canvas.Top" Value="{Binding Location.Y}" />
</Style>
```

### 2. 按类型选择 DataTemplate

```xml
<DataTemplate DataType="{x:Type model:Player}">
    <Image Source="/Assets/Player.png" />
</DataTemplate>

<DataTemplate DataType="{x:Type model:Tank}">
    <Image Source="/Assets/Tank.png" />
</DataTemplate>
```

### 3. 游戏循环

`GameBase` 使用 `DispatcherTimer`，每秒触发 60 次：

```csharp
_timer = new DispatcherTimer
{
    Interval = new TimeSpan(0, 0, 0, 0, 1000 / TicksPerSecond)
};
```

`Game.Tick` 读取键盘状态，设置玩家坦克的目标方向，并让敌方坦克随机移动。

## 与上游的差异

- 目标框架 `net11.0` → `net10.0`
- `Fluent2Theme` → `FluentTheme`
- 去掉 DevTools 依赖
- 命名空间统一为 `Avalonia.BattleCity`
- 窗口标题改为中文

## 相关链接

- [上游示例源码](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/Drawing/BattleCity)
- [Avalonia 数据模板文档](https://docs.avaloniaui.net/docs/basics/user-interface/data-templates)