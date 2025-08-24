using System;

namespace UnityFramework.Core.Interfaces
{
    /// <summary>
    /// 游戏模块接口
    /// </summary>
    public interface IGameModule
    {
        /// <summary>
        /// 模块名称
        /// </summary>
        string ModuleName { get; }

        /// <summary>
        /// 模块优先级（数字越小优先级越高）
        /// </summary>
        int Priority { get; }

        /// <summary>
        /// 模块类型
        /// </summary>
        ModuleType ModuleType { get; }

        /// <summary>
        /// 模块标签，用于分类和筛选
        /// </summary>
        string[] Tags { get; }

        /// <summary>
        /// 初始化模块
        /// </summary>
        void Initialize();

        /// <summary>
        /// 更新模块
        /// </summary>
        void Update();

        /// <summary>
        /// 销毁模块
        /// </summary>
        void Destroy();
    }

    /// <summary>
    /// 模块类型枚举
    /// </summary>
    public enum ModuleType
    {
        /// <summary>
        /// 默认模块 - 核心系统必需的基础模块
        /// </summary>
        Default,

        /// <summary>
        /// 功能模块 - 可选的业务功能模块
        /// </summary>
        Feature,
    }

    /// <summary>
    /// 模块配置接口
    /// </summary>
    public interface IModuleConfiguration
    {
        /// <summary>
        /// 是否启用默认模块
        /// </summary>
        bool EnableDefaultModules { get; }

        /// <summary>
        /// 是否启用功能模块
        /// </summary>
        bool EnableFeatureModules { get; }

        /// <summary>
        /// 启用的功能模块标签
        /// </summary>
        string[] EnabledFeatureTags { get; }

        /// <summary>
        /// 禁用的功能模块标签
        /// </summary>
        string[] DisabledFeatureTags { get; }

        /// <summary>
        /// 模块加载策略
        /// </summary>
        ModuleLoadStrategy LoadStrategy { get; }
    }

    /// <summary>
    /// 模块加载策略
    /// </summary>
    public enum ModuleLoadStrategy
    {
        /// <summary>
        /// 自动发现所有模块
        /// </summary>
        AutoDiscover,

        /// <summary>
        /// 按配置加载模块
        /// </summary>
        ConfigBased,

        /// <summary>
        /// 手动注册模块
        /// </summary>
        Manual,
    }
}
