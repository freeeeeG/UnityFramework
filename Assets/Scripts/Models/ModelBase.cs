using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

/// <summary>
/// Model基类，提供单例、数据通知、持久化、Field管理等功能
/// 自动管理所有 ObservableField 字段的事件绑定和通知
/// </summary>
/// <typeparam name="T">具体的Model类型</typeparam>
public abstract class ModelBase<T>
    where T : ModelBase<T>, new()
{
    #region 单例模式

    private static T _instance;
    private static readonly object _lock = new object();

    public static T Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new T();
                        _instance.Initialize();
                    }
                }
            }
            return _instance;
        }
    }

    #endregion

    #region 生命周期

    /// <summary>
    /// 是否已初始化
    /// </summary>
    public bool IsInitialized { get; private set; }

    /// <summary>
    /// 初始化，子类重写此方法来实现自定义初始化逻辑
    /// </summary>
    public virtual void Initialize()
    {
        if (IsInitialized)
            return;
        LoadData();
        OnInitialize();
        IsInitialized = true;
        Debug.Log($"[Model] {typeof(T).Name} 初始化完成");
    }

    /// <summary>
    /// 子类重写此方法实现初始化逻辑
    /// </summary>
    protected virtual void OnInitialize() { }

    /// <summary>
    /// 清理资源
    /// </summary>
    public virtual void Dispose()
    {
        if (!IsInitialized)
            return;
        OnDispose();
        IsInitialized = false;
        Debug.Log($"[Model] {typeof(T).Name} 已清理");
    }

    /// <summary>
    /// 子类重写此方法实现清理逻辑
    /// </summary>
    protected virtual void OnDispose() { }

    /// <summary>
    /// 重置Model到初始状态
    /// </summary>
    public virtual void Reset()
    {
        OnReset();
    }

    /// <summary>
    /// 子类重写此方法实现重置逻辑
    /// </summary>
    protected virtual void OnReset() { }

    #endregion

    #region 数据持久化

    /// <summary>
    /// 数据存储键前缀
    /// </summary>
    protected virtual string SaveKeyPrefix => typeof(T).Name;

    /// <summary>
    /// 保存数据
    /// </summary>
    public virtual void SaveData()
    {
        try
        {
            string jsonData = SerializeData();
            PlayerPrefs.SetString(SaveKeyPrefix, jsonData);
            PlayerPrefs.Save();
            Debug.Log($"[Model] {typeof(T).Name} 数据已保存: {jsonData}");
            OnDataSaved();
        }
        catch (Exception e)
        {
            Debug.LogError($"[Model] {typeof(T).Name} 保存数据失败: {e.Message}");
        }
    }

    /// <summary>
    /// 加载数据
    /// </summary>
    public virtual void LoadData()
    {
        if (!HasSavedData())
        {
            return;
        }
        if (IsInitialized)
        {
            return;
        }
        try
        {
            if (PlayerPrefs.HasKey(SaveKeyPrefix))
            {
                string jsonData = PlayerPrefs.GetString(SaveKeyPrefix);
                DeserializeData(jsonData);

                OnDataLoaded();
                Debug.Log($"[Model] {typeof(T).Name} 数据已加载");
            }
            else
            {
                Debug.Log($"[Model] {typeof(T).Name} 没有保存的数据");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"[Model] {typeof(T).Name} 加载数据失败: {e.Message}");
        }
    }

    /// <summary>
    /// 删除保存的数据
    /// </summary>
    public virtual void DeleteSavedData()
    {
        if (PlayerPrefs.HasKey(SaveKeyPrefix))
        {
            PlayerPrefs.DeleteKey(SaveKeyPrefix);
            PlayerPrefs.Save();
            Debug.Log($"[Model] {typeof(T).Name} 已删除保存的数据");
        }
    }

    /// <summary>
    /// 检查是否有保存的数据
    /// </summary>
    public virtual bool HasSavedData()
    {
        return PlayerPrefs.HasKey(SaveKeyPrefix);
    }

    /// <summary>
    /// 序列化数据，子类可重写实现自定义序列化
    /// </summary>
    protected virtual string SerializeData()
    {
        return JsonUtility.ToJson(this);
    }

    /// <summary>
    /// 反序列化数据，子类可重写实现自定义反序列化
    /// </summary>
    protected virtual void DeserializeData(string jsonData)
    {
        Debug.Log($"[Model] {typeof(T).Name} 数据已反序列化: {jsonData}");
        JsonUtility.FromJsonOverwrite(jsonData, this);
    }

    /// <summary>
    /// 数据保存后的回调
    /// </summary>
    protected virtual void OnDataSaved() { }

    /// <summary>
    /// 数据加载后的回调
    /// </summary>
    protected virtual void OnDataLoaded() { }

    #endregion

    #region 数据验证

    /// <summary>
    /// 验证数据有效性
    /// </summary>
    public virtual bool ValidateData()
    {
        return OnValidateData();
    }

    /// <summary>
    /// 子类重写此方法实现数据验证逻辑
    /// </summary>
    protected virtual bool OnValidateData()
    {
        return true;
    }

    #endregion
}
