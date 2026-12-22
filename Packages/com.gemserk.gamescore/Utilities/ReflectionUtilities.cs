using System;
using System.Linq;
using System.Reflection;

namespace Game.Utilities
{
    public static class ReflectionUtilities
    {
        public static string GetFieldName(Type staticValues, int value)
        {
            var validTypes = staticValues.GetFields(BindingFlags.Public | BindingFlags.Static);
            var fieldForType = validTypes.FirstOrDefault(v => (int)v.GetValue(null) == value);
            return fieldForType != null ? fieldForType.Name : null;
        }
    }
}