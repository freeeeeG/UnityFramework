using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityFramework.Asyn;

namespace UnityFramework.Examples
{
    /// <summary>
    /// 异步工具使用示例
    /// 展示AsyncUtility的各种用法
    /// </summary>
    public class AsyncUtilityExample : MonoBehaviour
    {
        [Header("测试设置")]
        [SerializeField]
        private float testDelay = 2f;

        [SerializeField]
        private int testFrames = 60;

        [SerializeField]
        private int maxConcurrency = 3;

        private CancellationToken _cancellationToken;
        private Coroutine _currentCoroutine;

        private void Start()
        {
            _cancellationToken = new CancellationToken();
            Debug.Log("=== 异步工具使用示例开始 ===");

            // 运行各种示例
            RunDelayExamples();
            RunWaitUntilExamples();
            RunTaskExamples();
            RunBatchExamples();
        }

        #region 延迟执行示例

        private void RunDelayExamples()
        {
            Debug.Log("\n--- 延迟执行示例 ---");

            // 延迟帧数执行
            AsyncUtility.DelayFrames(
                testFrames,
                () =>
                {
                    Debug.Log($"延迟 {testFrames} 帧后执行");
                }
            );

            // 延迟时间执行
            AsyncUtility.DelaySeconds(
                testDelay,
                () =>
                {
                    Debug.Log($"延迟 {testDelay} 秒后执行");
                }
            );

            // 可取消的延迟执行
            _currentCoroutine = AsyncUtility.DelaySeconds(
                testDelay * 2,
                () =>
                {
                    Debug.Log("这个延迟执行被取消了");
                },
                _cancellationToken
            );

            // 3秒后取消
            AsyncUtility.DelaySeconds(
                3f,
                () =>
                {
                    _cancellationToken.Cancel();
                    Debug.Log("延迟执行被取消");
                }
            );
        }

        #endregion

        #region 条件等待示例

        private void RunWaitUntilExamples()
        {
            Debug.Log("\n--- 条件等待示例 ---");

            // 等待直到某个条件满足
            AsyncUtility.WaitUntil(
                () => Time.time > 5f,
                () =>
                {
                    Debug.Log("游戏时间超过5秒，条件满足");
                }
            );

            // 带超时的条件等待
            AsyncUtility.WaitUntil(
                () => Input.GetKeyDown(KeyCode.Space), // 等待按下空格键
                10f, // 10秒超时
                () => Debug.Log("成功按下空格键！"),
                () => Debug.Log("等待超时，没有按下空格键")
            );
        }

        #endregion

        #region 异步任务示例

        private void RunTaskExamples()
        {
            Debug.Log("\n--- 异步任务示例 ---");

            // 模拟异步网络请求
            var networkTask = SimulateNetworkRequest();
            AsyncUtility.FromTask(
                networkTask,
                () => Debug.Log("网络请求完成"),
                (ex) => Debug.LogError($"网络请求失败: {ex.Message}")
            );

            // 模拟异步数据加载
            var dataTask = SimulateDataLoad();
            AsyncUtility.FromTask(
                dataTask,
                (data) => Debug.Log($"数据加载完成，结果: {data}"),
                (ex) => Debug.LogError($"数据加载失败: {ex.Message}")
            );
        }

        private async Task SimulateNetworkRequest()
        {
            await Task.Delay(2000); // 模拟2秒网络延迟
            if (UnityEngine.Random.Range(0f, 1f) < 0.1f) // 10%概率失败
            {
                throw new Exception("网络连接超时");
            }
        }

        private async Task<string> SimulateDataLoad()
        {
            await Task.Delay(1500); // 模拟1.5秒加载时间
            return $"数据_{UnityEngine.Random.Range(1000, 9999)}";
        }

        #endregion

        #region 批量操作示例

        private void RunBatchExamples()
        {
            Debug.Log("\n--- 批量操作示例 ---");

            // 准备测试数据
            var testItems = new List<int>();
            for (int i = 1; i <= 10; i++)
            {
                testItems.Add(i);
            }

            // 批量处理
            AsyncUtility.ProcessBatch(
                testItems,
                ProcessItem,
                maxConcurrency,
                () => Debug.Log("所有项目处理完成！"),
                (progress) => Debug.Log($"处理进度: {progress:P0}")
            );
        }

        private async Task ProcessItem(int item)
        {
            // 模拟处理时间
            int delayMs = UnityEngine.Random.Range(500, 2000);
            await Task.Delay(delayMs);

            Debug.Log($"项目 {item} 处理完成，耗时 {delayMs}ms");
        }

        #endregion

        #region 实用工具方法

        /// <summary>
        /// 停止当前协程
        /// </summary>
        public void StopCurrentCoroutine()
        {
            if (_currentCoroutine != null)
            {
                CoroutineManager.Instance.StopCoroutine(_currentCoroutine);
                _currentCoroutine = null;
                Debug.Log("当前协程已停止");
            }
        }

        /// <summary>
        /// 重置取消令牌
        /// </summary>
        public void ResetCancellationToken()
        {
            _cancellationToken.Reset();
            Debug.Log("取消令牌已重置");
        }

        /// <summary>
        /// 演示链式异步操作
        /// </summary>
        public void RunChainedOperations()
        {
            Debug.Log("\n--- 链式异步操作示例 ---");

            // 第一步：延迟1秒
            AsyncUtility.DelaySeconds(
                1f,
                () =>
                {
                    Debug.Log("第一步完成");

                    // 第二步：等待条件
                    AsyncUtility.WaitUntil(
                        () => Time.time > 10f,
                        () =>
                        {
                            Debug.Log("第二步完成");

                            // 第三步：执行异步任务
                            var finalTask = SimulateDataLoad();
                            AsyncUtility.FromTask(
                                finalTask,
                                (data) =>
                                {
                                    Debug.Log($"第三步完成，最终结果: {data}");
                                }
                            );
                        }
                    );
                }
            );
        }

        #endregion

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(10, 10, 300, 200));
            GUILayout.Label("异步工具测试控制");

            if (GUILayout.Button("停止当前协程"))
            {
                StopCurrentCoroutine();
            }

            if (GUILayout.Button("重置取消令牌"))
            {
                ResetCancellationToken();
            }

            if (GUILayout.Button("运行链式操作"))
            {
                RunChainedOperations();
            }

            GUILayout.EndArea();
        }
    }
}
