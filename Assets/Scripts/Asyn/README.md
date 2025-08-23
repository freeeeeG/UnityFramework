# 异步调用工具 (AsyncUtility)

这是一个专为Unity设计的异步调用工具，提供了简单易用的异步操作模式，帮助开发者更好地管理游戏中的异步任务。

## 主要特性

### 1. 延迟执行
- **基于帧数的延迟**: `DelayFrames()` - 延迟指定帧数后执行
- **基于时间的延迟**: `DelaySeconds()` - 延迟指定秒数后执行
- **可取消的延迟**: 支持使用CancellationToken取消延迟执行

### 2. 条件等待
- **等待条件满足**: `WaitUntil()` - 等待指定条件为真时执行
- **带超时的等待**: 可以设置超时时间，超时后执行回调

### 3. 异步任务包装
- **Task包装**: `FromTask()` - 将.NET的Task包装为Unity协程
- **错误处理**: 支持成功和失败的回调处理
- **泛型支持**: 支持带返回值的Task<T>

### 4. 批量操作
- **并发控制**: `ProcessBatch()` - 批量处理数据，可控制最大并发数
- **进度回调**: 实时获取处理进度
- **完成通知**: 所有任务完成后执行回调

## 快速开始

### 基本用法

```csharp
using UnityFramework.Asyn;

// 延迟2秒后执行
AsyncUtility.DelaySeconds(2f, () => {
    Debug.Log("延迟执行完成！");
});

// 等待条件满足
AsyncUtility.WaitUntil(() => Input.GetKeyDown(KeyCode.Space), () => {
    Debug.Log("按下了空格键！");
});

// 包装异步任务
var task = SomeAsyncOperation();
AsyncUtility.FromTask(task, 
    () => Debug.Log("任务完成"),
    (ex) => Debug.LogError($"任务失败: {ex.Message}")
);
```

### 高级用法

```csharp
// 可取消的延迟
var token = new CancellationToken();
var coroutine = AsyncUtility.DelaySeconds(5f, () => {
    Debug.Log("这个不会执行");
}, token);

// 3秒后取消
AsyncUtility.DelaySeconds(3f, () => token.Cancel());

// 批量处理
var items = new List<int> { 1, 2, 3, 4, 5 };
AsyncUtility.ProcessBatch(items, ProcessItem, 2, 
    () => Debug.Log("全部完成"),
    (progress) => Debug.Log($"进度: {progress:P0}")
);
```

## API 参考

### AsyncUtility 静态方法

#### 延迟执行
```csharp
// 延迟指定帧数
public static Coroutine DelayFrames(int delayFrames, Action action)

// 延迟指定秒数
public static Coroutine DelaySeconds(float delaySeconds, Action action)

// 可取消的延迟
public static Coroutine DelaySeconds(float delaySeconds, Action action, CancellationToken cancellationToken)
```

#### 条件等待
```csharp
// 等待条件满足
public static Coroutine WaitUntil(Func<bool> condition, Action action)

// 带超时的等待
public static Coroutine WaitUntil(Func<bool> condition, float timeoutSeconds, Action action, Action timeoutAction = null)
```

#### 异步任务包装
```csharp
// 包装Task
public static Coroutine FromTask(Task task, Action onComplete = null, Action<Exception> onError = null)

// 包装Task<T>
public static Coroutine FromTask<T>(Task<T> task, Action<T> onComplete = null, Action<Exception> onError = null)
```

#### 批量操作
```csharp
// 批量处理
public static Coroutine ProcessBatch<T>(IEnumerable<T> items, Func<T, Task> processor, int maxConcurrency, 
    Action onComplete = null, Action<float> onProgress = null)
```

### CancellationToken 类

```csharp
public class CancellationToken
{
    public bool IsCancellationRequested { get; }
    public void Cancel();
    public void Reset();
}
```

### CoroutineManager 类

```csharp
public class CoroutineManager : MonoBehaviour
{
    public static CoroutineManager Instance { get; }
    
    // 启动协程
    public Coroutine StartCoroutine(IEnumerator routine);
    
    // 停止协程
    public void StopCoroutine(Coroutine routine);
}
```

## 使用场景

### 1. 游戏逻辑延迟
```csharp
// 玩家死亡后延迟重生
AsyncUtility.DelaySeconds(3f, () => {
    RespawnPlayer();
});
```

### 2. 等待用户输入
```csharp
// 等待玩家确认
AsyncUtility.WaitUntil(() => Input.GetKeyDown(KeyCode.Return), () => {
    StartGame();
});
```

### 3. 网络请求处理
```csharp
// 处理网络请求
var requestTask = SendNetworkRequest();
AsyncUtility.FromTask(requestTask,
    (response) => HandleResponse(response),
    (error) => HandleError(error)
);
```

### 4. 资源批量加载
```csharp
// 批量加载资源
var resourceList = GetResourceList();
AsyncUtility.ProcessBatch(resourceList, LoadResource, 3,
    () => OnAllResourcesLoaded(),
    (progress) => UpdateLoadingProgress(progress)
);
```

## 最佳实践

1. **合理使用并发数**: 批量操作时根据系统性能设置合适的并发数
2. **及时取消**: 对于可能被中断的操作，使用CancellationToken
3. **错误处理**: 始终提供错误回调来处理异常情况
4. **进度反馈**: 长时间操作提供进度回调改善用户体验
5. **资源管理**: 及时停止不需要的协程避免内存泄漏

## 注意事项

- 所有方法都返回Coroutine，可以用于后续的停止操作
- CancellationToken是自定义实现，不是.NET的CancellationToken
- CoroutineManager会自动创建单例，无需手动管理
- 在场景切换时协程会自动清理

## 示例项目

查看 `AsyncUtilityExample.cs` 文件获取完整的使用示例，包括：
- 各种API的使用方法
- 实际场景的应用
- 错误处理的最佳实践
- 链式异步操作的演示
