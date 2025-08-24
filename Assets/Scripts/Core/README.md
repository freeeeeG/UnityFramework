# Unity Framework Core - 重构后的模块系统

## 🎯 概述

Unity Framework Core 是一个经过重构的灵活模块化游戏框架，支持动态模块加载、依赖注入和配置驱动的模块管理。重构后的架构更加清晰、可维护，并提供了更好的扩展性。

## 🏗️ 架构特点

### 1. 模块分类系统

#### DefaultModule（默认模块）
- **用途**: 核心系统必需的基础模块
- **特点**: 总是被加载，具有高优先级
- **示例**: 音频系统、网络系统、输入系统等
- **继承**: 继承自 `DefaultModule` 抽象类

#### FeatureModule（功能模块）
- **用途**: 可选的业务功能模块
- **特点**: 根据配置和标签选择性加载
- **示例**: UI系统、游戏逻辑、分析系统、社交功能等
- **继承**: 继承自 `FeatureModule` 抽象类

### 2. 标签系统

每个模块都可以定义多个标签，用于分类和筛选：

```csharp
public override string[] Tags => new string[] { "ui", "feature", "presentation" };
```

常用标签分类：
- `core`: 核心功能
- `essential`: 必需功能
- `feature`: 功能特性
- `optional`: 可选功能
- `ui`: 用户界面
- `gameplay`: 游戏逻辑
- `network`: 网络相关
- `audio`: 音频相关

### 3. 模块加载策略

#### ModuleLoadStrategy 枚举
- **AutoDiscover**: 自动发现所有模块（默认）
- **ConfigBased**: 根据配置加载模块
- **Manual**: 手动注册模块

#### 配置选项
```csharp
[SerializeField] private bool _enableDefaultModules = true;
[SerializeField] private bool _enableFeatureModules = true;
[SerializeField] private string[] _enabledFeatureTags = new string[0];
[SerializeField] private string[] _disabledFeatureTags = new string[0];
[SerializeField] private ModuleLoadStrategy _loadStrategy = ModuleLoadStrategy.AutoDiscover;
```

## 📁 目录结构

```
Assets/Scripts/Core/
├── Interfaces/                    # 接口定义
│   ├── IGameModule.cs           # 游戏模块接口
│   └── IIOCContainer.cs         # IOC容器接口
│
├── Modules/                      # 模块基类
│   └── ModuleBase.cs            # 默认模块和功能模块基类
│
├── Configuration/                # 配置类
│   └── ModuleConfiguration.cs   # 模块配置实现
│
├── Implementation/               # 具体实现
│   └── IOCContainer.cs          # IOC容器实现
│
├── Management/                   # 管理类
│   └── ModuleManager.cs         # 模块管理器
│
├── Examples/                     # 示例代码
│   └── ExampleModules.cs        # 各种模块示例
│
├── Tests/                        # 测试代码
│   └── ModuleSystemTest.cs      # 模块系统测试
│
├── Documentation/                # 文档
│   ├── README.md                # 主要使用说明
│   └── ARCHITECTURE_IMPROVEMENTS.md # 架构改进说明
│
├── GameCore.cs                   # 核心系统主类
└── DirectoryStructure.md         # 目录结构说明
```

## 🚀 使用方法

### 1. 创建默认模块

```csharp
using UnityFramework.Core.Modules;

public class AudioModule : DefaultModule
{
    public override string ModuleName => "AudioModule";
    public override int Priority => 1;
    public override string[] Tags => new string[] { "audio", "core", "essential" };

    public override void Initialize()
    {
        Debug.Log("Audio system initialized");
    }

    public override void Update()
    {
        // 音频更新逻辑
    }

    public override void Destroy()
    {
        Debug.Log("Audio system destroyed");
    }
}
```

### 2. 创建功能模块

```csharp
using UnityFramework.Core.Modules;

public class UIModule : FeatureModule
{
    public override string ModuleName => "UIModule";
    public override int Priority => 3;
    public override string[] Tags => new string[] { "ui", "feature", "presentation" };

    public override void Initialize()
    {
        Debug.Log("UI system initialized");
    }

    public override void Update()
    {
        // UI更新逻辑
    }

    public override void Destroy()
    {
        Debug.Log("UI system destroyed");
    }
}
```

### 3. 动态加载模块

```csharp
// 根据标签加载模块
gameCore.LoadModulesByTags(new string[] { "ui", "gameplay" });

// 手动注册模块
var customModule = new CustomModule();
gameCore.RegisterModule(customModule);
```

### 4. 获取模块

```csharp
// 获取特定类型的模块
var uiModule = gameCore.ModuleManager.GetModule<UIModule>();

// 根据标签获取模块
var uiModules = gameCore.ModuleManager.GetModulesByTag<IGameModule>("ui");

// 获取所有默认模块
var defaultModules = gameCore.ModuleManager.DefaultModules;

// 获取所有功能模块
var featureModules = gameCore.ModuleManager.FeatureModules;
```

## ⚙️ 配置示例

### 场景配置
在Unity Inspector中配置GameCore组件：

1. **Module Configuration**
   - Enable Default Modules: ✓
   - Enable Feature Modules: ✓
   - Enabled Feature Tags: ["ui", "gameplay"]
   - Disabled Feature Tags: ["debug", "test"]
   - Load Strategy: ConfigBased

2. **IOC Container Settings**
   - Auto Discover Modules: ✓
   - Initialize On Start: ✓

### 代码配置

```csharp
// 创建自定义配置
var config = new DefaultModuleConfiguration
{
    EnableDefaultModules = true,
    EnableFeatureModules = true,
    EnabledFeatureTags = new string[] { "ui", "gameplay" },
    DisabledFeatureTags = new string[] { "debug" },
    LoadStrategy = ModuleLoadStrategy.ConfigBased
};

// 应用配置
gameCore.ModuleConfiguration = config;
```

## 🔧 高级功能

### 1. 依赖注入

模块可以通过构造函数接收IOC容器：

```csharp
public class DependencyModule : FeatureModule
{
    private IIOCContainer _container;

    public DependencyModule(IIOCContainer container)
    {
        _container = container;
    }

    public override void Initialize()
    {
        // 使用容器解析依赖
        var audioModule = _container.Resolve<AudioModule>();
    }
}
```

### 2. 模块优先级

模块按优先级排序，数字越小优先级越高：

```csharp
public override int Priority => 1; // 高优先级，优先初始化
```

### 3. 运行时模块管理

```csharp
// 检查模块状态
var moduleManager = gameCore.ModuleManager;
Debug.Log($"Total Modules: {moduleManager.AllModules.Count}");
Debug.Log($"Default Modules: {moduleManager.DefaultModules.Count}");
Debug.Log($"Feature Modules: {moduleManager.FeatureModules.Count}");

// 获取模块信息
foreach (var module in moduleManager.AllModules)
{
    Debug.Log($"Module: {module.ModuleName}, Type: {module.ModuleType}, Priority: {module.Priority}");
}
```

## 📚 使用场景示例

### 1. 基础游戏场景
```csharp
// 加载所有默认模块 + 核心功能模块
var config = new DefaultModuleConfiguration
{
    EnableDefaultModules = true,
    EnableFeatureModules = true,
    EnabledFeatureTags = new string[] { "ui", "gameplay" },
    LoadStrategy = ModuleLoadStrategy.ConfigBased
};
```

### 2. 编辑器场景
```csharp
// 只加载默认模块 + 编辑器专用模块
var config = new DefaultModuleConfiguration
{
    EnableDefaultModules = true,
    EnableFeatureModules = true,
    EnabledFeatureTags = new string[] { "editor", "debug" },
    LoadStrategy = ModuleLoadStrategy.ConfigBased
};
```

### 3. 测试场景
```csharp
// 加载测试专用模块，禁用网络功能
var config = new DefaultModuleConfiguration
{
    EnableDefaultModules = true,
    EnableFeatureModules = true,
    EnabledFeatureTags = new string[] { "test", "debug" },
    DisabledFeatureTags = new string[] { "network", "social" },
    LoadStrategy = ModuleLoadStrategy.ConfigBased
};
```

### 4. 运行时动态加载
```csharp
// 根据游戏状态动态加载模块
if (playerWantsAnalytics)
{
    gameCore.LoadModulesByTags(new string[] { "analytics" });
}

if (playerWantsSocialFeatures)
{
    gameCore.LoadModulesByTags(new string[] { "social" });
}
```

## 🔄 向后兼容性

### 保持兼容的部分
- `IGameModule` 接口保持不变
- 基本的模块生命周期方法保持不变
- IOC容器功能保持不变
- 基本的模块注册和获取方法保持不变

### 需要更新的部分
- 现有模块需要选择继承 `DefaultModule` 或 `FeatureModule`
- 需要添加 `Tags` 属性实现
- 需要更新 `ModuleType` 属性实现

### 迁移指南
```csharp
// 重构前
public class MyModule : IGameModule
{
    public string ModuleName => "MyModule";
    public int Priority => 1;
    // ... 其他实现
}

// 重构后 - 如果是核心模块
public class MyModule : DefaultModule
{
    public override string ModuleName => "MyModule";
    public override int Priority => 1;
    public override string[] Tags => new string[] { "core", "essential" };
    // ... 其他实现
}

// 重构后 - 如果是功能模块
public class MyModule : FeatureModule
{
    public override string ModuleName => "MyModule";
    public override int Priority => 1;
    public override string[] Tags => new string[] { "feature", "optional" };
    // ... 其他实现
}
```

## 📈 性能改进

### 1. 延迟加载
- 功能模块可以延迟到需要时才加载
- 减少启动时间和内存占用

### 2. 选择性加载
- 根据配置只加载需要的模块
- 避免加载不必要的功能

### 3. 标签过滤
- 快速筛选和查找模块
- 减少不必要的模块遍历

## 🎨 扩展性改进

### 1. 新的模块类型
- 可以轻松添加新的模块基类
- 支持更复杂的模块分类

### 2. 自定义加载策略
- 实现 `IModuleConfiguration` 接口
- 支持自定义的模块加载逻辑

### 3. 条件加载
- 根据运行时条件动态决定是否加载模块
- 支持更智能的模块管理

## 🧪 测试和验证

### 新增测试脚本
- `ModuleSystemTest.cs`: 全面的模块系统测试
- 支持在Inspector中运行测试
- 验证所有新功能

### 测试覆盖
- 默认模块加载测试
- 功能模块加载测试
- 标签系统测试
- 动态加载测试
- 配置系统测试

## 📖 最佳实践

### 1. 模块设计原则
- **单一职责**: 每个模块只负责一个特定功能
- **低耦合**: 模块间尽量减少直接依赖
- **高内聚**: 相关功能集中在同一个模块中

### 2. 标签命名规范
- 使用小写字母和连字符
- 标签名称要具有描述性
- 避免过于具体的标签名称

### 3. 优先级设置
- 基础系统模块: 1-5
- 业务逻辑模块: 6-10
- 可选功能模块: 11-20

### 4. 错误处理
- 在模块初始化失败时记录详细错误信息
- 提供降级方案或默认行为
- 避免因为单个模块失败导致整个系统崩溃

## 🚨 故障排除

### 常见问题

1. **模块未加载**
   - 检查模块配置
   - 验证标签设置
   - 确认模块继承关系

2. **初始化失败**
   - 检查依赖关系
   - 查看错误日志
   - 验证IOC容器配置

3. **性能问题**
   - 检查模块更新频率
   - 优化模块初始化逻辑
   - 使用性能分析工具

### 调试技巧

1. 启用详细日志输出
2. 使用Unity Profiler分析性能
3. 在Inspector中查看模块状态
4. 使用Context Menu进行测试

## 🎉 总结

本次重构显著提升了模块系统的灵活性和可维护性：

1. **更清晰的架构**: 明确区分核心模块和功能模块
2. **灵活的加载策略**: 支持配置驱动和动态加载
3. **强大的标签系统**: 支持复杂的模块分类和筛选
4. **更好的扩展性**: 支持自定义模块类型和加载策略
5. **保持向后兼容**: 现有代码可以平滑迁移
6. **专业的目录结构**: 代码组织更加清晰和易于维护

新的架构能够更好地支持不同场景的需求，让模块系统真正变得灵活和可配置。重构后的目录结构提供了清晰的职责分离，让整个框架更加专业和易于使用。