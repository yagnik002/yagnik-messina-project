namespace Rishvi.Modules.Core.Helpers;

/// <summary>
/// This class is used to provide helper methods for long.
/// </summary>
public static class LongHelper
{
    /// <summary>
    /// Checks if the value is in the list of values.
    /// </summary>
    /// <param name="values"></param>
    /// <param name="inValue"></param>
    /// <returns></returns>
    public static bool IsIn(this long[] values, string inValue)
    {
        return ((IEnumerable<long>)values).Any(p => p.Equals(inValue));
    }

    /// <summary>
    /// Checks if the value is in the list of values.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="inValues"></param>
    /// <returns></returns>
    public static bool IsIn(this long value, params long[] inValues)
    {
        return ((IEnumerable<long>)inValues).Any(p => p.Equals(value));
    }
}
