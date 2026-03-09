namespace JurassicCode;

using System;
using System.Reflection;

public static class ReflectionHelper
{
    public static object GetPrivateField(object obj, string fieldName)
    {
        var type = obj.GetType();
        var fieldInfo = type.GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);

        return fieldInfo.GetValue(obj);
    }
}