using Rishvi.Modules.Types.Models;

namespace Rishvi.Modules.Types.ListOrders;

/// <summary>
/// Represents a list order for <see cref="FeaturesType"/> entities.
/// </summary>
public class FeaturesTypeListOrder : BaseListOrder<FeaturesType>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FeaturesTypeListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of <see cref="FeaturesType"/> entities.</param>
    /// <param name="dto">The data transfer object containing filter criteria.</param>
    public FeaturesTypeListOrder(IQueryable<FeaturesType> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the feature name.
    /// </summary>
    internal void FeatureName()
    {
        Query = OrderBy(t => t.FeatureName);
    }

    /// <summary>
    /// Orders the query by the gender's brand name.
    /// </summary>
    internal void Gender()
    {
        Query = OrderBy(t => t.Gender.BrandName);
    }

    /// <summary>
    /// Orders the query by the category's brand name.
    /// </summary>
    internal void Category()
    {
        Query = OrderBy(t => t.Category.BrandName);
    }

    /// <summary>
    /// Orders the query by the eBay category name.
    /// </summary>
    internal void EbayCategory()
    {
        Query = OrderBy(t => t.EbayCategory.EbayCategoryName);
    }

    /// <summary>
    /// Orders the query by the name of the user who added the feature.
    /// </summary>
    internal void AddedBy()
    {
        Query = OrderBy(t => t.CreatedBy.Name);
    }

    /// <summary>
    /// Orders the query by the creation date.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
