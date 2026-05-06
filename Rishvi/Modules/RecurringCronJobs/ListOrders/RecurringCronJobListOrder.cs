using Rishvi.Modules.RecurringCronJobs.Models;

namespace Rishvi.Modules.RecurringCronJobs.ListOrders;

/// <summary>
/// Represents a list order for RecurringCronJob entities.
/// </summary>
public class RecurringCronJobListOrder : BaseListOrder<RecurringCronJob>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecurringCronJobListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of <see cref="RecurringCronJob"/>.</param>
    /// <param name="dto">The filter data transfer object.</param>
    /// <param name="defaultSortColumn">The default column to sort by. Default is "CreatedAt".</param>
    /// <param name="defaultSortType">The default sort type. Default is <see cref="SortType.Desc"/>.</param>
    public RecurringCronJobListOrder(IQueryable<RecurringCronJob> query, BaseFilterDto dto, string defaultSortColumn = "CreatedAt", SortType defaultSortType = SortType.Desc) : base(query, dto, defaultSortColumn, defaultSortType)
    {
    }

    /// <summary>
    /// Orders the query by the title of the recurring cron job.
    /// </summary>
    internal void RecurringCronJobTitle()
    {
        Query = OrderBy(t => t.RecurringCronJobTitle);
    }

    /// <summary>
    /// Orders the query by the name of the user who created the recurring cron job.
    /// </summary>
    internal void AddedBy()
    {
        Query = OrderBy(t => t.CreatedBy.Name);
    }

    /// <summary>
    /// Orders the query by the creation date of the recurring cron job.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
