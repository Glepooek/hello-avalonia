# Avalonia 资源与样式体系：容器、合并方向与组织方式

> 适用范围：本仓库（`hello-avalonia`）以及同类型的 Avalonia 控件库 / MVVM 项目。本文只讲 **Avalonia 的资源与样式体系**：`ResourceDictionary` / `ResourceInclude`、`Styles` / `Style` / `StyleInclude`、`ControlTheme` 三者各自的职责、合并方向、以及在一个可复用控件库里如何组织。
>
> 这不是 WPF 文档。Avalonia 借用了 WPF 的部分名字，但机制不同（见第 8 节「WPF 迁移误区」）。
>
> 文中示例全部取自本仓库真实代码 `src/Avalonia.DemoKit/`，可直接对照阅读。
>
> 证据来源：Avalonia 官方文档（一手）与官方专家规则。正文方括号是本文自己的出处编号，见文末「证据与置信度」。

---

## 0. 一页结论

| 问题 | 结论 |
| --- | --- |
| 体系怎么分？ | 两套：**资源体系**（按 key 查找的值，`ResourceDictionary` + `ResourceInclude`）和**样式体系**（按选择器匹配的规则，`Styles`/`Style` + `StyleInclude`）[1][5] |
| 合并方向？ | `RD → RD`、`RD → Styles`、`Styles → Styles` 都可行；**`Styles → RD` 不可行**（RD 没有装 Styles 的槽位） |
| `ControlTheme` 是什么？ | 一个控件的**完整外观**（视觉树 + 默认属性），靠 `x:Key="{x:Type T}"` 按类型查找；**必须放 Resources，不放 Styles** [1] |
| `Style` 是什么？ | 叠加在已有外观上的**变体 / 状态规则**（少量 setter），靠 `Selector` 匹配；**必须放 Styles 集合** [1] |
| 控件库出口怎么建？ | `Generic.axaml`（RD 根）聚合所有 `ControlTheme`；`SharedStyles.axaml`（Styles 根）合并前者并挂共享 style class，作为消费方唯一入口 |
| 主题色怎么写？ | 放进 `ThemeDictionaries`（Light/Dark/Default），主题里用 `{DynamicResource}`，light/dark 自动切换 [5] |

---

## 1. 两套体系，四个名字

新手最容易混乱的，是把下面四个东西当成一回事。它们分属两套体系，职责不同：

| 名称 | 体系 | 本质 | 查找 / 匹配方式 | 典型内容 |
| --- | --- | --- | --- | --- |
| `ResourceDictionary` | 资源 | 键值容器（`key → object`） | `x:Key` 或 `{x:Type}`，用 `StaticResource`/`DynamicResource` 取 | 画刷、颜色、尺寸、`ControlTheme`、`DataTemplate` |
| `ResourceInclude` | 资源 | **装载器**：把外部 RD 文件并入当前 `MergedDictionaries` | 目标文件根必须是 `ResourceDictionary` | 跨文件 / 跨程序集合并字典 |
| `Styles` / `Style` | 样式 | 规则集合 / 单条规则 | `Selector`（类 CSS 语法）按选择器匹配 | 属性 setter、伪类样式、style class |
| `StyleInclude` | 样式 | **装载器**：把外部 Styles 文件并入当前 `Styles` 集合 | 目标文件根必须是 `Style` 或 `Styles` | 跨文件 / 跨程序集合并样式 |

一句话记忆：

> **字典管"值"，样式管"规则"；include 是把外部文件搬进对应容器的搬运工。**

`ControlTheme` 和 `Style` 的归属是**硬性**的，官方文档明确：ControlTheme 存在 `Resources` 字典里，带 `Selector` 的 Style 存在 `Styles` 集合里，不能互换 [1]。

---

## 2. 容器与装载器

### 2.1 `ResourceDictionary`：按 key 查找的值容器

它是一个 `key → object` 的字典。里面放的是"被查找到后拿来用"的东西：

```xml
<ResourceDictionary xmlns="https://github.com/avaloniaui"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
    <!-- 主题色：按 key 查找 -->
    <SolidColorBrush x:Key="BadgeBackground">#EEEDFE</SolidColorBrush>

    <!-- 控件主题：按类型查找 -->
    <ControlTheme x:Key="{x:Type controls:InfoBadge}" TargetType="controls:InfoBadge">
        ...
    </ControlTheme>
</ResourceDictionary>
```

判定一个文件是不是资源字典，**只看根元素**，不看文件名。根是 `<ResourceDictionary>` 就是字典。

### 2.2 `ResourceInclude`：把外部字典并进来

`ResourceDictionary` 有一个 `MergedDictionaries` 属性，里面放的都是别的 `ResourceDictionary`。`ResourceInclude` 就是"引用一个外部字典文件"的写法：

```xml
<ResourceDictionary.MergedDictionaries>
    <ResourceInclude Source="avares://Avalonia.DemoKit/Themes/Palette.axaml" />
    <ResourceInclude Source="avares://Avalonia.DemoKit/Themes/InfoBadge.axaml" />
    <ResourceInclude Source="avares://Avalonia.DemoKit/Themes/DemoHeader.axaml" />
</ResourceDictionary.MergedDictionaries>
```

注意 `MergedDictionaries` 里**只能放 RD（或它的包装 `ResourceInclude`）**，不能放 `Style`。这是后面「单向合并」的结构性原因之一。

`avares://` 是从程序集嵌入资源里取文件的协议（不是 WPF 的 `pack://`）。XAML 编译器会在编译期校验这个路径，路径写错会直接编译失败——这是好事，等于免费的路径检查。

### 2.3 `Styles` / `Style`：按选择器匹配的规则容器

`Styles` 是 `Style` 的集合。一条 `Style` 用一个类 CSS 的 `Selector` 决定"作用于谁"：

```xml
<Style Selector="TextBlock.caption">
    <Setter Property="FontSize" Value="16" />
    <Setter Property="FontWeight" Value="SemiBold" />
</Style>
```

几个要点 [1][5][6]：

- **选择器**：`Button` 选类型，`Button.primary` 选 style class，`Button:pointerover` 选伪类（状态），可组合。
- **特异性**：`#name` > 伪类/属性 > `.class` > 类型；同特异性时**后声明的胜出**。所以选择器要从通用到具体排列。
- **style class 代替 `x:Key`**：Avalonia 里区分同类型控件的不同款，靠 `Classes="primary"` + `Selector="Button.primary"`，而不是给 Style 起 key 再 `StaticResource` 引用。
- **伪类代替 Trigger**：状态变化用 `:pointerover` / `:focus` / `:pressed` 等选择器，不用 WPF 的 `Trigger`。

### 2.4 `StyleInclude`：把外部样式文件并进来

`Styles` 集合里可以直接放 `Style`，也可以放 `StyleInclude` 来引用外部样式文件：

```xml
<Application.Styles>
    <FluentTheme />
    <StyleInclude Source="avares://Avalonia.DemoKit/Themes/SharedStyles.axaml" />
</Application.Styles>
```

`StyleInclude` 加载的目标文件，**根元素必须是 `Style` 或 `Styles`** [3]。这一点是硬约束，也是下一节的核心。

---

## 3. 合并方向：为什么是单向的

把 `ResourceDictionary`（下称 RD）和 `Styles` 放在一起看，共有四种合并方向，只有一种不通：

| 源 → 目标 | 是否可行 | 机制 | 本仓库实例 |
| --- | --- | --- | --- |
| RD → RD | ✅ 最常用 | `MergedDictionaries` + `ResourceInclude` | `Generic.axaml` 合并 Palette/InfoBadge/DemoHeader |
| RD → Styles | ✅ | `<Styles.Resources>` 里放 RD + `ResourceInclude` | `SharedStyles.axaml` 引入 `Generic.axaml` |
| Styles → Styles | ✅ | `StyleInclude` | 各消费方 `App.axaml` 引入 `SharedStyles.axaml` |
| **Styles → RD** | ❌ | **无此槽位** | — |

### 3.1 结构性原因：容器里有没有对应的槽位

方向不是约定，是两个容器自身的结构决定的：

- **`Styles` 有一个 `Resources` 属性**（类型是 `IResourceDictionary`），所以它体内能开出 `<Styles.Resources>` 这一格装字典。
- **`ResourceDictionary` 只有 `MergedDictionaries`**，且它**只接受 `IResourceDictionary`**。它没有任何能装 `Styles` 或 `<Style Selector=...>` 的属性。

所以"把 Styles 合并进 RD"这件事，在 XAML 结构里根本没有落点。

即使你给一个带 `Selector` 的 `<Style>` 加上 `x:Key` 硬塞进字典当值存起来，它也只是一份**静态数据**——带选择器的样式只有在 `Styles` 集合里、处于逻辑树上才会被匹配应用。存进字典等于把它冻起来，永远不会生效。

### 3.2 机制原因：两种 include 的根元素约束

装载器也把方向锁死了 [3]：

- `ResourceInclude` 加载的文件，根必须是 `ResourceDictionary`
- `StyleInclude` 加载的文件，根必须是 `Style` / `Styles`

这就是本仓库为什么把主题拆成两个文件：主题的载体是 RD，Selector 样式的载体是 Styles，**一个文件无法同时以两种根存在**，只能让 Styles 做外层的壳去合并 RD。

一句话总结：**Styles 是更外层的容器，能包 RD；RD 是更内层的容器，只能包同类。层级只能往下包，不能往上装。**

---

## 4. `ControlTheme`：给控件定义完整外观

### 4.1 它做什么

`ControlTheme` 是 Avalonia 里"**lookless 控件**"机制的核心，扮演 WPF 中"隐式 Style（含 ControlTemplate）"的角色 [1]：

- 定义一个控件的**完整视觉树**（`ControlTemplate`）+ 一组默认属性值；
- 用 `x:Key="{x:Type 控件类型}"` 作键，Avalonia 按类型自动查找套用；
- 内部可以嵌套带 `^` 选择器的 Style，`^` 指代模板化控件自身，用来写伪类状态（如 `^:pointerover`）；
- **不级联（does not cascade）**：一个控件同一时间只应用一个 ControlTheme。这点和会层层叠加的 `Style` 截然不同 [1]。

本仓库实例 `Themes/InfoBadge.axaml`：

```xml
<ResourceDictionary xmlns="https://github.com/avaloniaui"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                    xmlns:controls="using:Avalonia.DemoKit.Controls">

    <!-- Keyed by type so every InfoBadge picks this theme up automatically. -->
    <ControlTheme x:Key="{x:Type controls:InfoBadge}" TargetType="controls:InfoBadge">
        <Setter Property="Foreground" Value="{DynamicResource BadgeForeground}" />
        <Setter Property="Background" Value="{DynamicResource BadgeBackground}" />
        <Setter Property="Padding" Value="10,4" />
        <Setter Property="Template">
            <ControlTemplate TargetType="controls:InfoBadge">
                <Border Background="{TemplateBinding Background}" ...>
                    <TextBlock x:Name="PART_Text"
                               Text="{TemplateBinding Text}" ... />
                </Border>
            </ControlTemplate>
        </Setter>
    </ControlTheme>
</ResourceDictionary>
```

### 4.2 它放哪里组织

**放在资源字典里，一个控件一个文件**，这是控件库的标准做法：

```
Themes/
  InfoBadge.axaml     ← ResourceDictionary 根，装 InfoBadge 的 ControlTheme
  DemoHeader.axaml    ← ResourceDictionary 根，装 DemoHeader 的 ControlTheme
  Palette.axaml       ← ResourceDictionary 根，装主题色（ThemeDictionaries）
  Generic.axaml       ← ResourceDictionary 根，MergedDictionaries 聚合上面三个
```

组织原则：

1. **一个控件一个主题文件**，根是 `<ResourceDictionary>`，键用 `x:Key="{x:Type 类型}"`，让控件实例化时自动套用。
2. **颜色抽到独立调色板**，用 `ThemeDictionaries` 分 Light/Dark/Default 三套键，主题里全部用 `{DynamicResource}` 引用。这样 light/dark 切换时颜色自动跟着变 [5]。
3. **`PART_` 是契约**：`PART_Text`、`PART_ContentPresenter` 这类名字被控件的代码后端硬编码查找，改名会导致模板部件失效，别乱动。
4. **不要整段复制默认模板**：只想改默认主题的一两个属性时，用 `BasedOn="{StaticResource {x:Type 控件类型}}"` 继承官方主题再覆盖，而不是全量重写 [2]。

关于文件名 `Generic.axaml`：它**不是 Avalonia 的框架关键字**（不像 WPF 的 `Themes/Generic.xaml` 会被框架自动发现）。它只是从 WPF 沿用的**命名契约**——消费方一眼就知道这是统一出口。Avalonia 里仍需显式 `StyleInclude` / `ResourceInclude`，没有自动加载 [1]。

---

## 5. `Style`：给已有外观叠加变体

### 5.1 它做什么

`Style` 定义的是"**在控件已有外观之上再改几笔**"，职责与 ControlTheme 完全不同：

- 只做**少量 setter**，一般不换视觉树；
- 靠 `Selector` 匹配，按声明顺序 + 特异性生效；
- **会级联（cascade）**：多条 Style 可以叠加到同一个控件上，后声明/更高特异性的覆盖前面的 [1]；
- 典型用途：style class（同一控件的不同款）、伪类状态、跨控件的通用样式类。

本仓库实例 `Themes/SharedStyles.axaml` 里的四个共享 style class：

```xml
<Style Selector="TextBlock.caption">
    <Setter Property="FontWeight" Value="SemiBold" />
    <Setter Property="Margin" Value="0,16,0,6" />
</Style>

<Style Selector="Border.stage">
    <Setter Property="Background" Value="#20FFFFFF" />
    <Setter Property="BorderBrush" Value="#40FFFFFF" />
    <Setter Property="BorderThickness" Value="1" />
    <Setter Property="CornerRadius" Value="4" />
</Style>
```

消费方在控件上挂 class 即可生效：`<TextBlock Classes="caption" Text="标题" />`。

### 5.2 它放哪里组织

**放在 Styles 集合里**，按作用域分层 [5]：

| 作用域 | 声明位置 | 何时用 |
| --- | --- | --- |
| 全应用 | `App.axaml` 或它引用的 Styles 文件 | 品牌色、字体、共享 style class、默认控件主题 |
| 窗口/页面 | `<Window.Styles>` / `<UserControl.Styles>` | 页面级覆盖 |
| 控件 | `<Control.Styles>` | 不该外泄的组件内部样式 |

控件库里，把**跨控件复用的 style class 集中到一个 Styles 文件**（本仓库是 `SharedStyles.axaml`），而不是散落在各控件主题里。这既方便维护，也让消费方只需 include 一个文件。

注意 `ControlTheme` 内部也允许嵌 `<Style Selector="^:pointerover">`——那种 Style 是主题私有的状态样式，作用域限于控件内，和外部共享 style class 不是一回事。

---

## 6. ControlTheme vs Style：怎么选

| 判断维度 | 用 `ControlTheme` | 用 `Style` |
| --- | --- | --- |
| 要改什么 | 整个控件的视觉树 + 默认外观 | 已有外观上的少量属性 / 状态 |
| 是否需要 `ControlTemplate` | 需要（定义视觉树） | 一般不需要 |
| 查找/匹配 | `x:Key="{x:Type T}"` 按类型 | `Selector` 按选择器 |
| 是否级联 | 不级联，同一时间只一个 | 级联，多条叠加 |
| 容器 | `Resources` 字典 | `Styles` 集合 |
| 典型场景 | 自定义控件默认外观、全量换肤 | 同一控件的不同款（`.primary`）、伪类状态、通用样式类 |
| 经验法则 | "换个控件长什么样" | "同一控件换个款" |

一个实用判断：**只是改颜色/边距 → 用 Style；需要重排视觉树、加模板部件 → 用 ControlTheme**。官方最佳实践也强调"能为简单外观改动用 Style 就别建复杂模板" [5]。

---

## 7. 本仓库的完整落地：`Avalonia.DemoKit`

上面所有原则在本仓库都有对应实现。整个库的结构与数据流：

```
src/Avalonia.DemoKit/
  Controls/
    InfoBadge.cs / DemoHeader.cs        ← 自定义控件（TemplatedControl + StyledProperty）
  Converters/  Helpers/                ← 共享转换器与辅助（Avalonia 相关部分）
  Themes/
    Palette.axaml       [RD]  ← 主题色 Light/Dark/Default
    InfoBadge.axaml     [RD]  ← InfoBadge 的 ControlTheme
    DemoHeader.axaml    [RD]  ← DemoHeader 的 ControlTheme
    Generic.axaml       [RD]  ← MergedDictionaries 聚合上面三个（标准统一出口形态）
    SharedStyles.axaml  [Styles] ← Styles.Resources 合并 Generic + 4 个共享 style class
```

合并链路（严格遵循第 3 节的单向规则）：

```
Palette ─┐
InfoBadge─┼─(ResourceInclude)→ Generic [RD] ─(ResourceInclude)→ SharedStyles [Styles.Resources]
DemoHeader┘                                                          │
                                                                     ├─ .badge-caption
                                                                     ├─ .caption
                                                                     ├─ .stage
                                                                     └─ .hint
                                                                            │
                                                     (StyleInclude) ← 各消费方 App.axaml
```

消费方只需两行（加项目引用后）：

```xml
<Application.Styles>
    <FluentTheme />
    <StyleInclude Source="avares://Avalonia.DemoKit/Themes/SharedStyles.axaml" />
</Application.Styles>
```

之后 `<controls:InfoBadge Text="示例" />` 会自动套用主题，`<TextBlock Classes="caption" />` 会拿到共享样式类。

> **取舍说明**：这里"统一出口"的名号落在 `SharedStyles.axaml` 上，而 `Generic.axaml` 回归成纯 RD——这是 Avalonia 机制下两者无法合一的必然结果（见第 3.2 节）。如果强行让出口叫 `Generic` 且承载 Selector 样式，它就得变回 `<Styles>` 根，也就不再是标准模板形态的"纯资源字典"了。二者只能取其一。

---

## 8. 常见坑与 WPF 迁移误区

### 8.1 五个高频坑

1. **`StaticResource` vs `DynamicResource`**：跨文件的主题色、会随 light/dark 变的值，必须用 `DynamicResource`；`StaticResource` 在跨文件合并时可能解析失败，且不随主题切换 [5]。
2. **选择器声明顺序**：同特异性时后声明的胜出。所以 `:focus` 若写在 `:focus:pointerover` 之前，"聚焦且悬停"时会显示后者的颜色——这不是 bug，是设计。
3. **本地值优先级最高**：样式不生效时，先查控件上是否写了内联属性把它盖住了。用 DevTools（F12）看是哪个值源胜出 [5]。
4. **`TemplateBinding` 是单向的**：Avalonia 里 `TemplateBinding` 只做 OneWay；模板内要 TwoWay 得用 `{Binding ..., RelativeSource={RelativeSource TemplatedParent}, Mode=TwoWay}` [1]。
5. **`avares://` 路径编译期校验**：路径写错编译就失败，别等到运行时才发现。

### 8.2 WPF 迁移误区对照

| WPF 习惯 | Avalonia 做法 |
| --- | --- |
| `Themes/Generic.xaml` 被框架自动发现 | 无自动发现，必须显式 include；`Generic` 只是命名契约 [1] |
| 隐式 Style（`TargetType` 无 key）定义默认外观 | 用 `ControlTheme`，键为 `{x:Key="{x:Type T}"}` [1] |
| `x:Key` + `StaticResource` 区分同款 | 用 style class + `Selector` [1] |
| `Trigger` / `DataTrigger` | 伪类选择器 / 绑定+转换器 / 容器查询 [1] |
| `pack://` 协议 | `avares://` 协议 |
| Style 放 `Resources` 字典 | 带 Selector 的 Style 必须放 `Styles` 集合 [1] |

---

## 9. 证据与置信度

| # | 来源 | 支撑的规则 | 置信度 |
| --- | --- | --- | --- |
| [1] | https://docs.avaloniaui.net/docs/migration/wpf/styling | ControlTheme 存 Resources 不存 Styles、`x:Key={x:Type}`、`^` 选择器、不级联、lookless 模板；Style 存 Styles 集合、Selector/class/伪类、style class 代替 x:Key、TemplateBinding 单向 | 高（官方原文） |
| [2] | https://docs.avaloniaui.net/docs/styling/control-themes | ControlTheme 的 `BasedOn` 继承与主题复用 | 高 |
| [3] | https://docs.avaloniaui.net/docs/styling/sharing-styles + Avalonia 源码 `StyleInclude.cs` | `StyleInclude` 目标根须为 Style/Styles；`ResourceInclude` 目标根须为 ResourceDictionary | 高 |
| [4] | https://docs.avaloniaui.net/docs/styling/style-selectors | 选择器语法与特异性规则（`#name` > 伪类 > class > 类型，同特异性后者胜） | 高 |
| [5] | https://docs.avaloniaui.net/docs/styling/style-best-practices | StaticResource/DynamicResource 取舍、按作用域组织、选择器从通用到具体、style class / `PART_` 命名、本地值优先级、DevTools | 高 |
| [6] | https://docs.avaloniaui.net/docs/styling/styles | Styles 集合的定位 | 高 |

第 3 节「Styles → RD 不可行」的结论，除官方对 include 根元素与容器属性的定义外，还经本仓库 `Avalonia.DemoKit` 的真实拆分与全解决方案编译通过得到印证：主题（RD）与共享样式（Styles）必须分文件，由 Styles 合并 RD 这一方向可编译通过，反向无对应结构。

`Avalonia.DemoKit` 的目录与代码片段均取自本仓库 `src/Avalonia.DemoKit/` 的当前实现。
