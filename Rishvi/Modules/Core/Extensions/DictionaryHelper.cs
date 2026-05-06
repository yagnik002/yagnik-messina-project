namespace Rishvi.Modules.Core.Extensions;

/// <summary>
/// Provides extension methods for the <see cref="Dictionary{TKey, TValue}"/> class.
/// </summary>
public static class DictionaryHelper
{
    /// <summary>
    /// Adds the specified key and value to the dictionary if the value is not null.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="TU"></typeparam>
    /// <param name="dic"></param>
    /// <param name="key"></param>
    /// <param name="value"></param>
    public static void AddIfNotNull<T, TU>(
        this Dictionary<T, TU> dic,
        T key,
        TU value) where TU : class
    {
        if (value != null)
        {
            dic.Add(key, value);
        }
    }
}
