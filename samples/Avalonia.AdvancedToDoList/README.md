# 高级待办清单（AdvancedToDoList）

> 改编自 [Avalonia.Samples 的 AdvancedToDoList](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/CompleteApps/AdvancedToDoList)。
> 本仓库只保留 **桌面版**，并适配为 .NET 10、Avalonia 12.1.x、`FluentTheme` 和仓库统一的包版本管理。

[查看演示视频](_docs/final_result-2026-02-16_20.12.27.mp4)

## 这个示例演示什么

这是一个完整的待办事项应用，覆盖的内容比 SimpleToDoList 多得多：

- 使用 SQLite 持久化数据（`Microsoft.Data.Sqlite` + Dapper / Dapper.AOT）
- 分类管理（名称、颜色、描述）
- 待办事项管理（优先级、截止日期、完成日期、进度）
- 排序、筛选和状态显示
- 设置页面（主题、强调色等）
- JSON 导入/导出
- 服务层 + 依赖注入
- Serilog 文件日志
- 可复用的 SharedControls 控件库
- Headless 单元测试

## 运行

```powershell
dotnet run --project samples/Avalonia.AdvancedToDoList/AdvancedToDoList.Desktop
```

数据库默认保存在：

```text
%LocalAppData%/AdvancedToDoList/todo.db
```

日志默认写在桌面程序输出目录的 `logs/` 下。

## 项目结构

```text
Avalonia.AdvancedToDoList/
├── AdvancedToDoList/                 # 共享应用、View、ViewModel、服务和数据层
├── AdvancedToDoList.Desktop/         # 桌面启动项目和桌面数据库服务
├── SharedControls/                   # 可复用控件库（HamburgerMenu、DialogHost 等）
├── AdvancedToDoListTests/            # 84 个 Headless 测试
├── SharedControlsTests/              # 12 个 SharedControls 测试
├── DesignData/ToDoItems.db           # 设计/示例数据
└── _docs/                            # 演示视频
```

## 架构说明

### 1. 共享应用 + 平台启动项目

`AdvancedToDoList` 是 Avalonia 类库，包含界面和业务逻辑；`AdvancedToDoList.Desktop` 只负责桌面启动、桌面数据库路径和日志。

```text
AdvancedToDoList.Desktop
        └── AdvancedToDoList
                └── SharedControls
```

### 2. 服务层与依赖注入

应用在启动时注册服务：

```csharp
var services = new ServiceCollection();
services.AddSingleton<IDatabaseService>(new DesktopDbService());
services.AddSingleton<ISettingsStorageService>(new DefaultSettingsStorageService());
App.RegisterAppServices(services);
```

ViewModel 通过 `App.Services` 获取服务，界面不需要知道数据库的具体实现。

### 3. SQLite 数据层

数据库服务位于桌面项目：

```csharp
public string GetDatabasePath()
{
    var appFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "AdvancedToDoList");

    Directory.CreateDirectory(appFolder);
    return Path.Combine(appFolder, "todo.db");
}
```

`DatabaseHelper` 负责建表、查询和示例数据；Dapper.AOT 在编译期生成数据访问代码。

### 4. 可复用控件

`SharedControls` 提供：

- `HamburgerMenu`：自适应导航菜单
- `DialogHost` / `OverlayDialog`：应用内对话框
- `LabeledControl`：带标签的输入控件
- 一组值转换器

### 5. Headless 测试

两个测试项目都使用 `Avalonia.Headless.XUnit`：

```powershell
dotnet test samples/Avalonia.AdvancedToDoList/AdvancedToDoListTests
dotnet test samples/Avalonia.AdvancedToDoList/SharedControlsTests
```

在本仓库适配后已验证：

- `AdvancedToDoListTests`：84 个通过
- `SharedControlsTests`：12 个通过

## 与上游示例的差异

- 只保留桌面版：没有导入 Android、iOS、Browser 启动项目
- 目标框架：`net11.0` → `net10.0`
- Avalonia：`12.2.1` → 仓库统一的 `12.1.x`
- `Fluent2Theme` → `FluentTheme`
- ColorPicker 主题路径改为 Avalonia 12.1 的 `Themes/Fluent/Fluent.xaml`
- 去掉 `AvaloniaUI.DiagnosticsSupport` 和 DevTools
- 依赖版本统一放入本仓库根目录的 `Directory.Packages.props`

## 相关链接

- [上游示例源码](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/CompleteApps/AdvancedToDoList)
- [SimpleToDoList](../Avalonia.SimpleToDoList/README.md)
- [Dapper.AOT 文档](https://aot.dapperlib.dev/)
- [Microsoft.Data.Sqlite 文档](https://learn.microsoft.com/dotnet/standard/data/sqlite/)