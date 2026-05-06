namespace Rishvi.Modules.CronJob;

/// <summary>
/// Schedules recurring jobs based on the provided job settings.
/// </summary>
/// <param name="jobSettings">A list of job settings to configure the recurring jobs.</param>
public static class RecurringJobScheduler
{
    /// <summary>
    /// Schedules the recurring jobs based on the provided job settings.
    /// </summary>
    /// <param name="jobSettings"></param>
    public static void ScheduleRecurringJobs(List<SchedulerJobSettings> jobSettings)
    {
        if (jobSettings != null)
        {
            var myJob = jobSettings.GetJob(SchedulerJob.MyJob.ToString());

            RecurringJob.RemoveIfExists(myJob.Name);

            

            var onDemandJob = jobSettings.GetJob(SchedulerJob.OnDemandJob.ToString());

            RecurringJob.RemoveIfExists(onDemandJob.Name);

            if (onDemandJob.IsActive)
            {
                RecurringJob.AddOrUpdate(onDemandJob.Name, () => Console.Write("OnDemand Job!"), onDemandJob.CronExpression);
            }

            var tempJob = jobSettings.GetJob(SchedulerJob.TempJob.ToString());

            RecurringJob.RemoveIfExists(tempJob.Name);

            if (tempJob.IsActive)
            {
                RecurringJob.AddOrUpdate(tempJob.Name, () => Console.Write("Temp Job!"), tempJob.CronExpression);
                RecurringJob.Trigger(tempJob.Name);
                RecurringJob.RemoveIfExists(tempJob.Name);
            }
        }
    }
}
