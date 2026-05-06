using Rishvi.Modules.Types.Models;
using Rishvi.Modules.Types.Models.DTOs;

namespace Rishvi.Modules.Types.Filters;

/// <summary>
/// Represents a filter for querying <see cref="FeaturesType"/> entities based on the specified criteria.
/// </summary>
public class FeaturesTypeFilter : BaseFilter<FeaturesType, FeaturesTypeFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FeaturesTypeFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="FeaturesType"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public FeaturesTypeFilter(IQueryable<FeaturesType> query, FeaturesTypeFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="FeaturesType.FeatureName"/> property.
    /// </summary>
    internal void FeatureName()
    {
        Query = Query.Where(w => w.FeatureName.ToLower().Contains(Dto.FeatureName.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="FeaturesType.CategoryId"/> property.
    /// </summary>
    internal void CategoryId()
    {
        Query = Query.Where(w => w.CategoryId == Dto.CategoryId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="FeaturesType.Category.BrandName"/> property.
    /// </summary>
    internal void CategoryName()
    {
        Query = Query.Where(w => w.Category.BrandName.ToLower().Contains(Dto.CategoryName.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="FeaturesType.EbayCategoryId"/> property.
    /// </summary>
    internal void EbayCategoryId()
    {
        Query = Query.Where(w => w.EbayCategoryId == Dto.EbayCategoryId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="FeaturesType.GenderId"/> property.
    /// </summary>
    internal void GenderId()
    {
        Query = Query.Where(w => w.GenderId == Dto.GenderId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="FeaturesType.CreatedAt"/> property for records created from the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date >= Dto.FromCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="FeaturesType.CreatedAt"/> property for records created up to the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date <= Dto.ToCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="FeaturesType.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
