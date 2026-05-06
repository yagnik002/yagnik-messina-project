using System.Reflection;

namespace Rishvi.Modules.Core.Helpers;

/// <summary>
/// This class is used to provide helper methods for object.
/// </summary>
public static class ObjectHelper
{
    /// <summary>
    /// Gets the enumerable of type.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="constructorArgs"></param>
    /// <returns></returns>
    public static IEnumerable<T> GetEnumerableOfType<T>(
        params object[] constructorArgs) where T : class, IComparable<T>
    {
        var objects = Assembly.GetAssembly(typeof(T))
            .GetTypes()
            .Where(myType => myType.IsClass && !myType.IsAbstract && myType.IsSubclassOf(typeof(T)))
            .Select(type => (T)Activator.CreateInstance(type, constructorArgs))
            .ToList();

        objects.Sort();
        return objects;
    }

    /// <summary>
    /// Parses the object to string.
    /// </summary>
    /// <param name="obj"></param>
    /// <returns></returns>
    public static string ParseString(this object obj)
    {
        return Convert.ToString(obj);
    }

    /// <summary>
    /// Parses the object to string.
    /// </summary>
    /// <param name="obj"></param>
    /// <param name="ifNullThenString"></param>
    /// <returns></returns>
    public static string ParseString(this object obj, string ifNullThenString)
    {
        return obj.ParseString().Length == 0
            ? ifNullThenString
            : Convert.ToString(obj);
    }

    /// <summary>
    /// Parses the object to integer.
    /// </summary>
    /// <param name="obj"></param>
    /// <returns></returns>
    public static int ParseInt(this object obj)
    {
        return int.TryParse(Convert.ToString(obj), out int result)
            ? result
            : 0;
    }

    /// <summary>
    /// Parses the object to integer.
    /// </summary>
    /// <param name="obj"></param>
    /// <param name="DefaultValue"></param>
    /// <returns></returns>
    public static int ParseInt(this object obj, int DefaultValue)
    {
        return int.TryParse(Convert.ToString(obj), out int result)
            ? result
            : DefaultValue;
    }

    /// <summary>
    /// Parses the object to long.
    /// </summary>
    /// <param name="obj"></param>
    /// <returns></returns>
    public static long ParseLong(this object obj)
    {
        return long.TryParse(Convert.ToString(obj), out long result)
            ? result
            : 0;
    }

    /// <summary>
    /// Parses the object to long.
    /// </summary>
    /// <param name="obj"></param>
    /// <param name="DefaultValue"></param>
    /// <returns></returns>
    public static long ParseLong(this object obj, long DefaultValue)
    {
        return long.TryParse(Convert.ToString(obj), out long result)
            ? result
            : DefaultValue;
    }

    /// <summary>
    /// Is the object a date time.
    /// </summary>
    /// <param name="obj"></param>
    /// <returns></returns>
    public static bool IsDateTime(this object obj)
    {
        if (obj == null)
        {
            return false;
        }

        try
        {
            Convert.ToDateTime(obj);
        }
        catch
        {
            return false;
        }

        return true;
    }

    /// <summary>
    /// Is the object a number.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static bool IsNumber(this object value)
    {
        return value is sbyte || value is byte || value is short || value is ushort || value is int || value is uint || value is long || value is ulong || value is float || value is double || value is Decimal;
    }

    /// <summary>
    /// Is the object a string.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static bool IsString(this object value)
    {
        return value is string;
    }

    /// <summary>
    /// Parses the object to date time.
    /// </summary>
    /// <param name="obj"></param>
    /// <returns></returns>
    public static DateTime ParseDateTime(this object obj)
    {
        return DateTime.TryParse(Convert.ToString(obj), out DateTime result)
            ? result
            : new DateTime();
    }

    /// <summary>
    /// Parses the object to date time.
    /// </summary>
    /// <param name="obj"></param>
    /// <param name="Format"></param>
    /// <returns></returns>
    public static string ParseDateTime(this object obj, string Format)
    {
        return DateTime.TryParse(Convert.ToString(obj), out DateTime result)
            ? result.ToString(Format)
            : "";
    }
}
