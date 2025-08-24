using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityFramework.Core.Interfaces;
using UnityFramework.Core.Modules;

namespace UnityFramework.Core.Management
{
    /// <summary>
    /// 模块管理器 - 重构后的灵活版本
    /// </summary>
    public class ModuleManager
    {
        private readonly List<IGameModule> _allModules = new List<IGameModule>();
        private readonly List<DefaultModule> _defaultModules = new List<DefaultModule>();
        private readonly List<FeatureModule> _featureModules = new List<FeatureModule>();
        private readonly IIOCContainer _container;
        private readonly IModuleConfiguration _configuration;
        private bool _isInitialized = false;

        public IReadOnlyList<DefaultModule> DefaultModules => _defaultModules.AsReadOnly();
        public IReadOnlyList<FeatureModule> FeatureModules => _featureModules.AsReadOnly();
        public IReadOnlyList<IGameModule> AllModules => _allModules.AsReadOnly();

        public ModuleManager(IIOCContainer container, IModuleConfiguration configuration = null)
        {
            _container = container ?? throw new ArgumentNullException(nameof(container));
            _configuration = configuration ?? new Configuration.DefaultModuleConfiguration();
        }

        /// <summary>
        /// 注册模块
        /// </summary>
        public void RegisterModule(IGameModule module)
        {
            if (module == null)
                throw new ArgumentNullException(nameof(module));

            if (_allModules.Exists(m => m.ModuleName == module.ModuleName))
                throw new InvalidOperationException(
                    $"Module {module.ModuleName} is already registered."
                );

            _allModules.Add(module);

            // 根据模块类型分类
            if (module is DefaultModule defaultModule)
            {
                _defaultModules.Add(defaultModule);
            }
            else if (module is FeatureModule featureModule)
            {
                _featureModules.Add(featureModule);
            }

            // 按优先级排序
            _allModules.Sort((a, b) => a.Priority.CompareTo(b.Priority));
            _defaultModules.Sort((a, b) => a.Priority.CompareTo(b.Priority));
            _featureModules.Sort((a, b) => a.Priority.CompareTo(b.Priority));
        }

        /// <summary>
        /// 根据配置自动发现并注册模块
        /// </summary>
        public void AutoDiscoverModules()
        {
            var moduleTypes = FindModuleTypes();

            foreach (var type in moduleTypes)
            {
                try
                {
                    var module = (IGameModule)Activator.CreateInstance(type);

                    // 根据配置决定是否注册
                    if (ShouldRegisterModule(module))
                    {
                        RegisterModule(module);
                        Debug.Log(
                            $"Auto-discovered and registered module: {module.ModuleName} ({module.ModuleType})"
                        );
                    }
                    else
                    {
                        Debug.Log($"Module {module.ModuleName} skipped based on configuration");
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Failed to create module {type.Name}: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// 根据配置加载指定标签的模块
        /// </summary>
        public void LoadModulesByTags(string[] tags)
        {
            var moduleTypes = FindModuleTypes();

            foreach (var type in moduleTypes)
            {
                try
                {
                    var module = (IGameModule)Activator.CreateInstance(type);

                    // 检查模块标签是否匹配
                    if (module.Tags != null && module.Tags.Any(tag => tags.Contains(tag)))
                    {
                        if (!_allModules.Exists(m => m.ModuleName == module.ModuleName))
                        {
                            RegisterModule(module);
                            Debug.Log($"Loaded module by tag: {module.ModuleName}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Failed to create module {type.Name}: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// 判断是否应该注册模块
        /// </summary>
        private bool ShouldRegisterModule(IGameModule module)
        {
            // 默认模块总是注册（如果启用）
            if (module is DefaultModule && _configuration.EnableDefaultModules)
                return true;

            // 功能模块根据配置决定
            if (module is FeatureModule && _configuration.EnableFeatureModules)
            {
                // 检查标签过滤
                if (
                    _configuration.DisabledFeatureTags != null
                    && module.Tags != null
                    && module.Tags.Any(tag => _configuration.DisabledFeatureTags.Contains(tag))
                )
                {
                    return false;
                }

                // 如果指定了启用的标签，则只加载匹配的模块
                if (
                    _configuration.EnabledFeatureTags != null
                    && _configuration.EnabledFeatureTags.Length > 0
                )
                {
                    return module.Tags != null
                        && module.Tags.Any(tag => _configuration.EnabledFeatureTags.Contains(tag));
                }

                return true;
            }

            return false;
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

            foreach (var module in _allModules)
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

            foreach (var module in _allModules)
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
            for (int i = _allModules.Count - 1; i >= 0; i--)
            {
                try
                {
                    _allModules[i].Destroy();
                    Debug.Log($"Module {_allModules[i].ModuleName} destroyed successfully.");
                }
                catch (Exception ex)
                {
                    Debug.LogError(
                        $"Failed to destroy module {_allModules[i].ModuleName}: {ex.Message}"
                    );
                }
            }

            _allModules.Clear();
            _defaultModules.Clear();
            _featureModules.Clear();
            _isInitialized = false;
            Debug.Log("All modules destroyed.");
        }

        /// <summary>
        /// 获取模块
        /// </summary>
        public T GetModule<T>()
            where T : class, IGameModule
        {
            return _allModules.OfType<T>().FirstOrDefault();
        }

        /// <summary>
        /// 根据标签获取模块
        /// </summary>
        public List<T> GetModulesByTag<T>(string tag)
            where T : class, IGameModule
        {
            return _allModules
                .OfType<T>()
                .Where(m => m.Tags != null && m.Tags.Contains(tag))
                .ToList();
        }

        /// <summary>
        /// 根据类型获取模块
        /// </summary>
        public List<T> GetModulesByType<T>()
            where T : class, IGameModule
        {
            return _allModules.OfType<T>().ToList();
        }

        /// <summary>
        /// 获取所有模块
        /// </summary>
        public IReadOnlyList<IGameModule> GetAllModules()
        {
            return _allModules.AsReadOnly();
        }
    }
}
