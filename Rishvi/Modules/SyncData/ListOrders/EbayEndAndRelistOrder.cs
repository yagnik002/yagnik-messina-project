using Rishvi.Modules.SyncData.Models.DTOs;

namespace Rishvi.Modules.SyncData.ListOrders;

/// <summary>
/// Represents an order for ending and relisting items on eBay.
/// </summary>
/// <typeparam name="EbayEndAndRelistDto">The type of the data transfer object.</typeparam>
public class EbayEndAndRelistOrder : BaseListOrder<EbayEndAndRelistDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EbayEndAndRelistOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of <see cref="EbayEndAndRelistDto"/>.</param>
    /// <param name="dto">The base filter data transfer object.</param>
    public EbayEndAndRelistOrder(IQueryable<EbayEndAndRelistDto> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by SKU.
    /// </summary>
    internal void SKU()
    {
        Query = OrderBy(t => t.SKU);
    }

    /// <summary>
    /// Orders the query by title.
    /// </summary>
    internal void Title()
    {
        Query = OrderBy(t => t.Title);
    }

    /// <summary>
    /// Orders the query by relist status.
    /// </summary>
    internal void ReListStatus()
    {
        Query = OrderBy(t => t.ReListStatus);
    }

    /// <summary>
    /// Orders the query by end list status.
    /// </summary>
    internal void EndListStatus()
    {
        Query = OrderBy(t => t.EndListStatus);
    }

    /// <summary>
    /// Orders the query by relist date and time.
    /// </summary>
    internal void ReListAt()
    {
        Query = OrderBy(t => t.ReListAt);
    }
}
