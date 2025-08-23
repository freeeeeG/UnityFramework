using UnityEngine;
using UnityFramework.Core;
using UnityFramework.Examples;

namespace UnityFramework.Tests
{
    /// <summary>
    /// IOC容器系统测试脚本
    /// </summary>
    public class IOCContainerTest : MonoBehaviour
    {
        [Header("Test Settings")]
        [SerializeField]
        private bool _runTestsOnStart = true;

        [SerializeField]
        private bool _testManualRegistration = true;

        [SerializeField]
        private bool _testDependencyInjection = true;

        private GameCore _core;
        private IIOCContainer _container;

        private void Start()
        {
            if (_runTestsOnStart)
            {
                RunAllTests();
            }
        }

        /// <summary>
        /// 运行所有测试
        /// </summary>
        public void RunAllTests()
        {
            Debug.Log("=== 开始运行IOC容器系统测试 ===");

            // 等待一帧确保Core系统初始化完成
            StartCoroutine(RunTestsAfterFrame());
        }

        private System.Collections.IEnumerator RunTestsAfterFrame()
        {
            yield return null;

            _core = FindObjectOfType<GameCore>();
            if (_core == null)
            {
                Debug.LogError("未找到 GameCore 组件，请确保场景中有 GameCore 组件");
                yield break;
            }

            _container = _core.Container;

            // 运行各项测试
            TestBasicContainerFunctionality();
            TestModuleManagement();

            if (_testManualRegistration)
                TestManualModuleRegistration();

            if (_testDependencyInjection)
                TestDependencyInjection();

            TestErrorHandling();

            Debug.Log("=== 所有测试完成 ===");
        }

        /// <summary>
        /// 测试基本容器功能
        /// </summary>
        private void TestBasicContainerFunctionality()
        {
            Debug.Log("--- 测试基本容器功能 ---");

            try
            {
                // 测试服务注册
                var testService = new TestService();
                _container.Register<ITestService>(testService);
                Debug.Log("✓ 服务注册成功");

                // 测试服务解析
                var resolvedService = _container.Resolve<ITestService>();
                if (resolvedService == testService)
                {
                    Debug.Log("✓ 服务解析成功");
                }
                else
                {
                    Debug.LogError("✗ 服务解析失败：返回的服务实例不正确");
                }

                // 测试单例注册
                var singletonService = new TestService();
                _container.RegisterSingleton<ITestService>(singletonService);
                Debug.Log("✓ 单例服务注册成功");

                // 测试工厂注册
                _container.RegisterFactory<ITestService>(() => new TestService());
                Debug.Log("✓ 工厂服务注册成功");

                // 测试服务检查
                if (_container.IsRegistered<ITestService>())
                {
                    Debug.Log("✓ 服务注册检查成功");
                }
                else
                {
                    Debug.LogError("✗ 服务注册检查失败");
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"✗ 基本容器功能测试失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 测试模块管理
        /// </summary>
        private void TestModuleManagement()
        {
            Debug.Log("--- 测试模块管理功能 ---");

            try
            {
                var moduleManager = _core.ModuleManager;
                if (moduleManager == null)
                {
                    Debug.LogError("✗ 模块管理器未找到");
                    return;
                }

                // 检查自动发现的模块
                var modules = moduleManager.GetAllModules();
                Debug.Log($"✓ 自动发现模块数量：{modules.Count}");

                foreach (var module in modules)
                {
                    Debug.Log($"  - {module.ModuleName} (Priority: {module.Priority})");
                }

                // 测试获取特定模块
                var audioModule = moduleManager.GetModule<AudioModule>();
                if (audioModule != null)
                {
                    Debug.Log($"✓ 成功获取模块：{audioModule.ModuleName}");
                }
                else
                {
                    Debug.LogWarning("⚠ 未找到AudioModule");
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"✗ 模块管理测试失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 测试手动模块注册
        /// </summary>
        private void TestManualModuleRegistration()
        {
            Debug.Log("--- 测试手动模块注册 ---");

            try
            {
                var moduleManager = _core.ModuleManager;

                // 创建测试模块
                var testModule = new TestModule();

                // 手动注册模块
                moduleManager.RegisterModule(testModule);
                Debug.Log("✓ 手动模块注册成功");

                // 验证模块已注册
                var registeredModule = moduleManager.GetModule<TestModule>();
                if (registeredModule != null)
                {
                    Debug.Log("✓ 手动注册的模块验证成功");
                }
                else
                {
                    Debug.LogError("✗ 手动注册的模块验证失败");
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"✗ 手动模块注册测试失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 测试依赖注入
        /// </summary>
        private void TestDependencyInjection()
        {
            Debug.Log("--- 测试依赖注入功能 ---");

            try
            {
                // 测试从容器获取服务
                var service = _core.GetService<ITestService>();
                if (service != null)
                {
                    Debug.Log("✓ 从Core获取服务成功");
                }
                else
                {
                    Debug.LogWarning("⚠ 从Core获取服务失败");
                }

                // 测试尝试获取服务
                if (_core.TryGetService<ITestService>(out var testService))
                {
                    Debug.Log("✓ TryGetService测试成功");
                }
                else
                {
                    Debug.LogWarning("⚠ TryGetService测试失败");
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"✗ 依赖注入测试失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 测试错误处理
        /// </summary>
        private void TestErrorHandling()
        {
            Debug.Log("--- 测试错误处理功能 ---");

            try
            {
                // 测试解析未注册的服务
                try
                {
                    var unregisteredService = _container.Resolve<IUnregisteredService>();
                    Debug.LogError("✗ 应该抛出异常但未抛出");
                }
                catch (System.InvalidOperationException)
                {
                    Debug.Log("✓ 正确抛出未注册服务异常");
                }

                // 测试注册空实例
                try
                {
                    _container.Register<ITestService>(null);
                    Debug.LogError("✗ 应该抛出空实例异常但未抛出");
                }
                catch (System.ArgumentNullException)
                {
                    Debug.Log("✓ 正确抛出空实例异常");
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"✗ 错误处理测试失败：{ex.Message}");
            }
        }

        // 测试接口和服务
        public interface ITestService
        {
            string GetName();
        }

        public class TestService : ITestService
        {
            public string GetName() => "TestService";
        }

        public interface IUnregisteredService
        {
            string GetName();
        }

        public class TestModule : IGameModule
        {
            public string ModuleName => "TestModule";
            public int Priority => 999; // 低优先级

            public void Initialize()
            {
                Debug.Log($"[{ModuleName}] Test module initialized");
            }

            public void Update()
            {
                // 测试模块不需要更新
            }

            public void Destroy()
            {
                Debug.Log($"[{ModuleName}] Test module destroyed");
            }
        }
    }
}
