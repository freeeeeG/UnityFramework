using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityFramework.Utils;

namespace UnityFramework.Utils.Examples
{
    /// <summary>
    /// 异步工具类使用示例
    /// </summary>
    public class AsyncUtilsExamples : MonoBehaviour
    {
        [Header("测试设置")]
        [SerializeField]
        private float delayTime = 2f;

        [SerializeField]
        private int frameCount = 60;

        [SerializeField]
        private float timeoutTime = 5f;

        private void Start()
        {
            // 启动示例测试
            _ = RunExamplesAsync();
        }

        /// <summary>
        /// 运行所有异步示例
        /// </summary>
        private async Task RunExamplesAsync()
        {
            Debug.Log("开始运行异步工具类示例...");

            // 示例1：基本延迟
            await ExampleBasicDelay();

            // 示例2：等待帧数
            await ExampleWaitForFrames();

            // 示例3：条件等待
            await ExampleWaitUntil();

            // 示例4：超时操作
            await ExampleWithTimeout();

            // 示例5：重试操作
            await ExampleRetryAsync();

            // 示例6：协程等待
            await ExampleWaitForCoroutine();

            // 示例7：时间等待
            await ExampleTimeBasedWaiting();

            Debug.Log("所有异步示例运行完成！");
        }

        /// <summary>
        /// 示例1：基本延迟
        /// </summary>
        private async Task ExampleBasicDelay()
        {
            Debug.Log($"示例1：开始延迟 {delayTime} 秒...");
            await AsyncUtils.Delay(delayTime);
            Debug.Log("示例1：延迟完成！");
        }

        /// <summary>
        /// 示例2：等待帧数
        /// </summary>
        private async Task ExampleWaitForFrames()
        {
            Debug.Log($"示例2：开始等待 {frameCount} 帧...");
            await AsyncUtils.WaitForFrames(frameCount);
            Debug.Log("示例2：帧数等待完成！");
        }

        /// <summary>
        /// 示例3：条件等待
        /// </summary>
        private async Task ExampleWaitUntil()
        {
            Debug.Log("示例3：开始条件等待...");

            // 等待直到某个条件满足
            bool conditionMet = await AsyncUtils.WaitUntil(
                () => Input.GetKeyDown(KeyCode.Space),
                timeoutTime
            );

            if (conditionMet)
            {
                Debug.Log("示例3：条件满足！按下了空格键");
            }
            else
            {
                Debug.Log("示例3：等待超时，未按下空格键");
            }
        }

        /// <summary>
        /// 示例4：超时操作
        /// </summary>
        private async Task ExampleWithTimeout()
        {
            Debug.Log("示例4：开始超时操作测试...");

            // 创建一个长时间运行的任务
            var longRunningTask = LongRunningOperation();

            // 使用超时包装
            string result = await AsyncUtils.WithTimeout(longRunningTask, 3f, "超时默认值");

            Debug.Log($"示例4：结果 = {result}");
        }

        /// <summary>
        /// 示例5：重试操作
        /// </summary>
        private async Task ExampleRetryAsync()
        {
            Debug.Log("示例5：开始重试操作测试...");

            try
            {
                string result = await AsyncUtils.RetryAsync(UnreliableOperation, 3, 0.5f);
                Debug.Log($"示例5：重试成功，结果 = {result}");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"示例5：重试失败，错误 = {ex.Message}");
            }
        }

        /// <summary>
        /// 示例6：协程等待
        /// </summary>
        private async Task ExampleWaitForCoroutine()
        {
            Debug.Log("示例6：开始协程等待测试...");

            // 创建一个协程
            var coroutine = ExampleCoroutine();

            // 异步等待协程完成
            await AsyncUtils.WaitForCoroutine(coroutine);

            Debug.Log("示例6：协程等待完成！");
        }

        /// <summary>
        /// 示例7：基于时间的等待
        /// </summary>
        private async Task ExampleTimeBasedWaiting()
        {
            Debug.Log("示例7：开始基于时间的等待测试...");

            // 等待指定秒数
            await AsyncUtils.WaitForSeconds(1.5f);
            Debug.Log("示例7：等待1.5秒完成");

            // 等待直到特定时间
            float targetTime = Time.time + 2f;
            await AsyncUtils.WaitUntilTime(targetTime);
            Debug.Log("示例7：等待到目标时间完成");
        }

        /// <summary>
        /// 长时间运行的操作示例
        /// </summary>
        private async Task<string> LongRunningOperation()
        {
            await AsyncUtils.Delay(5f); // 模拟长时间操作
            return "长时间操作完成";
        }

        /// <summary>
        /// 不可靠的操作示例（用于重试测试）
        /// </summary>
        private async Task<string> UnreliableOperation()
        {
            await AsyncUtils.Delay(0.1f);

            // 随机失败
            if (Random.Range(0f, 1f) < 0.7f)
            {
                throw new System.Exception("操作随机失败");
            }

            return "操作成功";
        }

        /// <summary>
        /// 示例协程
        /// </summary>
        private IEnumerator ExampleCoroutine()
        {
            Debug.Log("协程开始...");

            yield return new WaitForSeconds(1f);
            Debug.Log("协程等待1秒完成");

            yield return new WaitForSeconds(1f);
            Debug.Log("协程等待2秒完成");

            Debug.Log("协程结束");
        }

        /// <summary>
        /// 在Inspector中测试异步操作
        /// </summary>
        [ContextMenu("测试延迟")]
        public async void TestDelay()
        {
            Debug.Log("开始测试延迟...");
            await AsyncUtils.Delay(1f);
            Debug.Log("延迟测试完成！");
        }

        [ContextMenu("测试等待帧数")]
        public async void TestWaitForFrames()
        {
            Debug.Log("开始测试等待帧数...");
            await AsyncUtils.WaitForFrames(30);
            Debug.Log("等待帧数测试完成！");
        }

        [ContextMenu("测试条件等待")]
        public async void TestWaitUntil()
        {
            Debug.Log("开始测试条件等待（5秒内按空格键）...");
            bool result = await AsyncUtils.WaitUntil(() => Input.GetKeyDown(KeyCode.Space), 5f);
            Debug.Log($"条件等待测试完成！结果：{(result ? "成功" : "超时")}");
        }
    }
}
