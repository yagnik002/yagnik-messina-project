using Rishvi.Modules.BrandLookupPercentages.Models;

namespace Rishvi.Modules.BrandLookupPercentages.ListOrders;

/// <summary>
/// Represents a list order for PriceSuggestorLog entities.
/// </summary>
public class PriceSuggestorLogListOrder : BaseListOrder<PriceSuggestorLog>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PriceSuggestorLogListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of PriceSuggestorLog entities.</param>
    /// <param name="dto">The filter data transfer object.</param>
    public PriceSuggestorLogListOrder(IQueryable<PriceSuggestorLog> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the Name property.
    /// </summary>
    internal void Name()
    {
        Query = OrderBy(t => t.Name);
    }

    /// <summary>
    /// Orders the query by the Description property.
    /// </summary>
    internal void Description()
    {
        Query = OrderBy(t => t.Description);
    }

    /// <summary>
    /// Orders the query by the Status property.
    /// </summary>
    internal void Status()
    {
        Query = OrderBy(t => t.Status);
    }

    /// <summary>
    /// Orders the query by the NextExecutionDate property.
    /// </summary>
    internal void NextExecutionDate()
    {
        Query = OrderBy(t => t.NextExecutionDate);
    }

    /// <summary>
    /// Orders the query by the CreatedAt property.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
