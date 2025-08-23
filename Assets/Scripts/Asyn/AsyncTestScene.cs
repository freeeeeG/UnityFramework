using UnityEngine;
using UnityFramework.Asyn;

namespace UnityFramework.Examples
{
    /// <summary>
    /// 异步工具测试场景
    /// 在Unity编辑器中创建一个简单的测试环境
    /// </summary>
    public class AsyncTestScene : MonoBehaviour
    {
        [Header("测试控制")]
        [SerializeField]
        private bool autoStart = true;

        [SerializeField]
        private float testInterval = 2f;

        [Header("测试状态")]
        [SerializeField]
        private int activeCoroutines = 0;

        [SerializeField]
        private float lastTestTime = 0f;

        private CancellationToken _testToken;
        private Coroutine _autoTestCoroutine;

        private void Start()
        {
            if (autoStart)
            {
                StartAutoTest();
            }
        }

        private void StartAutoTest()
        {
            _testToken = new CancellationToken();
            _autoTestCoroutine = AsyncUtility.DelaySeconds(
                testInterval,
                () =>
                {
                    RunRandomTest();
                    StartAutoTest(); // 递归调用，持续测试
                }
            );
        }

        private void RunRandomTest()
        {
            int testType = Random.Range(0, 5);
            activeCoroutines++;
            lastTestTime = Time.time;

            switch (testType)
            {
                case 0:
                    TestDelayFrames();
                    break;
                case 1:
                    TestDelaySeconds();
                    break;
                case 2:
                    TestWaitUntil();
                    break;
                case 3:
                    TestFromTask();
                    break;
                case 4:
                    TestProcessBatch();
                    break;
            }
        }

        private void TestDelayFrames()
        {
            Debug.Log("开始测试: 延迟帧数执行");
            AsyncUtility.DelayFrames(
                Random.Range(30, 120),
                () =>
                {
                    Debug.Log("延迟帧数测试完成");
                    activeCoroutines--;
                }
            );
        }

        private void TestDelaySeconds()
        {
            float delay = Random.Range(1f, 3f);
            Debug.Log($"开始测试: 延迟{delay}秒执行");
            AsyncUtility.DelaySeconds(
                delay,
                () =>
                {
                    Debug.Log("延迟时间测试完成");
                    activeCoroutines--;
                }
            );
        }

        private void TestWaitUntil()
        {
            Debug.Log("开始测试: 条件等待");
            AsyncUtility.WaitUntil(
                () => Time.time > lastTestTime + 2f,
                () =>
                {
                    Debug.Log("条件等待测试完成");
                    activeCoroutines--;
                }
            );
        }

        private void TestFromTask()
        {
            Debug.Log("开始测试: 异步任务包装");
            var task = SimulateAsyncTask();
            AsyncUtility.FromTask(
                task,
                () =>
                {
                    Debug.Log("异步任务测试完成");
                    activeCoroutines--;
                },
                (ex) =>
                {
                    Debug.LogError($"异步任务测试失败: {ex.Message}");
                    activeCoroutines--;
                }
            );
        }

        private void TestProcessBatch()
        {
            Debug.Log("开始测试: 批量处理");
            var items = new int[] { 1, 2, 3, 4, 5 };
            AsyncUtility.ProcessBatch(
                items,
                ProcessTestItem,
                2,
                () =>
                {
                    Debug.Log("批量处理测试完成");
                    activeCoroutines--;
                },
                (progress) => Debug.Log($"批量处理进度: {progress:P0}")
            );
        }

        private async System.Threading.Tasks.Task SimulateAsyncTask()
        {
            await System.Threading.Tasks.Task.Delay(Random.Range(1000, 3000));
            if (Random.Range(0f, 1f) < 0.2f) // 20%概率失败
            {
                throw new System.Exception("模拟任务失败");
            }
        }

        private async System.Threading.Tasks.Task ProcessTestItem(int item)
        {
            await System.Threading.Tasks.Task.Delay(Random.Range(500, 1500));
            Debug.Log($"处理项目 {item}");
        }

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(10, 10, 300, 250));

            GUILayout.Label("异步工具测试场景", GUI.skin.box);
            GUILayout.Space(10);

            GUILayout.Label($"活跃协程数: {activeCoroutines}");
            GUILayout.Label($"最后测试时间: {lastTestTime:F1}");
            GUILayout.Space(10);

            if (GUILayout.Button("开始自动测试"))
            {
                if (_autoTestCoroutine != null)
                {
                    CoroutineManager.Instance.StopCoroutine(_autoTestCoroutine);
                }
                StartAutoTest();
            }

            if (GUILayout.Button("停止自动测试"))
            {
                if (_autoTestCoroutine != null)
                {
                    CoroutineManager.Instance.StopCoroutine(_autoTestCoroutine);
                    _autoTestCoroutine = null;
                }
                _testToken?.Cancel();
            }

            if (GUILayout.Button("运行随机测试"))
            {
                RunRandomTest();
            }

            if (GUILayout.Button("清理所有协程"))
            {
                // 注意：这会停止所有协程，包括其他脚本的协程
                StopAllCoroutines();
                activeCoroutines = 0;
            }

            GUILayout.Space(10);
            GUILayout.Label("测试说明:", GUI.skin.box);
            GUILayout.Label("• 自动测试会持续运行随机测试");
            GUILayout.Label("• 每个测试完成后会减少活跃协程计数");
            GUILayout.Label("• 可以手动运行测试或停止自动测试");

            GUILayout.EndArea();
        }

        private void OnDestroy()
        {
            // 清理资源
            if (_autoTestCoroutine != null)
            {
                CoroutineManager.Instance.StopCoroutine(_autoTestCoroutine);
            }
            _testToken?.Cancel();
        }
    }
}
