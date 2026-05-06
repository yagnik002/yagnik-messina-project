namespace Rishvi.Modules.Core.Extensions;

/// <summary>
/// Provides extension methods for the <see cref="int"/> class.
/// </summary>
public static class IntExtensions
{
    /// <summary>
    /// Creates the cron expression that runs every given hours
    /// </summary>
    /// <param name="hours"></param>
    /// <returns></returns>
    public static string GetCronExpressionForEveryHours(this int hours)
    {
        return hours is <= 0 or > 24 ? $"0 */24 * * *" : $"0 */{hours} * * *";
    }
    
    public static string GetCronExpressionForEveryMinutes(this int minutes)
    {
        return minutes is <= 0 or > 59 ? "*/59 * * * *" : $"*/{minutes} * * * *";
    }
}
