using Rishvi.Modules.RecurringCronJobs.Models;
using Rishvi.Modules.RecurringCronJobs.Models.DTOs;

namespace Rishvi.Modules.RecurringCronJobs.Filters;

/// <summary>
/// Represents a filter for querying <see cref="RecurringCronJob"/> entities based on the specified criteria.
/// </summary>
public class RecurringCronJobFilter : BaseFilter<RecurringCronJob, RecurringCronJobFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecurringCronJobFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="RecurringCronJob"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public RecurringCronJobFilter(IQueryable<RecurringCronJob> query, RecurringCronJobFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Filters the query based on the <see cref="RecurringCronJob.RecurringCronJobTitle"/> property.
    /// </summary>
    internal void RecurringCronJobTitle()
    {
        Query = Query.Where(w => w.RecurringCronJobTitle.ToLower().Contains(Dto.RecurringCronJobTitle.ToLower()));
    }
}
