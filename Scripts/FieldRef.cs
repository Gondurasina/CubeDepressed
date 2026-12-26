using System;
using UnityEngine;

[Serializable]
public struct FieldRef<T>
{
    public MonoBehaviour targetObject;
    public string fieldName;

    public T GetValue()
    {
        if (targetObject == null || string.IsNullOrEmpty(fieldName))
            return default;

        var type = targetObject.GetType();
        var field = type.GetField(fieldName,
            System.Reflection.BindingFlags.Public |
            System.Reflection.BindingFlags.NonPublic |
            System.Reflection.BindingFlags.Instance);

        var val = field?.GetValue(targetObject);
        return val is T result ? result : default;
    }
}