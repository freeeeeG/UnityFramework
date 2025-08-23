# UnityFramework IOC容器系统使用说明

## 概述

这是一个专为Unity游戏开发设计的IOC（控制反转）容器系统，提供了完整的依赖注入、模块管理和生命周期管理功能。

## 核心组件

### 1. IGameModule 接口
所有游戏模块都需要实现这个接口，包含：
- `ModuleName`: 模块名称
- `Priority`: 初始化优先级（数字越小优先级越高）
- `Initialize()`: 初始化方法
- `Update()`: 更新方法
- `Destroy()`: 销毁方法

### 2. IIOCContainer 接口
IOC容器的核心接口，提供：
- `Register<T>()`: 注册服务实例
- `RegisterSingleton<T>()`: 注册单例服务
- `RegisterFactory<T>()`: 注册工厂方法
- `Resolve<T>()`: 解析服务
- `TryResolve<T>()`: 尝试解析服务
- `IsRegistered<T>()`: 检查服务是否已注册

### 3. ModuleManager 类
模块管理器，负责：
- 模块注册和发现
- 模块生命周期管理
- 自动模块发现
- 模块优先级排序

### 4. GameCore 类
系统核心，继承自MonoBehaviour，提供：
- IOC容器初始化
- 模块管理器集成
- Unity生命周期集成

## 使用方法

### 1. 基本设置

```csharp
// 在场景中放置GameCore组件
// 或者通过代码创建
var core = new GameObject("GameCore").AddComponent<GameCore>();
```

### 2. 创建游戏模块

```csharp
public class MyModule : IGameModule
{
    public string ModuleName => "MyModule";
    public int Priority => 1;
    
    public void Initialize()
    {
        Debug.Log("MyModule initialized");
    }
    
    public void Update()
    {
        // 每帧更新逻辑
    }
    
    public void Destroy()
    {
        Debug.Log("MyModule destroyed");
    }
}
```

### 3. 注册服务

```csharp
// 获取GameCore组件
var core = FindObjectOfType<GameCore>();

// 注册单例服务
core.Container.RegisterSingleton<IMyService>(new MyService());

// 注册工厂方法
core.Container.RegisterFactory<IMyService>(() => new MyService());

// 注册实例
core.Container.Register<IMyService>(new MyService());
```

### 4. 解析服务

```csharp
// 获取服务
var service = core.GetService<IMyService>();

// 或者尝试获取
if (core.TryGetService<IMyService>(out var service))
{
    // 使用服务
}
```

### 5. 手动注册模块

```csharp
// 手动注册模块
var module = new MyModule();
core.RegisterModule(module);

// 手动初始化模块
core.InitializeModules();
```

## 高级特性

### 1. 自动模块发现
系统会自动扫描所有程序集，找到实现了`IGameModule`接口的类并自动注册。

### 2. 模块优先级
模块按优先级顺序初始化，确保依赖关系正确：
- 音频系统 (Priority: 1)
- 网络系统 (Priority: 2)
- UI系统 (Priority: 3)
- 游戏逻辑 (Priority: 4)

### 3. 生命周期管理
- `Awake()`: 初始化IOC容器和模块管理器
- `Start()`: 自动初始化所有模块
- `Update()`: 更新所有模块
- `OnDestroy()`: 销毁所有模块

### 4. 错误处理
系统包含完善的错误处理机制：
- 模块初始化失败不会影响其他模块
- 详细的日志输出
- 异常捕获和记录

## 配置选项

在Core组件的Inspector中可以配置：
- `Auto Discover Modules`: 是否自动发现模块
- `Initialize On Start`: 是否在Start时自动初始化模块

## 最佳实践

### 1. 模块设计
- 每个模块职责单一
- 合理设置优先级
- 实现完整的生命周期方法

### 2. 依赖注入
- 优先使用接口而非具体实现
- 合理使用单例和工厂模式
- 避免循环依赖

### 3. 错误处理
- 在模块方法中添加适当的异常处理
- 使用Debug.Log记录关键信息
- 优雅处理初始化失败

## 扩展建议

### 1. 配置系统
可以扩展支持配置文件驱动的模块注册：
```csharp
// 从配置文件加载模块配置
var config = LoadModuleConfig();
foreach (var moduleConfig in config.Modules)
{
    // 根据配置创建和注册模块
}
```

### 2. 热重载
支持运行时模块热重载：
```csharp
// 重新加载特定模块
moduleManager.ReloadModule("MyModule");
```

### 3. 性能监控
添加性能监控功能：
```csharp
// 监控模块性能
var performance = moduleManager.GetModulePerformance();
```

## 注意事项

1. **线程安全**: 当前实现不是线程安全的，如需多线程支持需要添加锁机制
2. **内存管理**: 注意及时释放模块资源，避免内存泄漏
3. **初始化顺序**: 依赖其他模块的模块应该设置较低的优先级
4. **Unity版本**: 确保兼容你的Unity版本

## 示例项目

查看 `ExampleModules.cs` 文件了解完整的模块实现示例。