# UnityFramework 异步工具类

这个异步工具类提供了Unity开发中常用的异步操作辅助方法，让异步编程更加简单和高效。

## 主要功能

### 1. 基本等待操作
- **Delay(float seconds)**: 延迟指定的秒数（使用协程实现，确保主线程执行）
- **DelayOptimized(float seconds)**: 高性能延迟（使用固定更新，避免渲染延迟）
- **DelayWithTask(float seconds)**: 使用Task.Delay的延迟（⚠️ 可能在线程池线程上执行）
- **WaitForNextFrame()**: 等待下一帧（使用协程实现，避免SynchronizationContext问题）
- **WaitForNextFrameOptimized()**: 高性能帧等待（推荐用于游戏逻辑）
- **WaitForFrames(int frameCount)**: 等待指定的帧数
- **WaitForFramesOptimized(int frameCount)**: 高性能帧数等待（避免渲染延迟）
- **WaitForSeconds(float seconds)**: 使用Time.time等待指定秒数
- **WaitForFixedUpdate()**: 等待到固定更新（避免渲染延迟）

### 2. 条件等待
- **WaitUntil(Func<bool> condition, float timeoutSeconds = -1f)**: 等待直到条件满足，支持超时（使用协程实现）
- **WaitUntilOptimized(Func<bool> condition, float timeoutSeconds = -1f)**: 高性能条件等待（避免渲染延迟）
- **WaitUntil(Func<bool> condition, CancellationToken cancellationToken)**: 带取消令牌的条件等待
- **WaitUntilTime(float targetTime)**: 等待直到特定时间到达

### 3. 高级异步操作
- **WithTimeout<T>(Task<T> task, float timeoutSeconds, T defaultValue)**: 为异步操作添加超时机制
- **RetryAsync<T>(Func<Task<T>> operation, int maxRetries, float delaySeconds)**: 自动重试失败的异步操作

### 4. 协程集成
- **WaitForCoroutine(IEnumerator coroutine)**: 异步等待协程完成
- **WaitForCoroutine(IEnumerator coroutine, float timeoutSeconds)**: 带超时的协程等待

## 使用方法

### 基本用法

```csharp
using UnityFramework.Utils;

public class Example : MonoBehaviour
{
    private async void Start()
    {
        // 延迟2秒
        await AsyncUtils.Delay(2f);
        Debug.Log("延迟完成！");
        
        // 等待30帧
        await AsyncUtils.WaitForFrames(30);
        Debug.Log("等待帧数完成！");
    }
}
```

### 条件等待

```csharp
// 等待直到按下空格键，最多等待5秒
bool pressed = await AsyncUtils.WaitUntil(() => Input.GetKeyDown(KeyCode.Space), 5f);
if (pressed)
{
    Debug.Log("按下了空格键！");
}
else
{
    Debug.Log("等待超时");
}
```

### 超时操作

```csharp
// 为长时间操作添加超时
var longTask = SomeLongRunningOperation();
string result = await AsyncUtils.WithTimeout(longTask, 3f, "超时默认值");
```

### 重试操作

```csharp
// 自动重试失败的操作
try
{
    string result = await AsyncUtils.RetryAsync(UnreliableOperation, 3, 1f);
    Debug.Log($"操作成功：{result}");
}
catch (Exception ex)
{
    Debug.LogError($"重试失败：{ex.Message}");
}
```

### 协程等待

```csharp
// 异步等待协程完成
var coroutine = SomeCoroutine();
await AsyncUtils.WaitForCoroutine(coroutine);
Debug.Log("协程完成！");
```

## 实际应用场景

### 1. 游戏流程控制
```csharp
public async Task GameStartSequence()
{
    // 显示开始动画
    await AsyncUtils.Delay(1f);
    
    // 等待玩家准备就绪
    bool ready = await AsyncUtils.WaitUntil(() => playerIsReady, 10f);
    
    if (ready)
    {
        StartGame();
    }
}
```

### 2. 网络请求处理
```csharp
public async Task<string> FetchDataWithRetry()
{
    return await AsyncUtils.RetryAsync(async () =>
    {
        var response = await httpClient.GetAsync(url);
        return await response.Content.ReadAsStringAsync();
    }, 3, 2f);
}
```

### 3. UI动画序列
```csharp
public async Task PlayUIAnimationSequence()
{
    // 淡入
    await FadeIn();
    
    // 等待用户交互
    bool clicked = await AsyncUtils.WaitUntil(() => Input.GetMouseButtonDown(0), 5f);
    
    if (clicked)
    {
        // 淡出
        await FadeOut();
    }
}
```

## 注意事项

1. **性能考虑**: 
   - 避免使用`Task.Yield()`，因为它会导致SynchronizationContext调度问题
   - 推荐使用`WaitForNextFrameOptimized()`和`WaitForFramesOptimized()`等高性能方法
   - 所有等待操作都使用协程实现，避免渲染和输入延迟
2. **线程安全**: 
   - **推荐使用协程实现的延迟方法**（如`Delay()`、`DelayOptimized()`），确保在主线程上执行
   - **谨慎使用`DelayWithTask()`**，因为它可能在线程池线程上执行，后续Unity API调用需要确保在主线程
   - 如果必须使用`Task.Delay()`，请确保后续代码在主线程上执行
3. **超时处理**: 建议为长时间等待的操作设置合理的超时时间
4. **取消令牌**: 对于可能长时间运行的操作，使用取消令牌来支持取消操作
5. **协程集成**: 协程等待功能需要场景中存在`CoroutineRunner`实例
6. **性能优化**: 使用`WaitForFixedUpdate`来避免渲染延迟，使用`WaitForEndOfFrame`来保持帧同步

## 依赖要求

- Unity 2019.4 或更高版本
- .NET 4.x 或更高版本（支持async/await）

## 示例代码

查看 `AsyncUtilsExamples.cs` 文件获取完整的使用示例，包括：
- 所有方法的实际使用演示
- Inspector中的测试方法
- 常见场景的完整实现

## 扩展建议

可以根据项目需求扩展以下功能：
- 异步资源加载
- 网络请求队列管理
- 动画状态机集成
- 事件驱动的异步流程
