using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(ComponentFieldSelectorAttribute))]
public class ComponentFieldSelectorDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        var selectorAttr = (ComponentFieldSelectorAttribute)attribute;
        Type targetFieldType = selectorAttr.TargetType;

        SerializedProperty targetObjProp = property.FindPropertyRelative("targetObject");
        SerializedProperty fieldNameProp = property.FindPropertyRelative("fieldName");

        float lineHeight = EditorGUIUtility.singleLineHeight;
        Rect targetRect = new Rect(position.x, position.y, position.width, lineHeight);
        Rect dropdownRect = new Rect(position.x, position.y + lineHeight + 2, position.width, lineHeight);

        EditorGUI.PropertyField(targetRect, targetObjProp, new GUIContent(label.text + " (Object)"));

        MonoBehaviour targetObj = targetObjProp.objectReferenceValue as MonoBehaviour;

        if (targetObj != null)
        {
            List<string> propertyNames = GetFieldsOfRequiredType(targetObj.GetType(), targetFieldType);

            if (propertyNames.Count > 0)
            {
                int selectedIndex = Mathf.Max(0, propertyNames.IndexOf(fieldNameProp.stringValue));
                selectedIndex = EditorGUI.Popup(dropdownRect, "Selected Field", selectedIndex, propertyNames.ToArray());
                fieldNameProp.stringValue = propertyNames[selectedIndex];
            }
            else
            {
                EditorGUI.HelpBox(dropdownRect, $"Полей типа {targetFieldType.Name} не найдено!", MessageType.Warning);
            }
        }

        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return EditorGUIUtility.singleLineHeight * 2 + 4;
    }

    private List<string> GetFieldsOfRequiredType(Type classType, Type requiredType)
    {
        List<string> results = new List<string>();
        FieldInfo[] fields = classType.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

        foreach (var field in fields)
        {
            if (requiredType.IsAssignableFrom(field.FieldType))
            {
                results.Add(field.Name);
            }
        }
        return results;
    }
}