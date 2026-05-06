namespace Rishvi.Modules.CronJob;

/// <summary>
/// Represents the settings for a scheduled job.
/// </summary>
public class SchedulerJobSettings
{
    public string Name { get; set; }
    public string DisplayName { get; set; }
    public string CronExpression { get; set; }
    public bool IsActive { get; set; }
    public IList<string> ToEmail { get; set; }
}

/// <summary>
/// Represents the different types of scheduler jobs.
/// </summary>
public enum SchedulerJob
{
    MyJob,
    OnDemandJob,
    TempJob
}
