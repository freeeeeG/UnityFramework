using UnityEngine;
using UnityFramework.Core;

namespace UnityFramework.Examples
{
    /// <summary>
    /// GameCore使用示例
    /// 展示如何在场景中使用GameCore系统
    /// </summary>
    public class GameCoreExample : MonoBehaviour
    {
        [Header("GameCore 使用示例")]
        [SerializeField]
        private bool _showUsageExample = true;

        private GameCore _gameCore;
        private IIOCContainer _container;

        private void Start()
        {
            if (_showUsageExample)
            {
                ShowUsageExample();
            }
        }

        /// <summary>
        /// 展示使用示例
        /// </summary>
        private void ShowUsageExample()
        {
            // 1. 查找场景中的GameCore组件
            _gameCore = FindObjectOfType<GameCore>();

            if (_gameCore == null)
            {
                Debug.LogWarning("场景中未找到GameCore组件，请确保已添加GameCore组件到场景中");
                return;
            }

            Debug.Log("=== GameCore 使用示例 ===");

            // 2. 获取IOC容器
            _container = _gameCore.Container;
            Debug.Log("✓ 成功获取IOC容器");

            // 3. 注册自定义服务
            RegisterCustomServices();

            // 4. 获取已注册的服务
            GetRegisteredServices();

            // 5. 获取模块管理器
            GetModuleManager();

            Debug.Log("=== 示例完成 ===");
        }

        /// <summary>
        /// 注册自定义服务
        /// </summary>
        private void RegisterCustomServices()
        {
            try
            {
                // 注册单例服务
                var playerService = new PlayerService();
                _container.RegisterSingleton<IPlayerService>(playerService);
                Debug.Log("✓ 注册PlayerService单例成功");

                // 注册工厂服务
                _container.RegisterFactory<IWeaponService>(() => new WeaponService());
                Debug.Log("✓ 注册WeaponService工厂成功");

                // 注册普通实例
                var inventoryService = new InventoryService();
                _container.Register<IInventoryService>(inventoryService);
                Debug.Log("✓ 注册InventoryService实例成功");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"✗ 注册服务失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 获取已注册的服务
        /// </summary>
        private void GetRegisteredServices()
        {
            try
            {
                // 获取单例服务
                var playerService = _container.Resolve<IPlayerService>();
                Debug.Log($"✓ 获取PlayerService成功：{playerService.GetPlayerName()}");

                // 获取工厂服务
                var weaponService = _container.Resolve<IWeaponService>();
                Debug.Log($"✓ 获取WeaponService成功：{weaponService.GetWeaponName()}");

                // 获取普通实例
                var inventoryService = _container.Resolve<IInventoryService>();
                Debug.Log($"✓ 获取InventoryService成功：{inventoryService.GetItemCount()} 个物品");

                // 尝试获取服务
                if (_container.TryResolve<IPlayerService>(out var player))
                {
                    Debug.Log($"✓ TryResolve成功：{player.GetPlayerName()}");
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"✗ 获取服务失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 获取模块管理器
        /// </summary>
        private void GetModuleManager()
        {
            try
            {
                var moduleManager = _gameCore.ModuleManager;
                if (moduleManager != null)
                {
                    var modules = moduleManager.GetAllModules();
                    Debug.Log($"✓ 模块管理器获取成功，当前有 {modules.Count} 个模块");

                    foreach (var module in modules)
                    {
                        Debug.Log($"  - {module.ModuleName} (优先级: {module.Priority})");
                    }
                }
                else
                {
                    Debug.LogWarning("⚠ 模块管理器为空");
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"✗ 获取模块管理器失败：{ex.Message}");
            }
        }

        // 示例服务接口和实现
        public interface IPlayerService
        {
            string GetPlayerName();
        }

        public class PlayerService : IPlayerService
        {
            public string GetPlayerName() => "玩家001";
        }

        public interface IWeaponService
        {
            string GetWeaponName();
        }

        public class WeaponService : IWeaponService
        {
            public string GetWeaponName() => "激光剑";
        }

        public interface IInventoryService
        {
            int GetItemCount();
        }

        public class InventoryService : IInventoryService
        {
            public int GetItemCount() => 42;
        }
    }
}
