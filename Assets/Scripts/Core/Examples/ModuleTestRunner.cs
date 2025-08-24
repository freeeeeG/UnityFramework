using UnityEngine;
using UnityFramework.Core;

namespace UnityFramework.Examples
{
    /// <summary>
    /// 模块测试运行器
    /// 用于在Inspector中测试各种模块功能
    /// </summary>
    public class ModuleTestRunner : MonoBehaviour
    {
        [Header("Test Configuration")]
        [SerializeField]
        private bool _runTestsOnStart = false;

        [SerializeField]
        private string[] _testTags = new string[] { "test" };

        private GameCore _gameCore;

        private void Start()
        {
            if (_runTestsOnStart)
            {
                StartCoroutine(RunTestsAfterDelay());
            }
        }

        private System.Collections.IEnumerator RunTestsAfterDelay()
        {
            // 等待一帧确保GameCore初始化完成
            yield return null;

            _gameCore = FindObjectOfType<GameCore>();
            if (_gameCore != null)
            {
                RunBasicTests();
            }
            else
            {
                Debug.LogWarning("[ModuleTestRunner] GameCore not found in scene!");
            }
        }

        /// <summary>
        /// 运行基本测试
        /// </summary>
        [ContextMenu("Run Basic Tests")]
        public void RunBasicTests()
        {
            if (_gameCore == null)
            {
                _gameCore = FindObjectOfType<GameCore>();
                if (_gameCore == null)
                {
                    Debug.LogError("[ModuleTestRunner] GameCore not found in scene!");
                    return;
                }
            }

            Debug.Log("=== Running Module Tests ===");

            // 测试模块配置
            ModuleRegistrationExampleTest.ModuleConfigurationTest(_gameCore);

            // 测试标签加载
            ModuleRegistrationExampleTest.LoadModulesByTagsTest(_gameCore, _testTags);

            // 测试获取模块
            ModuleRegistrationExampleTest.GetModulesByTagTest(_gameCore, "test");

            Debug.Log("=== Basic Tests Completed ===");
        }

        /// <summary>
        /// 测试依赖注入
        /// </summary>
        [ContextMenu("Test Dependency Injection")]
        public void TestDependencyInjection()
        {
            if (_gameCore == null)
            {
                _gameCore = FindObjectOfType<GameCore>();
                if (_gameCore == null)
                {
                    Debug.LogError("[ModuleTestRunner] GameCore not found in scene!");
                    return;
                }
            }

            Debug.Log("=== Testing Dependency Injection ===");
            ModuleRegistrationExampleTest.SetupDependencyInjectionTest(_gameCore);
            Debug.Log("=== Dependency Injection Test Completed ===");
        }

        /// <summary>
        /// 显示模块信息
        /// </summary>
        [ContextMenu("Show Module Information")]
        public void ShowModuleInformation()
        {
            if (_gameCore == null)
            {
                _gameCore = FindObjectOfType<GameCore>();
                if (_gameCore == null)
                {
                    Debug.LogError("[ModuleTestRunner] GameCore not found in scene!");
                    return;
                }
            }

            var moduleManager = _gameCore.ModuleManager;
            Debug.Log("=== Module Information ===");
            Debug.Log($"Total Modules: {moduleManager.AllModules.Count}");
            Debug.Log($"Default Modules: {moduleManager.DefaultModules.Count}");
            Debug.Log($"Feature Modules: {moduleManager.FeatureModules.Count}");

            Debug.Log("\n--- All Modules ---");
            foreach (var module in moduleManager.AllModules)
            {
                Debug.Log(
                    $"- {module.ModuleName} ({module.ModuleType}) - Priority: {module.Priority}"
                );
            }
        }

        /// <summary>
        /// 测试特定标签的模块
        /// </summary>
        [ContextMenu("Test Tag-based Loading")]
        public void TestTagBasedLoading()
        {
            if (_gameCore == null)
            {
                _gameCore = FindObjectOfType<GameCore>();
                if (_gameCore == null)
                {
                    Debug.LogError("[ModuleTestRunner] GameCore not found in scene!");
                    return;
                }
            }

            Debug.Log("=== Testing Tag-based Loading ===");

            // 测试加载带有"test"标签的模块
            string[] testTags = { "test" };
            _gameCore.LoadModulesByTags(testTags);

            // 显示结果
            var modules = _gameCore.ModuleManager.GetModulesByTag<IGameModule>("test");
            Debug.Log($"Found {modules.Count} modules with 'test' tag");

            foreach (var module in modules)
            {
                Debug.Log($"  - {module.ModuleName} ({module.ModuleType})");
            }
        }

        /// <summary>
        /// 清理测试环境
        /// </summary>
        [ContextMenu("Cleanup Test Environment")]
        public void CleanupTestEnvironment()
        {
            Debug.Log("=== Cleaning up test environment ===");

            // 这里可以添加清理逻辑
            // 比如销毁测试模块、重置状态等

            Debug.Log("Test environment cleanup completed");
        }
    }
}
