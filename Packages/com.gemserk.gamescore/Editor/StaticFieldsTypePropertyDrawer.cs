using Game.Components;
using Game.Utilities;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    [CustomPropertyDrawer(typeof(StaticFieldsTypeAttribute), true)]
    public class StaticFieldsTypePropertyDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var staticFieldsTypeAttribute = attribute as StaticFieldsTypeAttribute;

            if (staticFieldsTypeAttribute == null)
            {
                EditorGUI.PropertyField(position, property, label);
                return;
            }
            
            var staticValues = staticFieldsTypeAttribute.staticFieldsType;
            var value = property.intValue;

            var typeName = ReflectionUtilities.GetFieldName(staticValues, value);
            
            if (typeName == null)
            {
                typeName = "Undefined";
            }

            label.text = $"{label.text} [{typeName}]";
            
            EditorGUI.PropertyField(position, property, label);
        }
    }
    
    [CustomPropertyDrawer(typeof(StatValuePropertyAttribute), true)]
    public class StatValuePropertyDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var valueForIntAttribute = attribute as StatValuePropertyAttribute;

            if (valueForIntAttribute == null)
            {
                EditorGUI.PropertyField(position, property, label);
                return;
            }
            
            var value = property.intValue;

            var typeName = RegisteredStats.StatToName(value);

            if (typeName == null)
            {
                typeName = "Undefined";
            }

            label.text = $"{label.text} [{typeName}]";
            
            EditorGUI.PropertyField(position, property, label);
        }
    }
}