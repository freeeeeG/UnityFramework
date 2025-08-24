using UnityEngine;
using UnityFramework.Core.Configuration;
using UnityFramework.Core.Implementation;
using UnityFramework.Core.Interfaces;
using UnityFramework.Core.Management;

namespace UnityFramework.Core
{
    /// <summary>
    /// 核心系统
    /// </summary>
    public class GameCore : MonoBehaviour
    {
        [Header("Module Configuration")]
        [SerializeField]
        private DefaultModuleConfiguration _moduleConfiguration = new DefaultModuleConfiguration();

        [Header("IOC Container Settings")]
        [SerializeField]
        private bool _autoDiscoverModules = true;

        [SerializeField]
        private bool _initializeOnStart = true;

        private IIOCContainer _container;
        private ModuleManager _moduleManager;

        public IIOCContainer Container => _container;
        public ModuleManager ModuleManager => _moduleManager;
        public IModuleConfiguration ModuleConfiguration => _moduleConfiguration;

        private void Awake()
        {
            InitializeCore();
        }

        private void Start()
        {
            if (_initializeOnStart)
            {
                InitializeModules();
            }
        }

        private void Update()
        {
            _moduleManager?.UpdateModules();
        }

        private void OnDestroy()
        {
            _moduleManager?.DestroyModules();
        }

        /// <summary>
        /// 初始化核心系统
        /// </summary>
        private void InitializeCore()
        {
            // 创建IOC容器
            _container = new IOCContainer();

            // 注册自身到容器
            _container.RegisterSingleton<GameCore>(this);
            _container.RegisterSingleton<IIOCContainer>(_container);

            // 创建模块管理器
            _moduleManager = new ModuleManager(_container, _moduleConfiguration);
            _container.RegisterSingleton<ModuleManager>(_moduleManager);

            // 根据配置加载模块
            if (_autoDiscoverModules)
            {
                switch (_moduleConfiguration.LoadStrategy)
                {
                    case ModuleLoadStrategy.AutoDiscover:
                        _moduleManager.AutoDiscoverModules();
                        break;
                    case ModuleLoadStrategy.ConfigBased:
                        if (
                            _moduleConfiguration.EnabledFeatureTags != null
                            && _moduleConfiguration.EnabledFeatureTags.Length > 0
                        )
                        {
                            _moduleManager.LoadModulesByTags(
                                _moduleConfiguration.EnabledFeatureTags
                            );
                        }
                        else
                        {
                            _moduleManager.AutoDiscoverModules();
                        }
                        break;
                    case ModuleLoadStrategy.Manual:
                        // 手动模式，不自动加载
                        break;
                }
            }

            Debug.Log("Core system initialized successfully.");
        }

        /// <summary>
        /// 手动初始化模块
        /// </summary>
        public void InitializeModules()
        {
            _moduleManager?.InitializeModules();
        }

        /// <summary>
        /// 手动注册模块
        /// </summary>
        public void RegisterModule(IGameModule module)
        {
            _moduleManager?.RegisterModule(module);
        }

        /// <summary>
        /// 根据标签加载模块
        /// </summary>
        public void LoadModulesByTags(string[] tags)
        {
            _moduleManager?.LoadModulesByTags(tags);
        }

        /// <summary>
        /// 获取服务
        /// </summary>
        public T GetService<T>()
            where T : class
        {
            return _container?.Resolve<T>();
        }

        /// <summary>
        /// 尝试获取服务
        /// </summary>
        public bool TryGetService<T>(out T service)
            where T : class
        {
            service = null;
            return _container?.TryResolve<T>(out service) ?? false;
        }
    }
}
