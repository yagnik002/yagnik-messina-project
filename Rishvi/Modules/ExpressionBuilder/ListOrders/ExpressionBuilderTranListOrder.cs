using Rishvi.Modules.ExpressionBuilder.Models.DTOs;

namespace Rishvi.Modules.ExpressionBuilder.ListOrders;

/// <summary>
/// Represents a list order for ExpressionBuilder transactions.
/// </summary>
public class ExpressionBuilderTranListOrder : BaseListOrder<ExpressionBuilderTranListDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionBuilderTranListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of ExpressionBuilder transaction list DTOs.</param>
    /// <param name="dto">The base filter DTO.</param>
    public ExpressionBuilderTranListOrder(IQueryable<ExpressionBuilderTranListDto> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the ExpressionBuilderExpressionValue property.
    /// </summary>
    internal void ExpressionBuilderExpressionValue()
    {
        Query = OrderBy(t => t.ExpressionBuilderExpressionValue);
    }

    /// <summary>
    /// Orders the query by the ExpressionForApplicableFieldId property.
    /// </summary>
    internal void ExpressionForApplicableFieldId()
    {
        Query = OrderBy(t => t.ExpressionForApplicableFieldId);
    }

    /// <summary>
    /// Orders the query by the ExpressionForApplicableFieldName property.
    /// </summary>
    internal void ExpressionForApplicableFieldName()
    {
        Query = OrderBy(t => t.ExpressionForApplicableFieldName);
    }

    /// <summary>
    /// Orders the query by the ExpressionForApplicableFieldValue property.
    /// </summary>
    internal void ExpressionForApplicableFieldValue()
    {
        Query = OrderBy(t => t.ExpressionForApplicableFieldValue);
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
