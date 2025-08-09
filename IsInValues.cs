using System;
using System.Collections;

public static class IsInValues
{
    public static bool IsIn<T>(this T obj, params T[] values)
    {
        foreach (T val in values)
        {
            if (val.Equals(obj)) return true;
        }
        return false;
    }
    public static bool IsIn<T>(this T obj, IComparer comparer, params T[] values)
    {
        foreach (T val in values)
        {
            if (comparer.Compare(obj, val) == 0) return true;
        }
        return false;
    }

    public static bool IsInReadOnly<T>(this T obj, params ReadOnlySpan<T> values)
    {
        foreach (T val in values)
        {
            if (val.Equals(obj)) return true;
        }
        return false;
    }
    public static bool IsInReadOnly<T>(this T obj, IComparer comparer, params ReadOnlySpan<T> values)
    {
        foreach (T val in values)
        {
            if (comparer.Compare(obj, val) == 0) return true;
        }
        return false;
    }
}