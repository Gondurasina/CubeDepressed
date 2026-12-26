using System;
using System.Collections.Generic;
using UnityEngine;
using static Unity.Burst.Intrinsics.X86.Avx;

[System.Serializable]
public class ReactiveProperty<T>
{
    private static readonly IComparer<T> Cmp = Comparer<T>.Default;
    private T _value;
    private readonly T _maxValue, _minValue;
    private Action<T> _onValueChanged;
    public event Action<T> OnValueChanged
    {
        add
        {
            _onValueChanged += value;
            value?.Invoke(_value);
        }
        remove
        {
            _onValueChanged -= value;
        }
    }

    public T Value
    {
        get => _value;
        set
        {
            if (Cmp.Compare(value, _maxValue) > 0)
                value = _maxValue;

            if (Cmp.Compare(value, _minValue) < 0)
                value = _minValue;

            if (EqualityComparer<T>.Default.Equals(_value, value))
                return;

            _value = value;
            _onValueChanged?.Invoke(_value);
        }
    }

    public ReactiveProperty(T defaultValue, T maxValue, T minValue)
    {
        _minValue = minValue;
        _maxValue = maxValue;
        _value = Cmp.Compare(defaultValue, maxValue) > 0 ? maxValue : defaultValue;
        _value = Cmp.Compare(defaultValue, minValue) < 0 ? minValue : defaultValue;
    }
}