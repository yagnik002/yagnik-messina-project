using Rishvi.Modules.DescriptionLabels.Models.DTOs;

namespace Rishvi.Modules.DescriptionLabels.ListOrders;

/// <summary>
/// Represents a list order for DescriptionLabelListDto entities.
/// </summary>
/// <remarks>
/// This class inherits from <see cref="BaseListOrder{T}"/> and provides functionality to order DescriptionLabelListDto entities.
/// </remarks>
public class DescriptionLabelListOrder : BaseListOrder<DescriptionLabelListDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DescriptionLabelListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of DescriptionLabelListDto entities.</param>
    /// <param name="dto">The filter data transfer object.</param>
    public DescriptionLabelListOrder(IQueryable<DescriptionLabelListDto> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the DescriptionLabelName property of DescriptionLabelListDto.
    /// </summary>
    internal void DescriptionLabelName()
    {
        Query = OrderBy(t => t.DescriptionLabelName);
    }

    /// <summary>
    /// Orders the query by the CreatedBy property of DescriptionLabelListDto.
    /// </summary>
    internal void AddedBy()
    {
        Query = OrderBy(t => t.CreatedBy);
    }

    /// <summary>
    /// Orders the query by the CreatedAt property of DescriptionLabelListDto.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
