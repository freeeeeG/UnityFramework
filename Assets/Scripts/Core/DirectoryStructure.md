# Unity Framework Core - 目录结构说明

## 重构后的目录结构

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
└── DirectoryStructure.md         # 本文件
```

## 各目录职责说明

### 1. Interfaces/ - 接口定义
- **IGameModule.cs**: 定义所有游戏模块必须实现的接口
- **IIOCContainer.cs**: 定义IOC容器的接口规范

### 2. Modules/ - 模块基类
- **ModuleBase.cs**: 包含 `DefaultModule` 和 `FeatureModule` 抽象基类
- 提供模块的基础功能和分类

### 3. Configuration/ - 配置类
- **ModuleConfiguration.cs**: 模块配置的具体实现
- 支持Inspector中的可视化配置

### 4. Implementation/ - 具体实现
- **IOCContainer.cs**: IOC容器的具体实现
- 提供依赖注入、服务注册和解析功能

### 5. Management/ - 管理类
- **ModuleManager.cs**: 模块管理器
- 负责模块的发现、注册、生命周期管理

### 6. Examples/ - 示例代码
- **ExampleModules.cs**: 各种类型的模块示例
- 展示如何使用新的模块系统

### 7. Tests/ - 测试代码
- **ModuleSystemTest.cs**: 全面的测试脚本
- 验证所有新功能

### 8. Documentation/ - 文档
- **README.md**: 详细的使用说明和API文档
- **ARCHITECTURE_IMPROVEMENTS.md**: 架构重构的详细说明

### 9. GameCore.cs - 核心系统
- 系统的主入口点
- 整合所有组件，提供统一的API

## 命名空间组织

```
UnityFramework.Core
├── UnityFramework.Core.Interfaces      # 接口定义
├── UnityFramework.Core.Modules         # 模块基类
├── UnityFramework.Core.Configuration   # 配置类
├── UnityFramework.Core.Implementation  # 具体实现
├── UnityFramework.Core.Management      # 管理类
└── UnityFramework.Core                 # 核心系统

UnityFramework.Examples                  # 示例代码
UnityFramework.Tests                     # 测试代码
```

## 使用方式

### 1. 基本引用
```csharp
using UnityFramework.Core;
using UnityFramework.Core.Interfaces;
using UnityFramework.Core.Modules;
```

### 2. 创建模块
```csharp
// 默认模块
public class MyDefaultModule : DefaultModule
{
    public override string ModuleName => "MyDefaultModule";
    public override int Priority => 1;
    public override string[] Tags => new string[] { "core", "essential" };
    
    // 实现抽象方法...
}

// 功能模块
public class MyFeatureModule : FeatureModule
{
    public override string ModuleName => "MyFeatureModule";
    public override int Priority => 5;
    public override string[] Tags => new string[] { "feature", "optional" };
    
    // 实现抽象方法...
}
```

### 3. 使用核心系统
```csharp
// 获取GameCore实例
var gameCore = FindObjectOfType<GameCore>();

// 注册模块
gameCore.RegisterModule(new MyModule());

// 按标签加载模块
gameCore.LoadModulesByTags(new string[] { "ui", "gameplay" });

// 获取服务
var service = gameCore.GetService<IMyService>();
```

## 重构优势

### 1. 清晰的职责分离
- 每个目录都有明确的职责
- 代码组织更加逻辑化

### 2. 更好的可维护性
- 相关功能集中在同一目录
- 便于查找和修改

### 3. 增强的可扩展性
- 新功能可以添加到相应的目录
- 保持架构的一致性

### 4. 改进的可读性
- 代码结构更加清晰
- 新开发者更容易理解

## 迁移指南

### 从旧版本迁移
1. 更新 `using` 语句，使用新的命名空间
2. 确保模块继承自正确的基类
3. 更新对接口的引用

### 示例迁移
```csharp
// 旧版本
using UnityFramework.Core;

// 新版本
using UnityFramework.Core;
using UnityFramework.Core.Interfaces;
using UnityFramework.Core.Modules;
```

## 最佳实践

### 1. 模块开发
- 根据功能选择正确的基类
- 合理设置优先级和标签
- 实现完整的生命周期方法

### 2. 配置管理
- 使用Inspector进行可视化配置
- 合理设置模块加载策略
- 根据需求配置标签过滤

### 3. 测试验证
- 使用提供的测试脚本验证功能
- 在Inspector中使用Context Menu进行测试
- 确保所有功能正常工作

## 总结

重构后的目录结构提供了：
- **清晰的架构**: 每个组件都有明确的职责
- **良好的组织**: 相关功能集中在同一目录
- **易于维护**: 代码结构更加逻辑化
- **便于扩展**: 新功能可以轻松集成

这种组织方式让整个框架更加专业和易于使用。
