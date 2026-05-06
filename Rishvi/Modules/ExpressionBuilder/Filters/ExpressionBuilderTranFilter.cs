using Rishvi.Modules.ExpressionBuilder.Models.DTOs;

namespace Rishvi.Modules.ExpressionBuilder.Filters;

/// <summary>
/// Represents a filter for querying <see cref="ExpressionBuilderTranListDto"/> entities based on the specified criteria.
/// </summary>
public class ExpressionBuilderTranFilter : BaseFilter<ExpressionBuilderTranListDto, ExpressionBuilderTranFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionBuilderTranFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="ExpressionBuilderTranListDto"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public ExpressionBuilderTranFilter(IQueryable<ExpressionBuilderTranListDto> query, ExpressionBuilderTranFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="ExpressionBuilderTranListDto.ExpressionForApplicableFieldId"/> property.
    /// </summary>
    internal void ExpressionForApplicableFieldId()
    {
        Query = Query.Where(w => w.ExpressionForApplicableFieldId == Dto.ExpressionForApplicableFieldId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="ExpressionBuilderTranListDto.ExpressionForApplicableFieldName"/> property.
    /// </summary>
    internal void ExpressionForApplicableFieldName()
    {
        Query = Query.Where(w => w.ExpressionForApplicableFieldName.ToLower().Contains(Dto.ExpressionForApplicableFieldName.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="ExpressionBuilderTranListDto.ExpressionForApplicableFieldValue"/> property.
    /// </summary>
    internal void ExpressionForApplicableFieldValue()
    {
        Query = Query.Where(w => w.ExpressionForApplicableFieldValue.ToLower().Contains(Dto.ExpressionForApplicableFieldValue.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="ExpressionBuilderTranListDto.CreatedAt"/> property for records created from the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date >= Dto.FromCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="ExpressionBuilderTranListDto.CreatedAt"/> property for records created up to the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date <= Dto.ToCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="ExpressionBuilderTranListDto.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
