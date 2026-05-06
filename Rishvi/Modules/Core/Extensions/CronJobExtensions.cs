using Rishvi.Modules.CronJob;

namespace Rishvi.Modules.Core.Extensions;

/// <summary>
/// Provides extension methods for the <see cref="CronJob"/> class.
/// </summary>
public static class CronJobExtensions
{
    /// <summary>
    /// Gets the job settings for the specified job name.
    /// </summary>
    /// <param name="settings"></param>
    /// <param name="jobName"></param>
    /// <returns></returns>
    public static SchedulerJobSettings GetJob(
        this List<SchedulerJobSettings> settings,
        string jobName)
    {
        return settings.FirstOrDefault(a => a.Name == jobName);
    }
}
