using Rishvi.Modules.ConditionComments.Models.DTOs;

namespace Rishvi.Modules.ConditionComments.ListOrders;

/// <summary>
/// Represents a list order for ConditionCommentListDto entities.
/// </summary>
/// <remarks>
/// This class inherits from <see cref="BaseListOrder{T}"/> and provides functionality to order ConditionCommentListDto entities.
/// </remarks>
public class ConditionCommentListOrder : BaseListOrder<ConditionCommentListDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConditionCommentListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of ConditionCommentListDto entities.</param>
    /// <param name="dto">The filter data transfer object.</param>
    public ConditionCommentListOrder(IQueryable<ConditionCommentListDto> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the ConditionCommentName property of ConditionCommentListDto.
    /// </summary>
    internal void ConditionCommentName()
    {
        Query = OrderBy(t => t.ConditionCommentName);
    }

    /// <summary>
    /// Orders the query by the CreatedBy property of ConditionCommentListDto.
    /// </summary>
    internal void AddedBy()
    {
        Query = OrderBy(t => t.CreatedBy);
    }

    /// <summary>
    /// Orders the query by the CreatedAt property of ConditionCommentListDto.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
