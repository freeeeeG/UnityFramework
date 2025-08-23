using UnityEngine;
using UnityFramework.Core;

namespace UnityFramework.Examples
{
    /// <summary>
    /// 音频管理模块示例
    /// </summary>
    public class AudioModule : IGameModule
    {
        public string ModuleName => "AudioModule";
        public int Priority => 1; // 高优先级，音频系统需要优先初始化

        public void Initialize()
        {
            Debug.Log($"[{ModuleName}] Audio system initialized");
            // 这里可以初始化音频管理器、加载音频配置等
        }

        public void Update()
        {
            // 音频模块通常不需要每帧更新
        }

        public void Destroy()
        {
            Debug.Log($"[{ModuleName}] Audio system destroyed");
            // 清理音频资源
        }
    }

    /// <summary>
    /// 网络管理模块示例
    /// </summary>
    public class NetworkModule : IGameModule
    {
        public string ModuleName => "NetworkModule";
        public int Priority => 2;

        public void Initialize()
        {
            Debug.Log($"[{ModuleName}] Network system initialized");
            // 初始化网络连接、配置等
        }

        public void Update()
        {
            // 处理网络消息、心跳等
        }

        public void Destroy()
        {
            Debug.Log($"[{ModuleName}] Network system destroyed");
            // 断开网络连接
        }
    }

    /// <summary>
    /// UI管理模块示例
    /// </summary>
    public class UIModule : IGameModule
    {
        public string ModuleName => "UIModule";
        public int Priority => 3;

        public void Initialize()
        {
            Debug.Log($"[{ModuleName}] UI system initialized");
            // 初始化UI管理器、加载UI配置等
        }

        public void Update()
        {
            // UI动画、更新等
        }

        public void Destroy()
        {
            Debug.Log($"[{ModuleName}] UI system destroyed");
            // 清理UI资源
        }
    }

    /// <summary>
    /// 游戏逻辑模块示例
    /// </summary>
    public class GameLogicModule : IGameModule
    {
        public string ModuleName => "GameLogicModule";
        public int Priority => 4; // 较低优先级，依赖其他基础模块

        public void Initialize()
        {
            Debug.Log($"[{ModuleName}] Game logic system initialized");
            // 初始化游戏逻辑、加载游戏数据等
        }

        public void Update()
        {
            // 游戏逻辑更新
        }

        public void Destroy()
        {
            Debug.Log($"[{ModuleName}] Game logic system destroyed");
            // 保存游戏数据等
        }
    }

    /// <summary>
    /// 依赖注入示例模块
        /// </summary>
    public class DependencyExampleModule : IGameModule
    {
        public string ModuleName => "DependencyExampleModule";
        public int Priority => 5;

        private IIOCContainer _container;

        /// <summary>
        /// 默认构造函数 - 用于自动发现
        /// </summary>
        public DependencyExampleModule()
        {
            // 在默认构造函数中，container为null，模块将不会执行依赖注入相关的功能
            _container = null;
        }

        /// <summary>
        /// 带依赖注入的构造函数 - 用于手动注册
        /// </summary>
        /// <param name="container">IOC容器</param>
        public DependencyExampleModule(IIOCContainer container)
        {
            _container = container;
        }

        public void Initialize()
        {
            Debug.Log($"[{ModuleName}] Dependency example module initialized");

            // 检查是否有可用的容器
            if (_container != null)
            {
                // 演示依赖注入的使用
                if (_container.TryResolve<AudioModule>(out var audioModule))
                {
                    Debug.Log($"Successfully resolved {audioModule.ModuleName} from container");
                }

                if (_container.TryResolve<NetworkModule>(out var networkModule))
                {
                    Debug.Log($"Successfully resolved {networkModule.ModuleName} from container");
                }
            }
            else
            {
                Debug.Log($"[{ModuleName}] No IOC container available - running in basic mode");
            }
        }

        public void Update()
        {
            // 模块更新逻辑
        }

        public void Destroy()
        {
            Debug.Log($"[{ModuleName}] Dependency example module destroyed");
        }
    }
}

namespace UnityFramework.Examples
{
    /// <summary>
    /// 模块注册示例
    /// 展示如何手动注册带依赖注入的模块
    /// </summary>
    public static class ModuleRegistrationExample
    {
        /// <summary>
        /// 手动注册带依赖注入的模块示例
        /// </summary>
        /// <param name="gameCore">游戏核心实例</param>
        /// <param name="container">IOCContainer容器</param>
        public static void RegisterModulesWithDependencies(
            GameCore gameCore,
            IIOCContainer container
        )
        {
            // 手动创建带依赖注入的模块
            var dependencyModule = new DependencyExampleModule(container);

            // 手动注册到游戏核心
            gameCore.ModuleManager.RegisterModule(dependencyModule);

            Debug.Log("DependencyExampleModule manually registered with IOC container");
        }

        /// <summary>
        /// 完整的依赖注入示例
        /// 展示如何设置IOC容器并注册模块
        /// </summary>
        /// <param name="gameCore">游戏核心实例</param>
        public static void SetupDependencyInjectionExample(GameCore gameCore)
        {
            // 创建IOC容器
            var container = new IOCContainer();

            // 注册一些服务到容器中
            container.RegisterSingleton(new AudioModule());
            container.RegisterSingleton(new NetworkModule());
            container.RegisterSingleton(new UIModule());
            container.RegisterSingleton(new GameLogicModule());

            // 将容器注册到游戏核心中（如果支持的话）
            // 这里假设GameCore有一个SetContainer方法
            // gameCore.SetContainer(container);

            // 手动注册带依赖注入的模块
            RegisterModulesWithDependencies(gameCore, container);

            Debug.Log("Dependency injection setup completed");
        }
    }
}
