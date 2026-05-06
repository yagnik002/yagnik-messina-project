using Rishvi.Modules.ConditionComments.Models.DTOs;

namespace Rishvi.Modules.ConditionComments.Filters;

/// <summary>
/// Represents a filter for querying <see cref="ConditionCommentListDto"/> entities based on the specified criteria.
/// </summary>
public class ConditionCommentFilter : BaseFilter<ConditionCommentListDto, ConditionCommentFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConditionCommentFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="ConditionCommentListDto"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public ConditionCommentFilter(IQueryable<ConditionCommentListDto> query, ConditionCommentFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="ConditionCommentListDto.ConditionCommentName"/> property.
    /// </summary>
    internal void ConditionCommentName()
    {
        Query = Query.Where(w => w.ConditionCommentName.ToLower().Contains(Dto.ConditionCommentName.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="ConditionCommentListDto.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
