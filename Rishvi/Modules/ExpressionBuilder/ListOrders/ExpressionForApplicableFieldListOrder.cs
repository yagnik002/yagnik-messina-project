using Rishvi.Modules.ExpressionBuilder.Models.DTOs;

namespace Rishvi.Modules.ExpressionBuilder.ListOrders;

/// <summary>
/// Represents a class that provides ordering functionality for a list of 
/// <see cref="ExpressionForApplicableFieldListDto"/> objects based on various fields.
/// </summary>
public class ExpressionForApplicableFieldListOrder : BaseListOrder<ExpressionForApplicableFieldListDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionForApplicableFieldListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of <see cref="ExpressionForApplicableFieldListDto"/> objects.</param>
    /// <param name="dto">The filter data transfer object.</param>
    public ExpressionForApplicableFieldListOrder(IQueryable<ExpressionForApplicableFieldListDto> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the Name field.
    /// </summary>
    internal void Name()
    {
        Query = OrderBy(t => t.Name);
    }

    /// <summary>
    /// Orders the query by the CreatedBy field.
    /// </summary>
    internal void AddedBy()
    {
        Query = OrderBy(t => t.CreatedBy);
    }

    /// <summary>
    /// Orders the query by the CreatedAt field.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }

    /// <summary>
    /// Orders the query by the BaseTable field.
    /// </summary>
    internal void BaseTable()
    {
        Query = OrderBy(t => t.BaseTable);
    }
}
