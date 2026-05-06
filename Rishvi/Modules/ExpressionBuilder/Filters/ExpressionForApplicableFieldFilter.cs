using Rishvi.Modules.ExpressionBuilder.Models.DTOs;

namespace Rishvi.Modules.ExpressionBuilder.Filters;

/// <summary>
/// Represents a filter for querying <see cref="ExpressionForApplicableFieldListDto"/> entities based on the specified criteria.
/// </summary>
public class ExpressionForApplicableFieldFilter : BaseFilter<ExpressionForApplicableFieldListDto, ExpressionForApplicableFieldFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionForApplicableFieldFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="ExpressionForApplicableFieldListDto"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public ExpressionForApplicableFieldFilter(IQueryable<ExpressionForApplicableFieldListDto> query, ExpressionForApplicableFieldFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="ExpressionForApplicableFieldListDto.Name"/> property.
    /// </summary>
    internal void Name()
    {
        Query = Query.Where(w => w.Name.ToLower().Contains(Dto.Name.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="ExpressionForApplicableFieldListDto.CreatedAt"/> property to include records created from the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date >= Dto.FromCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="ExpressionForApplicableFieldListDto.CreatedAt"/> property to include records created up to the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date <= Dto.ToCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="ExpressionForApplicableFieldListDto.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }

    /// <summary>
    /// Filters the query based on the <see cref="ExpressionForApplicableFieldListDto.BaseTable"/> property.
    /// </summary>
    internal void BaseTable()
    {
        Query = Query.Where(w => w.BaseTable.ToLower().Contains(Dto.BaseTable.ToLower()));
    }
}
