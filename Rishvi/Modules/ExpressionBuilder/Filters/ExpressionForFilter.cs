using Rishvi.Modules.ExpressionBuilder.Models.DTOs;

namespace Rishvi.Modules.ExpressionBuilder.Filters;

/// <summary>
/// Represents a filter for querying <see cref="ExpressionForListDto"/> entities based on the specified criteria.
/// </summary>
public class ExpressionForFilter : BaseFilter<ExpressionForListDto, ExpressionForFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionForFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="ExpressionForListDto"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public ExpressionForFilter(IQueryable<ExpressionForListDto> query, ExpressionForFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="ExpressionForListDto.Name"/> property.
    /// </summary>
    internal void Name()
    {
        Query = Query.Where(w => w.Name.ToLower().Contains(Dto.Name.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="ExpressionForListDto.CreatedAt"/> property to include entities created from the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date >= Dto.FromCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="ExpressionForListDto.CreatedAt"/> property to include entities created up to the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date <= Dto.ToCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="ExpressionForListDto.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
