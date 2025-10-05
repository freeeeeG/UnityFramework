using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 可观察的字段，当值变化时自动触发通知事件
/// </summary>
/// <typeparam name="T">字段值类型</typeparam>
[Serializable]
public class ObservableField<T>
{
    #region 字段和属性

    [SerializeField]
    private T _value;

    /// <summary>
    /// 当前值
    /// </summary>
    public T Value
    {
        get => _value;
        set => SetValue(value, true);
    }

    /// <summary>
    /// 值变更事件（包含旧值和新值）
    /// </summary>
    public event Action<T, T> OnValueChanged;

    /// <summary>
    /// 简单的值变更事件（只包含新值）
    /// </summary>
    public event Action<T> OnValueChangedSimple;

    /// <summary>
    /// 是否在设置相同值时也触发事件（默认false）
    /// </summary>
    public bool TriggerOnSameValue { get; set; } = false;

    #endregion

    #region 构造函数

    public ObservableField()
    {
        _value = default(T);
    }

    public ObservableField(T initialValue)
    {
        _value = initialValue;
    }

    #endregion

    #region 核心方法

    /// <summary>
    /// 设置值
    /// </summary>
    /// <param name="newValue">新值</param>
    /// <param name="notifyChange">是否触发通知（默认true）</param>
    /// <returns>值是否发生了变化</returns>
    public bool SetValue(T newValue, bool notifyChange = true)
    {
        T oldValue = _value;
        bool valueChanged = !EqualityComparer<T>.Default.Equals(_value, newValue);

        if (valueChanged || TriggerOnSameValue)
        {
            _value = newValue;

            if (notifyChange)
            {
                OnValueChanged?.Invoke(oldValue, newValue);
                OnValueChangedSimple?.Invoke(newValue);
            }

            return valueChanged;
        }

        return false;
    }

    /// <summary>
    /// 设置值但不触发通知
    /// </summary>
    public void SetValueWithoutNotify(T newValue)
    {
        _value = newValue;
    }

    /// <summary>
    /// 强制触发值变更事件（即使值没有改变）
    /// </summary>
    public void NotifyValueChanged()
    {
        OnValueChanged?.Invoke(_value, _value);
        OnValueChangedSimple?.Invoke(_value);
    }

    public void AddChangeListener(Action<T, T> onChange, bool trigger = true)
    {
        OnValueChanged += onChange;
        if (trigger)
        {
            onChange?.Invoke(_value, _value);
        }
    }

    public void AddChangeListener(Action<T> onChange, bool trigger = true)
    {
        OnValueChangedSimple += onChange;
        if (trigger)
        {
            onChange?.Invoke(_value);
        }
    }

    public void RemoveChangeListener(Action<T, T> onChange)
    {
        OnValueChanged -= onChange;
    }

    public void RemoveChangeListener(Action<T> onChange)
    {
        OnValueChangedSimple -= onChange;
    }

    #endregion

    #region 运算符重载

    /// <summary>
    /// 隐式转换为T类型
    /// </summary>
    public static implicit operator T(ObservableField<T> field)
    {
        return field != null ? field.Value : default(T);
    }

    /// <summary>
    /// 从T类型隐式创建ObservableField
    /// </summary>
    public static implicit operator ObservableField<T>(T value)
    {
        return new ObservableField<T>(value);
    }

    #endregion

    #region 辅助方法

    public override string ToString()
    {
        return _value != null ? _value.ToString() : "null";
    }

    public override bool Equals(object obj)
    {
        if (obj is ObservableField<T> field)
        {
            return EqualityComparer<T>.Default.Equals(_value, field._value);
        }
        if (obj is T value)
        {
            return EqualityComparer<T>.Default.Equals(_value, value);
        }
        return false;
    }

    public override int GetHashCode()
    {
        return _value != null ? _value.GetHashCode() : 0;
    }

    #endregion
}

#region 常用类型别名（可选）

/// <summary>
/// 整数类型的可观察字段
/// </summary>
[Serializable]
public class ObservableInt : ObservableField<int>
{
    public ObservableInt()
        : base() { }

    public ObservableInt(int initialValue)
        : base(initialValue) { }

    /// <summary>
    /// 增加值
    /// </summary>
    public void Add(int amount)
    {
        Value += amount;
    }

    /// <summary>
    /// 减少值
    /// </summary>
    public void Subtract(int amount)
    {
        Value -= amount;
    }

    /// <summary>
    /// 限制在指定范围内
    /// </summary>
    public void Clamp(int min, int max)
    {
        Value = Mathf.Clamp(Value, min, max);
    }
}

/// <summary>
/// 浮点数类型的可观察字段
/// </summary>
[Serializable]
public class ObservableFloat : ObservableField<float>
{
    public ObservableFloat()
        : base() { }

    public ObservableFloat(float initialValue)
        : base(initialValue) { }

    /// <summary>
    /// 增加值
    /// </summary>
    public void Add(float amount)
    {
        Value += amount;
    }

    /// <summary>
    /// 减少值
    /// </summary>
    public void Subtract(float amount)
    {
        Value -= amount;
    }

    /// <summary>
    /// 限制在指定范围内
    /// </summary>
    public void Clamp(float min, float max)
    {
        Value = Mathf.Clamp(Value, min, max);
    }

    /// <summary>
    /// 限制在0-1之间
    /// </summary>
    public void Clamp01()
    {
        Value = Mathf.Clamp01(Value);
    }
}

/// <summary>
/// 字符串类型的可观察字段
/// </summary>
[Serializable]
public class ObservableString : ObservableField<string>
{
    public ObservableString()
        : base() { }

    public ObservableString(string initialValue)
        : base(initialValue) { }

    /// <summary>
    /// 是否为空或null
    /// </summary>
    public bool IsNullOrEmpty => string.IsNullOrEmpty(Value);

    /// <summary>
    /// 字符串长度
    /// </summary>
    public int Length => Value?.Length ?? 0;
}

/// <summary>
/// 布尔类型的可观察字段
/// </summary>
[Serializable]
public class ObservableBool : ObservableField<bool>
{
    public ObservableBool()
        : base() { }

    public ObservableBool(bool initialValue)
        : base(initialValue) { }

    /// <summary>
    /// 切换布尔值
    /// </summary>
    public void Toggle()
    {
        Value = !Value;
    }
}

#endregion
