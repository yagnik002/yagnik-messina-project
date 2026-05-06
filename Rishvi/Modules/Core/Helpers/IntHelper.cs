namespace Rishvi.Modules.Core.Helpers;

/// <summary>
/// This class is used to provide helper methods for integer.
/// </summary>
public static class IntHelper
{
    /// <summary>
    /// Checks if the value is in the list of values.
    /// </summary>
    /// <param name="values"></param>
    /// <param name="inValue"></param>
    /// <returns></returns>
    public static bool IsIn(this int[] values, string inValue)
    {
        return ((IEnumerable<int>)values).Any(p => p.Equals(inValue));
    }

    /// <summary>
    /// Checks if the value is in the list of values.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="inValues"></param>
    /// <returns></returns>
    public static bool IsIn(this int value, params int[] inValues)
    {
        return ((IEnumerable<int>)inValues).Any(p => p.Equals(value));
    }

    /// <summary>
    /// Checks if the value is between the range.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="from"></param>
    /// <param name="to"></param>
    /// <returns></returns>
    public static bool IsBetween(this int value, int from, int to)
    {
        return value >= from && value <= to;
    }
}
