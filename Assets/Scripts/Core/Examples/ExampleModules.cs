using UnityEngine;
using UnityFramework.Core;
using UnityFramework.Core.Interfaces;
using UnityFramework.Core.Modules;

namespace UnityFramework.Examples
{
    /// <summary>
    /// 音频管理模块测试样例 - 默认模块
    /// </summary>
    public class AudioModuleTest : DefaultModule
    {
        public override string ModuleName => "AudioModuleTest";
        public override int Priority => 1;
        public override string[] Tags => new string[] { "audio", "core", "essential", "test" };

        public override void Initialize()
        {
            Debug.Log($"[{ModuleName}] Audio system test initialized");
        }

        public override void Update()
        {
            // 测试用，不需要实际更新逻辑
        }

        public override void Destroy()
        {
            Debug.Log($"[{ModuleName}] Audio system test destroyed");
        }
    }

    /// <summary>
    /// 网络管理模块测试样例 - 默认模块
    /// </summary>
    public class NetworkModuleTest : DefaultModule
    {
        public override string ModuleName => "NetworkModuleTest";
        public override int Priority => 2;
        public override string[] Tags => new string[] { "network", "core", "essential", "test" };

        public override void Initialize()
        {
            Debug.Log($"[{ModuleName}] Network system test initialized");
        }

        public override void Update()
        {
            // 测试用，不需要实际更新逻辑
        }

        public override void Destroy()
        {
            Debug.Log($"[{ModuleName}] Network system test destroyed");
        }
    }

    /// <summary>
    /// UI管理模块测试样例 - 功能模块
    /// </summary>
    public class UIModuleTest : FeatureModule
    {
        public override string ModuleName => "UIModuleTest";
        public override int Priority => 3;
        public override string[] Tags => new string[] { "ui", "feature", "presentation", "test" };

        public override void Initialize()
        {
            Debug.Log($"[{ModuleName}] UI system test initialized");
        }

        public override void Update()
        {
            // 测试用，不需要实际更新逻辑
        }

        public override void Destroy()
        {
            Debug.Log($"[{ModuleName}] UI system test destroyed");
        }
    }

    /// <summary>
    /// 游戏逻辑模块测试样例 - 功能模块
    /// </summary>
    public class GameLogicModuleTest : FeatureModule
    {
        public override string ModuleName => "GameLogicModuleTest";
        public override int Priority => 4;
        public override string[] Tags => new string[] { "gameplay", "feature", "logic", "test" };

        public override void Initialize()
        {
            Debug.Log($"[{ModuleName}] Game logic system test initialized");
        }

        public override void Update()
        {
            // 测试用，不需要实际更新逻辑
        }

        public override void Destroy()
        {
            Debug.Log($"[{ModuleName}] Game logic system test destroyed");
        }
    }

    /// <summary>
    /// 依赖注入测试样例模块 - 功能模块
    /// </summary>
    public class DependencyExampleModuleTest : FeatureModule
    {
        public override string ModuleName => "DependencyExampleModuleTest";
        public override int Priority => 5;
        public override string[] Tags =>
            new string[] { "dependency", "feature", "example", "test" };

        private IIOCContainer _container;

        /// <summary>
        /// 默认构造函数 - 用于自动发现
        /// </summary>
        public DependencyExampleModuleTest()
        {
            _container = null;
        }

        /// <summary>
        /// 带依赖注入的构造函数 - 用于手动注册
        /// </summary>
        public DependencyExampleModuleTest(IIOCContainer container)
        {
            _container = container;
        }

        public override void Initialize()
        {
            Debug.Log($"[{ModuleName}] Dependency example module test initialized");

            if (_container != null)
            {
                if (_container.TryResolve<AudioModuleTest>(out var audioModule))
                {
                    Debug.Log($"Successfully resolved {audioModule.ModuleName} from container");
                }

                if (_container.TryResolve<NetworkModuleTest>(out var networkModule))
                {
                    Debug.Log($"Successfully resolved {networkModule.ModuleName} from container");
                }
            }
            else
            {
                Debug.Log($"[{ModuleName}] No IOC container available - running in basic mode");
            }
        }

        public override void Update()
        {
            // 测试用，不需要实际更新逻辑
        }

        public override void Destroy()
        {
            Debug.Log($"[{ModuleName}] Dependency example module test destroyed");
        }
    }

    /// <summary>
    /// 分析模块测试样例 - 功能模块
    /// </summary>
    public class AnalyticsModuleTest : FeatureModule
    {
        public override string ModuleName => "AnalyticsModuleTest";
        public override int Priority => 6;
        public override string[] Tags =>
            new string[] { "analytics", "feature", "optional", "test" };

        public override void Initialize()
        {
            Debug.Log($"[{ModuleName}] Analytics system test initialized");
        }

        public override void Update()
        {
            // 测试用，不需要实际更新逻辑
        }

        public override void Destroy()
        {
            Debug.Log($"[{ModuleName}] Analytics system test destroyed");
        }
    }

    /// <summary>
    /// 社交功能模块测试样例 - 功能模块
    /// </summary>
    public class SocialModuleTest : FeatureModule
    {
        public override string ModuleName => "SocialModuleTest";
        public override int Priority => 7;
        public override string[] Tags => new string[] { "social", "feature", "optional", "test" };

        public override void Initialize()
        {
            Debug.Log($"[{ModuleName}] Social system test initialized");
        }

        public override void Update()
        {
            // 测试用，不需要实际更新逻辑
        }

        public override void Destroy()
        {
            Debug.Log($"[{ModuleName}] Social system test destroyed");
        }
    }
}

namespace UnityFramework.Examples
{
    /// <summary>
    /// 模块注册测试样例
    /// </summary>
    public static class ModuleRegistrationExampleTest
    {
        /// <summary>
        /// 手动注册带依赖注入的模块测试
        /// </summary>
        public static void RegisterModulesWithDependenciesTest(
            GameCore gameCore,
            IIOCContainer container
        )
        {
            var dependencyModule = new DependencyExampleModuleTest(container);
            gameCore.ModuleManager.RegisterModule(dependencyModule);
            Debug.Log("DependencyExampleModuleTest manually registered with IOC container");
        }

        /// <summary>
        /// 完整的依赖注入测试样例
        /// </summary>
        public static void SetupDependencyInjectionTest(GameCore gameCore)
        {
            var container = new UnityFramework.Core.Implementation.IOCContainer();

            container.RegisterSingleton(new AudioModuleTest());
            container.RegisterSingleton(new NetworkModuleTest());
            container.RegisterSingleton(new UIModuleTest());
            container.RegisterSingleton(new GameLogicModuleTest());

            RegisterModulesWithDependenciesTest(gameCore, container);
            Debug.Log("Dependency injection test setup completed");
        }

        /// <summary>
        /// 根据标签动态加载模块测试
        /// </summary>
        public static void LoadModulesByTagsTest(GameCore gameCore, string[] tags)
        {
            Debug.Log($"Loading test modules with tags: {string.Join(", ", tags)}");
            gameCore.LoadModulesByTags(tags);
        }

        /// <summary>
        /// 获取特定标签的模块测试
        /// </summary>
        public static void GetModulesByTagTest(GameCore gameCore, string tag)
        {
            var modules = gameCore.ModuleManager.GetModulesByTag<IGameModule>(tag);
            Debug.Log($"Found {modules.Count} test modules with tag '{tag}':");

            foreach (var module in modules)
            {
                Debug.Log($"- {module.ModuleName} ({module.ModuleType})");
            }
        }

        /// <summary>
        /// 模块配置测试
        /// </summary>
        public static void ModuleConfigurationTest(GameCore gameCore)
        {
            var config = gameCore.ModuleConfiguration;
            Debug.Log($"Module Configuration Test:");
            Debug.Log($"- Enable Default Modules: {config.EnableDefaultModules}");
            Debug.Log($"- Enable Feature Modules: {config.EnableFeatureModules}");
            Debug.Log($"- Load Strategy: {config.LoadStrategy}");

            if (config.EnabledFeatureTags != null && config.EnabledFeatureTags.Length > 0)
            {
                Debug.Log(
                    $"- Enabled Feature Tags: {string.Join(", ", config.EnabledFeatureTags)}"
                );
            }

            if (config.DisabledFeatureTags != null && config.DisabledFeatureTags.Length > 0)
            {
                Debug.Log(
                    $"- Disabled Feature Tags: {string.Join(", ", config.DisabledFeatureTags)}"
                );
            }
        }
    }
}
