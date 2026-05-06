using Rishvi.Modules.Tasks.Models;
using Rishvi.Modules.Tasks.Models.DTO;

namespace Rishvi.Modules.Tasks.Filters;

/// <summary>
/// Represents a filter for querying <see cref="TaskType"/> entities based on the specified criteria.
/// </summary>
public class TaskTypeFilter : BaseFilter<TaskType, TaskTypeFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TaskTypeFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="TaskType"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public TaskTypeFilter(IQueryable<TaskType> query, TaskTypeFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="TaskType.TaskTypeName"/> property.
    /// </summary>
    internal void TaskTypeName()
    {
        Query = Query.Where(w => w.TaskTypeName.ToLower().Contains(Dto.TaskTypeName.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="TaskType.TaskTypeIcon"/> property.
    /// </summary>
    internal void TaskTypeIcon()
    {
        Query = Query.Where(w => w.TaskTypeIcon.ToLower().Contains(Dto.TaskTypeIcon.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="TaskType.TaskTypeCssClass"/> property.
    /// </summary>
    internal void TaskTypeCssClass()
    {
        Query = Query.Where(w => w.TaskTypeCssClass.ToLower().Contains(Dto.TaskTypeCssClass.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="TaskType.CreatedAt"/> property to include entities created from the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date >= Dto.FromCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="TaskType.CreatedAt"/> property to include entities created up to the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date <= Dto.ToCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="TaskType.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
