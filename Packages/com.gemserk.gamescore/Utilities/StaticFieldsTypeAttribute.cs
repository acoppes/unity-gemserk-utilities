using System;
using UnityEngine;

namespace Game.Utilities
{
    [AttributeUsage(AttributeTargets.Field)]
    public class StaticFieldsTypeAttribute : PropertyAttribute
    {
        public readonly Type staticFieldsType;

        public StaticFieldsTypeAttribute(Type staticFieldsType)
        {
            this.staticFieldsType = staticFieldsType;
        }
    }
    
    [AttributeUsage(AttributeTargets.Field)]
    public class StatValuePropertyAttribute : PropertyAttribute
    {
        public StatValuePropertyAttribute()
        {
        }
    }
}