# Unity Framework Core - 测试模块说明

## 概述

这个目录包含了Unity Framework Core的测试模块和测试工具，用于验证框架的各种功能。所有测试模块都使用`Test`后缀，避免与实际的业务模块冲突。

## 测试模块列表

### 默认模块测试 (DefaultModule)

#### 1. AudioModuleTest
- **用途**: 测试音频系统模块
- **标签**: `["audio", "core", "essential", "test"]`
- **优先级**: 1
- **功能**: 模拟音频系统的初始化和销毁

#### 2. NetworkModuleTest
- **用途**: 测试网络系统模块
- **标签**: `["network", "core", "essential", "test"]`
- **优先级**: 2
- **功能**: 模拟网络系统的初始化和销毁

### 功能模块测试 (FeatureModule)

#### 3. UIModuleTest
- **用途**: 测试UI系统模块
- **标签**: `["ui", "feature", "presentation", "test"]`
- **优先级**: 3
- **功能**: 模拟UI系统的初始化和销毁

#### 4. GameLogicModuleTest
- **用途**: 测试游戏逻辑模块
- **标签**: `["gameplay", "feature", "logic", "test"]`
- **优先级**: 4
- **功能**: 模拟游戏逻辑系统的初始化和销毁

#### 5. DependencyExampleModuleTest
- **用途**: 测试依赖注入功能
- **标签**: `["dependency", "feature", "example", "test"]`
- **优先级**: 5
- **功能**: 演示依赖注入的使用方法

#### 6. AnalyticsModuleTest
- **用途**: 测试分析系统模块
- **标签**: `["analytics", "feature", "optional", "test"]`
- **优先级**: 6
- **功能**: 模拟分析系统的初始化和销毁

#### 7. SocialModuleTest
- **用途**: 测试社交功能模块
- **标签**: `["social", "feature", "optional", "test"]`
- **优先级**: 7
- **功能**: 模拟社交系统的初始化和销毁

## 测试工具

### ModuleTestRunner
一个MonoBehaviour组件，提供在Inspector中运行测试的功能。

#### 主要功能
- **自动测试**: 可以在Start时自动运行测试
- **手动测试**: 通过Context Menu手动运行各种测试
- **模块信息显示**: 显示当前场景中的模块状态
- **标签测试**: 测试基于标签的模块加载功能

#### 使用方法
1. 将`ModuleTestRunner`脚本添加到场景中的GameObject上
2. 在Inspector中配置测试参数
3. 使用Context Menu运行各种测试

#### Context Menu选项
- **Run Basic Tests**: 运行基本功能测试
- **Test Dependency Injection**: 测试依赖注入功能
- **Show Module Information**: 显示模块信息
- **Test Tag-based Loading**: 测试标签加载功能
- **Cleanup Test Environment**: 清理测试环境

## 测试辅助类

### ModuleRegistrationExampleTest
提供各种测试方法的静态类，包括：

- `ModuleConfigurationTest()`: 测试模块配置
- `LoadModulesByTagsTest()`: 测试标签加载
- `GetModulesByTagTest()`: 测试标签查询
- `SetupDependencyInjectionTest()`: 测试依赖注入设置

## 使用场景

### 1. 开发阶段测试
- 验证新功能是否正常工作
- 测试模块的生命周期管理
- 验证依赖注入系统

### 2. 集成测试
- 测试多个模块的协同工作
- 验证模块加载策略
- 测试标签系统

### 3. 演示和教学
- 展示框架的使用方法
- 演示各种功能的实现
- 作为新开发者的学习材料

## 注意事项

### 1. 命名规范
- 所有测试模块都使用`Test`后缀
- 避免与实际的业务模块名称冲突
- 测试模块的标签都包含`"test"`标签

### 2. 性能考虑
- 测试模块不包含实际的业务逻辑
- 初始化、更新、销毁方法都很轻量
- 适合在开发环境中频繁使用

### 3. 依赖关系
- 测试模块之间没有复杂的依赖关系
- 可以独立测试每个模块
- 支持按需加载和卸载

## 扩展测试

### 添加新的测试模块
1. 继承`DefaultModule`或`FeatureModule`
2. 添加`Test`后缀到类名
3. 在标签中添加`"test"`
4. 实现必要的抽象方法

### 示例
```csharp
public class MyFeatureModuleTest : FeatureModule
{
    public override string ModuleName => "MyFeatureModuleTest";
    public override int Priority => 10;
    public override string[] Tags => new string[] { "myfeature", "test" };

    public override void Initialize()
    {
        Debug.Log($"[{ModuleName}] My feature test initialized");
    }

    public override void Update()
    {
        // 测试用，不需要实际更新逻辑
    }

    public override void Destroy()
    {
        Debug.Log($"[{ModuleName}] My feature test destroyed");
    }
}
```

## 总结

测试模块提供了一个安全、隔离的环境来验证框架功能，不会影响实际的业务逻辑。通过使用`Test`后缀和专门的标签，可以轻松区分测试代码和业务代码，确保代码库的整洁性。
