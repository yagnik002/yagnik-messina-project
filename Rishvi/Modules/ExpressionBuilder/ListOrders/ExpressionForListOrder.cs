using Rishvi.Modules.ExpressionBuilder.Models.DTOs;

namespace Rishvi.Modules.ExpressionBuilder.ListOrders;

/// <summary>
/// Represents a class that provides ordering functionality for a list of ExpressionForListDto objects.
/// Inherits from the BaseListOrder class.
/// </summary>
public class ExpressionForListOrder : BaseListOrder<ExpressionForListDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionForListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of ExpressionForListDto objects.</param>
    /// <param name="dto">The base filter data transfer object.</param>
    public ExpressionForListOrder(IQueryable<ExpressionForListDto> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the Name property.
    /// </summary>
    internal void Name()
    {
        Query = OrderBy(t => t.Name);
    }

    /// <summary>
    /// Orders the query by the CreatedBy property.
    /// </summary>
    internal void AddedBy()
    {
        Query = OrderBy(t => t.CreatedBy);
    }

    /// <summary>
    /// Orders the query by the CreatedAt property.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
