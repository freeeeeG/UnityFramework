using UnityFramework.Core.Interfaces;

namespace UnityFramework.Core.Modules
{
    public abstract class ModuleBase : IGameModule
    {
        public abstract string ModuleName { get; }
        public abstract int Priority { get; }
        public abstract ModuleType ModuleType { get; }
        public virtual string[] Tags => new string[0];
        public abstract void Initialize();
        public abstract void Destroy();
    }

    /// <summary>
    /// 默认模块基类 - 核心系统必需的基础模块
    /// </summary>
    public abstract class DefaultModule : ModuleBase
    {
        public override ModuleType ModuleType => ModuleType.Default;
    }

    /// <summary>
    /// 功能模块基类 - 可选的业务功能模块
    /// </summary>
    public abstract class FeatureModule : ModuleBase
    {
        public override ModuleType ModuleType => ModuleType.Feature;
    }
}
