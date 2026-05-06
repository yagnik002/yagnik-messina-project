using Rishvi.Modules.ExpressionBuilder.Models.DTOs;

namespace Rishvi.Modules.ExpressionBuilder.Filters;

/// <summary>
/// Represents a filter for querying <see cref="ExpressionBuilderListDto"/> entities based on the specified criteria.
/// </summary>
public class ExpressionBuilderFilter : BaseFilter<ExpressionBuilderListDto, ExpressionBuilderFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionBuilderFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="ExpressionBuilderListDto"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public ExpressionBuilderFilter(IQueryable<ExpressionBuilderListDto> query, ExpressionBuilderFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="ExpressionBuilderListDto.ExpressionForId"/> property.
    /// </summary>
    internal void ExpressionForId()
    {
        Query = Query.Where(w => w.ExpressionForId == Dto.ExpressionForId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="ExpressionBuilderListDto.ExpressionForName"/> property.
    /// </summary>
    internal void ExpressionForName()
    {
        Query = Query.Where(w => w.ExpressionForName.ToLower().Contains(Dto.ExpressionForName.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="ExpressionBuilderListDto.ExpressionValue"/> property.
    /// </summary>
    internal void ExpressionValue()
    {
        Query = Query.Where(w => w.ExpressionValue.ToLower().Contains(Dto.ExpressionValue.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="ExpressionBuilderListDto.ExpressionResult"/> property.
    /// </summary>
    internal void ExpressionResult()
    {
        Query = Query.Where(w => w.ExpressionResult.ToLower().Contains(Dto.ExpressionResult.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="ExpressionBuilderListDto.CreatedAt"/> property for records created from the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date >= Dto.FromCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="ExpressionBuilderListDto.CreatedAt"/> property for records created up to the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date <= Dto.ToCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="ExpressionBuilderListDto.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
