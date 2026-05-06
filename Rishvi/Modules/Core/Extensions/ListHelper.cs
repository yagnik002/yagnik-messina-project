namespace Rishvi.Modules.Core.Extensions;

/// <summary>
/// Provides extension methods for the <see cref="List{T}"/> class.
/// </summary>
public static class ListHelper
{
    /// <summary>
    /// Adds the specified value to the list if it does not exist.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="dict"></param>
    /// <param name="value"></param>
    public static void AddIfNotExists<T>(this List<T> dict, T value)
    {
        if (!dict.Contains(value))
        {
            dict.Add(value);
        }
    }
}
