using Hangfire.Common;
using Hangfire.States;
using Hangfire.Storage;

namespace Rishvi.Modules.CronJob;

/// <summary>
/// Attribute to set the expiration time for Hangfire jobs.
/// </summary>
public class HangfireJobExpirationTimeAttribute : JobFilterAttribute, IApplyStateFilter
{
    private readonly int _expTime;

    /// <summary>
    /// Initializes a new instance of the <see cref="HangfireJobExpirationTimeAttribute"/> class.
    /// </summary>
    /// <param name="expTime">The expiration time in days. If 0, defaults to 90 days.</param>
    public HangfireJobExpirationTimeAttribute(int expTime)
    {
        _expTime = expTime == 0 ? 90 : expTime;
    }

    /// <summary>
    /// Called when a state is unapplied to a job.
    /// </summary>
    /// <param name="context">The context for the applied state.</param>
    /// <param name="transaction">The transaction for the applied state.</param>
    public void OnStateUnapplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
    {
        context.JobExpirationTimeout = TimeSpan.FromDays(_expTime);
    }

    /// <summary>
    /// Called when a state is applied to a job.
    /// </summary>
    /// <param name="context">The context for the applied state.</param>
    /// <param name="transaction">The transaction for the applied state.</param>
    public void OnStateApplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
    {
        context.JobExpirationTimeout = TimeSpan.FromDays(_expTime);
    }
}
