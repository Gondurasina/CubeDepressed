using System;
using UnityEngine;

[AttributeUsage(AttributeTargets.Field)]
public class ComponentFieldSelectorAttribute : PropertyAttribute
{
    public Type TargetType { get; }

    public ComponentFieldSelectorAttribute(Type targetType)
    {
        TargetType = targetType;
    }
}