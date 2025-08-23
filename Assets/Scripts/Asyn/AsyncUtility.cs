using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace UnityFramework.Asyn
{
    /// <summary>
    /// 异步调用工具类
    /// 提供常用的异步操作模式和工具方法
    /// </summary>
    public static class AsyncUtility
    {
        #region 延迟执行

        /// <summary>
        /// 延迟执行操作（基于帧数）
        /// </summary>
        /// <param name="delayFrames">延迟帧数</param>
        /// <param name="action">要执行的操作</param>
        /// <returns>协程</returns>
        public static Coroutine DelayFrames(int delayFrames, Action action)
        {
            if (action == null)
                return null;
            return CoroutineManager.Instance.StartCoroutine(
                DelayFramesCoroutine(delayFrames, action)
            );
        }

        /// <summary>
        /// 延迟执行操作（基于时间）
        /// </summary>
        /// <param name="delaySeconds">延迟秒数</param>
        /// <param name="action">要执行的操作</param>
        /// <returns>协程</returns>
        public static Coroutine DelaySeconds(float delaySeconds, Action action)
        {
            if (action == null)
                return null;
            return CoroutineManager.Instance.StartCoroutine(
                DelaySecondsCoroutine(delaySeconds, action)
            );
        }

        /// <summary>
        /// 延迟执行操作（基于时间，可取消）
        /// </summary>
        /// <param name="delaySeconds">延迟秒数</param>
        /// <param name="action">要执行的操作</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>协程</returns>
        public static Coroutine DelaySeconds(
            float delaySeconds,
            Action action,
            CancellationToken cancellationToken
        )
        {
            if (action == null)
                return null;
            return CoroutineManager.Instance.StartCoroutine(
                DelaySecondsCoroutine(delaySeconds, action, cancellationToken)
            );
        }

        #endregion

        #region 条件等待

        /// <summary>
        /// 等待直到条件满足
        /// </summary>
        /// <param name="condition">条件函数</param>
        /// <param name="action">条件满足后执行的操作</param>
        /// <returns>协程</returns>
        public static Coroutine WaitUntil(Func<bool> condition, Action action)
        {
            if (condition == null || action == null)
                return null;
            return CoroutineManager.Instance.StartCoroutine(WaitUntilCoroutine(condition, action));
        }

        /// <summary>
        /// 等待直到条件满足（带超时）
        /// </summary>
        /// <param name="condition">条件函数</param>
        /// <param name="timeoutSeconds">超时秒数</param>
        /// <param name="action">条件满足后执行的操作</param>
        /// <param name="timeoutAction">超时后执行的操作</param>
        /// <returns>协程</returns>
        public static Coroutine WaitUntil(
            Func<bool> condition,
            float timeoutSeconds,
            Action action,
            Action timeoutAction = null
        )
        {
            if (condition == null || action == null)
                return null;
            return CoroutineManager.Instance.StartCoroutine(
                WaitUntilCoroutine(condition, timeoutSeconds, action, timeoutAction)
            );
        }

        #endregion

        #region 异步任务包装

        /// <summary>
        /// 将Task包装为协程
        /// </summary>
        /// <param name="task">异步任务</param>
        /// <param name="onComplete">完成回调</param>
        /// <param name="onError">错误回调</param>
        /// <returns>协程</returns>
        public static Coroutine FromTask(
            Task task,
            Action onComplete = null,
            Action<Exception> onError = null
        )
        {
            if (task == null)
                return null;
            return CoroutineManager.Instance.StartCoroutine(
                FromTaskCoroutine(task, onComplete, onError)
            );
        }

        /// <summary>
        /// 将Task<T>包装为协程
        /// </summary>
        /// <typeparam name="T">结果类型</typeparam>
        /// <param name="task">异步任务</param>
        /// <param name="onComplete">完成回调</param>
        /// <param name="onError">错误回调</param>
        /// <returns>协程</returns>
        public static Coroutine FromTask<T>(
            Task<T> task,
            Action<T> onComplete = null,
            Action<Exception> onError = null
        )
        {
            if (task == null)
                return null;
            return CoroutineManager.Instance.StartCoroutine(
                FromTaskCoroutine(task, onComplete, onError)
            );
        }

        #endregion

        #region 批量操作

        /// <summary>
        /// 批量执行异步操作（限制并发数）
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="items">数据项</param>
        /// <param name="processor">处理函数</param>
        /// <param name="maxConcurrency">最大并发数</param>
        /// <param name="onComplete">完成回调</param>
        /// <param name="onProgress">进度回调</param>
        /// <returns>协程</returns>
        public static Coroutine ProcessBatch<T>(
            IEnumerable<T> items,
            Func<T, Task> processor,
            int maxConcurrency,
            Action onComplete = null,
            Action<float> onProgress = null
        )
        {
            if (items == null || processor == null)
                return null;
            return CoroutineManager.Instance.StartCoroutine(
                ProcessBatchCoroutine(items, processor, maxConcurrency, onComplete, onProgress)
            );
        }

        #endregion

        #region 私有协程方法

        private static IEnumerator DelayFramesCoroutine(int delayFrames, Action action)
        {
            for (int i = 0; i < delayFrames; i++)
            {
                yield return null;
            }
            action?.Invoke();
        }

        private static IEnumerator DelaySecondsCoroutine(float delaySeconds, Action action)
        {
            yield return new WaitForSeconds(delaySeconds);
            action?.Invoke();
        }

        private static IEnumerator DelaySecondsCoroutine(
            float delaySeconds,
            Action action,
            CancellationToken cancellationToken
        )
        {
            float elapsed = 0f;
            while (elapsed < delaySeconds)
            {
                if (cancellationToken.IsCancellationRequested)
                    yield break;

                elapsed += Time.deltaTime;
                yield return null;
            }
            action?.Invoke();
        }

        private static IEnumerator WaitUntilCoroutine(Func<bool> condition, Action action)
        {
            yield return new WaitUntil(condition);
            action?.Invoke();
        }

        private static IEnumerator WaitUntilCoroutine(
            Func<bool> condition,
            float timeoutSeconds,
            Action action,
            Action timeoutAction
        )
        {
            float elapsed = 0f;
            while (elapsed < timeoutSeconds)
            {
                if (condition())
                {
                    action?.Invoke();
                    yield break;
                }
                elapsed += Time.deltaTime;
                yield return null;
            }
            timeoutAction?.Invoke();
        }

        private static IEnumerator FromTaskCoroutine(
            Task task,
            Action onComplete,
            Action<Exception> onError
        )
        {
            while (!task.IsCompleted)
            {
                yield return null;
            }

            if (task.IsFaulted)
            {
                onError?.Invoke(task.Exception);
            }
            else
            {
                onComplete?.Invoke();
            }
        }

        private static IEnumerator FromTaskCoroutine<T>(
            Task<T> task,
            Action<T> onComplete,
            Action<Exception> onError
        )
        {
            while (!task.IsCompleted)
            {
                yield return null;
            }

            if (task.IsFaulted)
            {
                onError?.Invoke(task.Exception);
            }
            else
            {
                onComplete?.Invoke(task.Result);
            }
        }

        private static IEnumerator ProcessBatchCoroutine<T>(
            IEnumerable<T> items,
            Func<T, Task> processor,
            int maxConcurrency,
            Action onComplete,
            Action<float> onProgress
        )
        {
            var itemList = new List<T>(items);
            var runningTasks = new List<Task>();
            int completedCount = 0;
            int totalCount = itemList.Count;

            for (int i = 0; i < itemList.Count; i++)
            {
                // 等待有空闲槽位
                while (runningTasks.Count >= maxConcurrency)
                {
                    // 清理已完成的任务
                    runningTasks.RemoveAll(task => task.IsCompleted);
                    yield return null;
                }

                // 启动新任务
                var task = processor(itemList[i]);
                runningTasks.Add(task);

                // 启动任务完成监听
                CoroutineManager.Instance.StartCoroutine(
                    MonitorTaskCoroutine(
                        task,
                        () =>
                        {
                            completedCount++;
                            onProgress?.Invoke((float)completedCount / totalCount);
                        }
                    )
                );
            }

            // 等待所有任务完成
            while (runningTasks.Count > 0)
            {
                runningTasks.RemoveAll(task => task.IsCompleted);
                yield return null;
            }

            onComplete?.Invoke();
        }

        private static IEnumerator MonitorTaskCoroutine(Task task, Action onComplete)
        {
            yield return FromTask(task, onComplete);
        }

        #endregion
    }

    /// <summary>
    /// 取消令牌
    /// </summary>
    public class CancellationToken
    {
        private bool _isCancellationRequested;

        public bool IsCancellationRequested => _isCancellationRequested;

        public void Cancel()
        {
            _isCancellationRequested = true;
        }

        public void Reset()
        {
            _isCancellationRequested = false;
        }
    }

    /// <summary>
    /// 协程管理器
    /// 负责管理所有协程的生命周期
    /// </summary>
    public class CoroutineManager : MonoBehaviour
    {
        private static CoroutineManager _instance;
        public static CoroutineManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    var go = new GameObject("CoroutineManager");
                    _instance = go.AddComponent<CoroutineManager>();
                    DontDestroyOnLoad(go);
                }
                return _instance;
            }
        }

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else if (_instance != this)
            {
                Destroy(gameObject);
            }
        }
    }
}
