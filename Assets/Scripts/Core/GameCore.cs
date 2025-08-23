using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace UnityFramework.Core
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
    /// IOC容器接口
    /// </summary>
    public interface IIOCContainer
    {
        /// <summary>
        /// 注册服务
        /// </summary>
        void Register<T>(T instance)
            where T : class;

        /// <summary>
        /// 注册服务（单例模式）
        /// </summary>
        void RegisterSingleton<T>(T instance)
            where T : class;

        /// <summary>
        /// 注册服务（工厂模式）
        /// </summary>
        void RegisterFactory<T>(Func<T> factory)
            where T : class;

        /// <summary>
        /// 解析服务
        /// </summary>
        T Resolve<T>()
            where T : class;

        /// <summary>
        /// 尝试解析服务
        /// </summary>
        bool TryResolve<T>(out T instance)
            where T : class;

        /// <summary>
        /// 检查服务是否已注册
        /// </summary>
        bool IsRegistered<T>()
            where T : class;
    }

    /// <summary>
    /// IOC容器实现
    /// </summary>
    public class IOCContainer : IIOCContainer
    {
        private readonly Dictionary<Type, object> _singletons = new Dictionary<Type, object>();
        private readonly Dictionary<Type, Func<object>> _factories =
            new Dictionary<Type, Func<object>>();
        private readonly Dictionary<Type, object> _instances = new Dictionary<Type, object>();

        public void Register<T>(T instance)
            where T : class
        {
            if (instance == null)
                throw new ArgumentNullException(nameof(instance));

            _instances[typeof(T)] = instance;
        }

        public void RegisterSingleton<T>(T instance)
            where T : class
        {
            if (instance == null)
                throw new ArgumentNullException(nameof(instance));

            _singletons[typeof(T)] = instance;
        }

        public void RegisterFactory<T>(Func<T> factory)
            where T : class
        {
            if (factory == null)
                throw new ArgumentNullException(nameof(factory));

            _factories[typeof(T)] = () => factory();
        }

        public T Resolve<T>()
            where T : class
        {
            var type = typeof(T);

            // 检查单例
            if (_singletons.TryGetValue(type, out var singleton))
                return (T)singleton;

            // 检查实例
            if (_instances.TryGetValue(type, out var instance))
                return (T)instance;

            // 检查工厂
            if (_factories.TryGetValue(type, out var factory))
                return (T)factory();

            throw new InvalidOperationException($"Service of type {type.Name} is not registered.");
        }

        public bool TryResolve<T>(out T instance)
            where T : class
        {
            try
            {
                instance = Resolve<T>();
                return true;
            }
            catch
            {
                instance = null;
                return false;
            }
        }

        public bool IsRegistered<T>()
            where T : class
        {
            var type = typeof(T);
            return _singletons.ContainsKey(type)
                || _instances.ContainsKey(type)
                || _factories.ContainsKey(type);
        }
    }

    /// <summary>
    /// 模块管理器
    /// </summary>
    public class ModuleManager
    {
        private readonly List<IGameModule> _modules = new List<IGameModule>();
        private readonly IIOCContainer _container;
        private bool _isInitialized = false;

        public ModuleManager(IIOCContainer container)
        {
            _container = container ?? throw new ArgumentNullException(nameof(container));
        }

        /// <summary>
        /// 注册模块
        /// </summary>
        public void RegisterModule(IGameModule module)
        {
            if (module == null)
                throw new ArgumentNullException(nameof(module));

            if (_modules.Exists(m => m.ModuleName == module.ModuleName))
                throw new InvalidOperationException(
                    $"Module {module.ModuleName} is already registered."
                );

            _modules.Add(module);

            // 按优先级排序
            _modules.Sort((a, b) => a.Priority.CompareTo(b.Priority));
        }

        /// <summary>
        /// 自动发现并注册模块
        /// </summary>
        public void AutoDiscoverModules()
        {
            var moduleTypes = FindModuleTypes();

            foreach (var type in moduleTypes)
            {
                try
                {
                    var module = (IGameModule)Activator.CreateInstance(type);
                    RegisterModule(module);
                    Debug.Log($"Auto-discovered module: {module.ModuleName}");
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Failed to create module {type.Name}: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// 查找所有模块类型
        /// </summary>
        private Type[] FindModuleTypes()
        {
            var moduleTypes = new List<Type>();
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();

            foreach (var assembly in assemblies)
            {
                try
                {
                    var types = assembly.GetTypes();
                    foreach (var type in types)
                    {
                        if (
                            typeof(IGameModule).IsAssignableFrom(type)
                            && !type.IsInterface
                            && !type.IsAbstract
                        )
                        {
                            moduleTypes.Add(type);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"Failed to scan assembly {assembly.FullName}: {ex.Message}");
                }
            }

            return moduleTypes.ToArray();
        }

        /// <summary>
        /// 初始化所有模块
        /// </summary>
        public void InitializeModules()
        {
            if (_isInitialized)
                return;

            Debug.Log("Initializing modules...");

            foreach (var module in _modules)
            {
                try
                {
                    module.Initialize();
                    Debug.Log($"Module {module.ModuleName} initialized successfully.");
                }
                catch (Exception ex)
                {
                    Debug.LogError(
                        $"Failed to initialize module {module.ModuleName}: {ex.Message}"
                    );
                }
            }

            _isInitialized = true;
            Debug.Log("All modules initialized.");
        }

        /// <summary>
        /// 更新所有模块
        /// </summary>
        public void UpdateModules()
        {
            if (!_isInitialized)
                return;

            foreach (var module in _modules)
            {
                try
                {
                    module.Update();
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Error updating module {module.ModuleName}: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// 销毁所有模块
        /// </summary>
        public void DestroyModules()
        {
            if (!_isInitialized)
                return;

            Debug.Log("Destroying modules...");

            // 按相反顺序销毁
            for (int i = _modules.Count - 1; i >= 0; i--)
            {
                try
                {
                    _modules[i].Destroy();
                    Debug.Log($"Module {_modules[i].ModuleName} destroyed successfully.");
                }
                catch (Exception ex)
                {
                    Debug.LogError(
                        $"Failed to destroy module {_modules[i].ModuleName}: {ex.Message}"
                    );
                }
            }

            _modules.Clear();
            _isInitialized = false;
            Debug.Log("All modules destroyed.");
        }

        /// <summary>
        /// 获取模块
        /// </summary>
        public T GetModule<T>()
            where T : class, IGameModule
        {
            return _modules.OfType<T>().FirstOrDefault();
        }

        /// <summary>
        /// 获取所有模块
        /// </summary>
        public IReadOnlyList<IGameModule> GetAllModules()
        {
            return _modules.AsReadOnly();
        }
    }

    /// <summary>
    /// 核心系统
    /// </summary>
    public class GameCore : MonoBehaviour
    {
        [Header("IOC Container Settings")]
        [SerializeField]
        private bool _autoDiscoverModules = true;

        [SerializeField]
        private bool _initializeOnStart = true;

        private IIOCContainer _container;
        private ModuleManager _moduleManager;

        public IIOCContainer Container => _container;
        public ModuleManager ModuleManager => _moduleManager;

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
            _moduleManager = new ModuleManager(_container);
            _container.RegisterSingleton<ModuleManager>(_moduleManager);

            // 自动发现模块
            if (_autoDiscoverModules)
            {
                _moduleManager.AutoDiscoverModules();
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
