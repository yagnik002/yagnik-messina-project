using Rishvi.Modules.SyncData.Models.DTOs;

namespace Rishvi.Modules.SyncData.ListOrders;

/// <summary>
/// Represents an order for deleting eBay listings.
/// </summary>
/// <typeparam name="DeleteEbayListingDto">The type of the data transfer object for deleting eBay listings.</typeparam>
public class DeleteEbayListingOrder : BaseListOrder<DeleteEbayListingDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DeleteEbayListingOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of <see cref="DeleteEbayListingDto"/>.</param>
    /// <param name="dto">The base filter data transfer object.</param>
    public DeleteEbayListingOrder(IQueryable<DeleteEbayListingDto> query, BaseFilterDto dto) : base(query, dto)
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
    /// Orders the query by error message.
    /// </summary>
    internal void ErrorMsg()
    {
        Query = OrderBy(t => t.ErrorMsg);
    }

    /// <summary>
    /// Orders the query by deletion date.
    /// </summary>
    internal void DeletedAt()
    {
        Query = OrderBy(t => t.DeletedAt);
    }
}
