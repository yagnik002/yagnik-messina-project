using Rishvi.Modules.Types.Models;
using Rishvi.Modules.Types.Models.DTOs;

namespace Rishvi.Modules.Types.Filters;

/// <summary>
/// Represents a filter for querying <see cref="FabricsFitsType"/> entities based on the specified criteria.
/// </summary>
public class FabricsFitsTypeFilter : BaseFilter<FabricsFitsType, FabricsFitsTypeFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FabricsFitsTypeFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="FabricsFitsType"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public FabricsFitsTypeFilter(IQueryable<FabricsFitsType> query, FabricsFitsTypeFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="FabricsFitsType.FabricsFitsName"/> property.
    /// </summary>
    internal void FabricsFitsName()
    {
        Query = Query.Where(w => w.FabricsFitsName.ToLower().Contains(Dto.FabricsFitsName.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="FabricsFitsType.CategoryId"/> property.
    /// </summary>
    internal void CategoryId()
    {
        Query = Query.Where(w => w.CategoryId == Dto.CategoryId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="FabricsFitsType.Category.BrandName"/> property.
    /// </summary>
    internal void CategoryName()
    {
        Query = Query.Where(w => w.Category.BrandName.ToLower().Contains(Dto.CategoryName.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="FabricsFitsType.EbayCategoryId"/> property.
    /// </summary>
    internal void EbayCategoryId()
    {
        Query = Query.Where(w => w.EbayCategoryId == Dto.EbayCategoryId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="FabricsFitsType.GenderId"/> property.
    /// </summary>
    internal void GenderId()
    {
        Query = Query.Where(w => w.GenderId == Dto.GenderId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="FabricsFitsType.CreatedAt"/> property to include entities created on or after the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date >= Dto.FromCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="FabricsFitsType.CreatedAt"/> property to include entities created on or before the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date <= Dto.ToCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="FabricsFitsType.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
