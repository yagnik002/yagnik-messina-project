using Rishvi.Modules.LookUps.Models;

namespace Rishvi.Modules.LookUps.ListOrders;

/// <summary>
/// Represents a list order for LookUp entities, providing methods to order the query by various properties.
/// </summary>
public class LookUpListOrder : BaseListOrder<LookUp>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LookUpListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of LookUp entities.</param>
    /// <param name="dto">The filter data transfer object.</param>
    public LookUpListOrder(IQueryable<LookUp> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the BrandName property.
    /// </summary>
    internal void Name()
    {
        Query = OrderBy(t => t.BrandName);
    }

    /// <summary>
    /// Orders the query by the CreatedBy.Name property.
    /// </summary>
    internal void AddedBy()
    {
        Query = OrderBy(t => t.CreatedBy.Name);
    }

    /// <summary>
    /// Orders the query by the CreatedAt property.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
