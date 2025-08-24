using UnityFramework.Core.Interfaces;

namespace UnityFramework.Core.Modules
{
    /// <summary>
    /// 默认模块基类 - 核心系统必需的基础模块
    /// </summary>
    public abstract class DefaultModule : IGameModule
    {
        public abstract string ModuleName { get; }
        public abstract int Priority { get; }
        public ModuleType ModuleType => ModuleType.Default;
        public virtual string[] Tags => new string[0];

        public abstract void Initialize();
        public abstract void Update();
        public abstract void Destroy();
    }

    /// <summary>
    /// 功能模块基类 - 可选的业务功能模块
    /// </summary>
    public abstract class FeatureModule : IGameModule
    {
        public abstract string ModuleName { get; }
        public abstract int Priority { get; }
        public ModuleType ModuleType => ModuleType.Feature;
        public virtual string[] Tags => new string[0];

        public abstract void Initialize();
        public abstract void Update();
        public abstract void Destroy();
    }
}
