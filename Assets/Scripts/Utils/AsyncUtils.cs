using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

namespace UnityFramework.Utils
{
    /// <summary>
    /// 异步工具类，提供常用的异步操作辅助方法
    /// </summary>
    public static class AsyncUtils
    {
        /// <summary>
        /// 延迟指定的秒数
        /// </summary>
        /// <param name="seconds">延迟秒数</param>
        /// <returns>异步任务</returns>
        public static async Task Delay(float seconds)
        {
            // 使用协程实现延迟，确保在主线程上执行，避免线程冲突
            await WaitForCoroutine(DelayCoroutine(seconds));
        }

        /// <summary>
        /// 延迟协程
        /// </summary>
        private static IEnumerator DelayCoroutine(float seconds)
        {
            yield return new WaitForSeconds(seconds);
        }

        /// <summary>
        /// 使用Task.Delay的延迟（注意：可能在线程池线程上执行）
        /// </summary>
        /// <param name="seconds">延迟秒数</param>
        /// <returns>异步任务</returns>
        public static async Task DelayWithTask(float seconds)
        {
            // 警告：此方法可能在线程池线程上执行，后续Unity API调用需要确保在主线程
            await Task.Delay((int)(seconds * 1000));
        }

        /// <summary>
        /// 高性能延迟（使用固定更新，避免渲染延迟）
        /// </summary>
        /// <param name="seconds">延迟秒数</param>
        /// <returns>异步任务</returns>
        public static async Task DelayOptimized(float seconds)
        {
            // 使用固定更新来避免渲染延迟
            await WaitForCoroutine(DelayFixedCoroutine(seconds));
        }

        /// <summary>
        /// 使用固定更新的延迟协程
        /// </summary>
        private static IEnumerator DelayFixedCoroutine(float seconds)
        {
            float startTime = Time.time;
            while (Time.time - startTime < seconds)
            {
                yield return new WaitForFixedUpdate();
            }
        }

        /// <summary>
        /// 等待下一帧
        /// </summary>
        /// <returns>异步任务</returns>
        public static async Task WaitForNextFrame()
        {
            // 使用自定义的帧等待，避免Task.Yield()的SynchronizationContext调度问题
            await WaitForEndOfFrame();
        }

        /// <summary>
        /// 等待到帧结束（更精确的帧等待）
        /// </summary>
        /// <returns>异步任务</returns>
        public static async Task WaitForEndOfFrame()
        {
            // 使用协程运行器来确保正确的帧同步
            await WaitForCoroutine(EndOfFrameCoroutine());
        }

        /// <summary>
        /// 帧结束协程
        /// </summary>
        private static IEnumerator EndOfFrameCoroutine()
        {
            yield return new WaitForEndOfFrame();
        }

        /// <summary>
        /// 等待到固定更新（避免渲染延迟）
        /// </summary>
        /// <returns>异步任务</returns>
        public static async Task WaitForFixedUpdate()
        {
            await WaitForCoroutine(FixedUpdateCoroutine());
        }

        /// <summary>
        /// 固定更新协程
        /// </summary>
        private static IEnumerator FixedUpdateCoroutine()
        {
            yield return new WaitForFixedUpdate();
        }

        /// <summary>
        /// 高性能帧等待（推荐用于游戏逻辑）
        /// </summary>
        /// <returns>异步任务</returns>
        public static async Task WaitForNextFrameOptimized()
        {
            // 使用固定更新来避免渲染延迟，同时保持帧同步
            await WaitForFixedUpdate();
        }

        /// <summary>
        /// 等待指定的帧数
        /// </summary>
        /// <param name="frameCount">等待的帧数</param>
        /// <returns>异步任务</returns>
        public static async Task WaitForFrames(int frameCount)
        {
            // 使用协程来批量等待帧数，避免多次异步调用
            await WaitForCoroutine(WaitForFramesCoroutine(frameCount));
        }

        /// <summary>
        /// 等待指定帧数的协程
        /// </summary>
        private static IEnumerator WaitForFramesCoroutine(int frameCount)
        {
            for (int i = 0; i < frameCount; i++)
            {
                yield return new WaitForEndOfFrame();
            }
        }

        /// <summary>
        /// 高性能等待指定帧数（推荐用于游戏逻辑）
        /// </summary>
        /// <param name="frameCount">等待的帧数</param>
        /// <returns>异步任务</returns>
        public static async Task WaitForFramesOptimized(int frameCount)
        {
            // 使用固定更新来避免渲染延迟
            await WaitForCoroutine(WaitForFramesFixedCoroutine(frameCount));
        }

        /// <summary>
        /// 使用固定更新的帧数等待协程
        /// </summary>
        private static IEnumerator WaitForFramesFixedCoroutine(int frameCount)
        {
            for (int i = 0; i < frameCount; i++)
            {
                yield return new WaitForFixedUpdate();
            }
        }

        /// <summary>
        /// 等待直到条件满足
        /// </summary>
        /// <param name="condition">条件函数</param>
        /// <param name="timeoutSeconds">超时时间（秒），-1表示无超时</param>
        /// <returns>是否成功等待</returns>
        public static async Task<bool> WaitUntil(Func<bool> condition, float timeoutSeconds = -1f)
        {
            // 使用协程来避免多次异步调用，提高性能
            bool result = false;
            await WaitForCoroutine(
                WaitUntilCoroutine(condition, timeoutSeconds, (success) => result = success)
            );
            return result;
        }

        /// <summary>
        /// 等待直到条件满足的协程
        /// </summary>
        private static IEnumerator WaitUntilCoroutine(
            Func<bool> condition,
            float timeoutSeconds,
            Action<bool> onComplete
        )
        {
            float startTime = Time.time;

            while (!condition())
            {
                if (timeoutSeconds > 0 && Time.time - startTime > timeoutSeconds)
                {
                    onComplete?.Invoke(false); // 超时
                    yield break;
                }

                yield return new WaitForEndOfFrame();
            }

            onComplete?.Invoke(true); // 成功
        }

        /// <summary>
        /// 高性能等待直到条件满足（推荐用于游戏逻辑）
        /// </summary>
        /// <param name="condition">条件函数</param>
        /// <param name="timeoutSeconds">超时时间（秒），-1表示无超时</param>
        /// <returns>是否成功等待</returns>
        public static async Task<bool> WaitUntilOptimized(
            Func<bool> condition,
            float timeoutSeconds = -1f
        )
        {
            // 使用固定更新来避免渲染延迟
            bool result = false;
            await WaitForCoroutine(
                WaitUntilFixedCoroutine(condition, timeoutSeconds, (success) => result = success)
            );
            return result;
        }

        /// <summary>
        /// 使用固定更新的条件等待协程
        /// </summary>
        private static IEnumerator WaitUntilFixedCoroutine(
            Func<bool> condition,
            float timeoutSeconds,
            Action<bool> onComplete
        )
        {
            float startTime = Time.time;

            while (!condition())
            {
                if (timeoutSeconds > 0 && Time.time - startTime > timeoutSeconds)
                {
                    onComplete?.Invoke(false); // 超时
                    yield break;
                }

                yield return new WaitForFixedUpdate();
            }

            onComplete?.Invoke(true); // 成功
        }

        /// <summary>
        /// 等待直到条件满足（带取消令牌）
        /// </summary>
        /// <param name="condition">条件函数</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>是否成功等待</returns>
        public static async Task<bool> WaitUntil(
            Func<bool> condition,
            System.Threading.CancellationToken cancellationToken
        )
        {
            while (!condition())
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    return false;
                }

                await WaitForNextFrame();
            }

            return true;
        }

        /// <summary>
        /// 带超时的异步操作
        /// </summary>
        /// <typeparam name="T">返回类型</typeparam>
        /// <param name="task">要执行的异步任务</param>
        /// <param name="timeoutSeconds">超时时间（秒）</param>
        /// <param name="defaultValue">超时时的默认值</param>
        /// <returns>任务结果或默认值</returns>
        public static async Task<T> WithTimeout<T>(
            Task<T> task,
            float timeoutSeconds,
            T defaultValue = default
        )
        {
            var timeoutTask = Task.Delay((int)(timeoutSeconds * 1000));
            var completedTask = await Task.WhenAny(task, timeoutTask);

            if (completedTask == task)
            {
                return await task;
            }

            return defaultValue;
        }

        /// <summary>
        /// 重试异步操作
        /// </summary>
        /// <typeparam name="T">返回类型</typeparam>
        /// <param name="operation">异步操作</param>
        /// <param name="maxRetries">最大重试次数</param>
        /// <param name="delaySeconds">重试间隔（秒）</param>
        /// <returns>操作结果</returns>
        public static async Task<T> RetryAsync<T>(
            Func<Task<T>> operation,
            int maxRetries = 3,
            float delaySeconds = 1f
        )
        {
            Exception lastException = null;

            for (int i = 0; i <= maxRetries; i++)
            {
                try
                {
                    return await operation();
                }
                catch (Exception ex)
                {
                    lastException = ex;

                    if (i < maxRetries)
                    {
                        await Delay(delaySeconds);
                    }
                }
            }

            throw lastException ?? new Exception("重试操作失败");
        }

        /// <summary>
        /// 异步等待协程完成
        /// </summary>
        /// <param name="coroutine">要等待的协程</param>
        /// <returns>异步任务</returns>
        public static async Task WaitForCoroutine(IEnumerator coroutine)
        {
            bool isCompleted = false;

            void CompleteCoroutine()
            {
                isCompleted = true;
            }

            // 启动协程并等待完成
            CoroutineRunner.Instance.StartCoroutine(RunCoroutine(coroutine, CompleteCoroutine));

            await WaitUntil(() => isCompleted);
        }

        /// <summary>
        /// 异步等待协程完成（带超时）
        /// </summary>
        /// <param name="coroutine">要等待的协程</param>
        /// <param name="timeoutSeconds">超时时间（秒）</param>
        /// <returns>是否成功完成</returns>
        public static async Task<bool> WaitForCoroutine(IEnumerator coroutine, float timeoutSeconds)
        {
            bool isCompleted = false;

            void CompleteCoroutine()
            {
                isCompleted = true;
            }

            // 启动协程并等待完成
            CoroutineRunner.Instance.StartCoroutine(RunCoroutine(coroutine, CompleteCoroutine));

            return await WaitUntil(() => isCompleted, timeoutSeconds);
        }

        /// <summary>
        /// 运行协程的辅助方法
        /// </summary>
        private static IEnumerator RunCoroutine(IEnumerator coroutine, Action onComplete)
        {
            yield return coroutine;
            onComplete?.Invoke();
        }

        /// <summary>
        /// 异步等待指定的秒数（使用Time.time）
        /// </summary>
        /// <param name="seconds">等待秒数</param>
        /// <returns>异步任务</returns>
        public static async Task WaitForSeconds(float seconds)
        {
            float startTime = Time.time;
            await WaitUntil(() => Time.time - startTime >= seconds);
        }

        /// <summary>
        /// 异步等待直到时间到达
        /// </summary>
        /// <param name="targetTime">目标时间</param>
        /// <returns>异步任务</returns>
        public static async Task WaitUntilTime(float targetTime)
        {
            await WaitUntil(() => Time.time >= targetTime);
        }

        /// <summary>
        /// 异步等待直到时间到达（带取消令牌）
        /// </summary>
        /// <param name="targetTime">目标时间</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>异步任务</returns>
        public static async Task WaitUntilTime(
            float targetTime,
            System.Threading.CancellationToken cancellationToken
        )
        {
            await WaitUntil(() => Time.time >= targetTime, cancellationToken);
        }
    }

    /// <summary>
    /// 协程运行器单例类
    /// </summary>
    public class CoroutineRunner : MonoBehaviour
    {
        private static CoroutineRunner _instance;

        public static CoroutineRunner Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject go = new GameObject("CoroutineRunner");
                    _instance = go.AddComponent<CoroutineRunner>();
                    DontDestroyOnLoad(go);
                }
                return _instance;
            }
        }
    }
}
