using Rishvi.Modules.Sizes.Models.DTOs;

namespace Rishvi.Modules.Sizes.Filters;

/// <summary>
/// Represents a filter for querying <see cref="SizeListDto"/> entities based on the specified criteria.
/// </summary>
public class SizeFilter : BaseFilter<SizeListDto, SizeFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SizeFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="SizeListDto"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public SizeFilter(IQueryable<SizeListDto> query, SizeFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="SizeListDto.SizeName"/> property.
    /// </summary>
    internal void SizeName()
    {
        Query = Query.Where(w => w.SizeName.ToLower().Contains(Dto.SizeName.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="SizeListDto.SizeTitle"/> property.
    /// </summary>
    internal void SizeTitle()
    {
        Query = Query.Where(w => w.SizeTitle.ToLower().Contains(Dto.SizeTitle.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="SizeListDto.CategoryName"/> property.
    /// </summary>
    internal void CategoryName()
    {
        Query = Query.Where(w => w.CategoryName.ToLower().Contains(Dto.CategoryName.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="SizeListDto.CategoryId"/> property.
    /// </summary>
    internal void CategoryId()
    {
        Query = Query.Where(w => w.CategoryId == Dto.CategoryId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="SizeListDto.GenderId"/> property.
    /// </summary>
    internal void GenderId()
    {
        Query = Query.Where(w => w.GenderId == Dto.GenderId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="SizeListDto.CreatedAt"/> property to include entities created from the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date >= Dto.FromCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="SizeListDto.CreatedAt"/> property to include entities created up to the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date <= Dto.ToCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="SizeListDto.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
