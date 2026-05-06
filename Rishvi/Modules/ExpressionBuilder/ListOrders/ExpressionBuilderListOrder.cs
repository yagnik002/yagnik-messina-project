using Rishvi.Modules.ExpressionBuilder.Models.DTOs;

namespace Rishvi.Modules.ExpressionBuilder.ListOrders;

/// <summary>
/// Represents a list order for ExpressionBuilderListDto objects.
/// </summary>
public class ExpressionBuilderListOrder : BaseListOrder<ExpressionBuilderListDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionBuilderListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of ExpressionBuilderListDto objects.</param>
    /// <param name="dto">The base filter data transfer object.</param>
    public ExpressionBuilderListOrder(IQueryable<ExpressionBuilderListDto> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the ExpressionForName property.
    /// </summary>
    internal void ExpressionForName()
    {
        Query = OrderBy(t => t.ExpressionForName);
    }

    /// <summary>
    /// Orders the query by the ExpressionValue property.
    /// </summary>
    internal void ExpressionValue()
    {
        Query = OrderBy(t => t.ExpressionValue);
    }

    /// <summary>
    /// Orders the query by the ExpressionResult property.
    /// </summary>
    internal void ExpressionResult()
    {
        Query = OrderBy(t => t.ExpressionResult);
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
