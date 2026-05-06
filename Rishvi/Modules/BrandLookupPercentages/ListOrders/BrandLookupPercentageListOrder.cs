using Rishvi.Modules.BrandLookupPercentages.Models;

namespace Rishvi.Modules.BrandLookupPercentages.ListOrders;

/// <summary>
/// Represents a list order for BrandLookupPercentage entities.
/// </summary>
/// <remarks>
/// This class inherits from <see cref="BaseListOrder{T}"/> and provides functionality to order BrandLookupPercentage entities.
/// </remarks>
public class BrandLookupPercentageListOrder : BaseListOrder<BrandLookupPercentage>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BrandLookupPercentageListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of BrandLookupPercentage entities.</param>
    /// <param name="dto">The filter data transfer object.</param>
    public BrandLookupPercentageListOrder(IQueryable<BrandLookupPercentage> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the BrandName property of BrandLookupPercentage.
    /// </summary>
    internal void BrandName()
    {
        Query = OrderBy(t => t.Brand.BrandName);
    }

    /// <summary>
    /// Orders the query by the Percentage property of BrandLookupPercentage.
    /// </summary>
    internal void Percentage()
    {
        Query = OrderBy(t => t.Percentage);
    }

    /// <summary>
    /// Orders the query by the CreatedBy.Name property of BrandLookupPercentage.
    /// </summary>
    internal void AddedBy()
    {
        Query = OrderBy(t => t.CreatedBy.Name);
    }

    /// <summary>
    /// Orders the query by the CreatedAt property of BrandLookupPercentage.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
