using Rishvi.Modules.EbayCategories.Models.DTOs;

namespace Rishvi.Modules.EbayCategories.Filters;

/// <summary>
/// Represents a filter for querying <see cref="EbayCategoryListDto"/> entities based on the specified criteria.
/// </summary>
public class EbayCategoryFilter : BaseFilter<EbayCategoryListDto, EbayCategoryFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EbayCategoryFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="EbayCategoryListDto"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public EbayCategoryFilter(IQueryable<EbayCategoryListDto> query, EbayCategoryFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="EbayCategoryListDto.EbayCategoryCode"/> property.
    /// </summary>
    internal void EbayCategoryCode()
    {
        Query = Query.Where(w => w.EbayCategoryCode.ToLower().Contains(Dto.EbayCategoryCode.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="EbayCategoryListDto.EbayCategoryName"/> property.
    /// </summary>
    internal void EbayCategoryName()
    {
        Query = Query.Where(w => w.EbayCategoryName.ToLower().Contains(Dto.EbayCategoryName.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="EbayCategoryListDto.CategoryName"/> property.
    /// </summary>
    internal void CategoryName()
    {
        Query = Query.Where(w => w.CategoryName.ToLower().Contains(Dto.CategoryName.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="EbayCategoryListDto.CategoryId"/> property.
    /// </summary>
    internal void CategoryId()
    {
        if (Dto.CategoryId != null)
            Query = Query.Where(w => w.CategoryId == (Guid)Dto.CategoryId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="EbayCategoryListDto.GenderId"/> property.
    /// </summary>
    internal void GenderId()
    {
        Query = Query.Where(w => w.GenderId == Dto.GenderId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="EbayCategoryListDto.CreatedAt"/> property for records created from the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date >= Dto.FromCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="EbayCategoryListDto.CreatedAt"/> property for records created up to the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date <= Dto.ToCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="EbayCategoryListDto.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
