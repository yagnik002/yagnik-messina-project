using Rishvi.Modules.SyncData.Models.DTOs;

namespace Rishvi.Modules.SyncData.ListOrders;

/// <summary>
/// Represents an order listing for Shopify and eBay.
/// </summary>
/// <typeparam name="ShopifyAndEbayListingDto">The type of the listing DTO.</typeparam>
public class ShopifyAndEbayListingOrder : BaseListOrder<ShopifyAndEbayListingDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ShopifyAndEbayListingOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of Shopify and eBay listing DTOs.</param>
    /// <param name="dto">The base filter DTO.</param>
    public ShopifyAndEbayListingOrder(IQueryable<ShopifyAndEbayListingDto> query, BaseFilterDto dto) : base(query, dto)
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
    /// Orders the query by ItemID.
    /// </summary>
    internal void ItemID()
    {
        Query = OrderBy(t => t.ItemID);
    }

    /// <summary>
    /// Orders the query by Title.
    /// </summary>
    internal void Title()
    {
        Query = OrderBy(t => t.Title);
    }

    /// <summary>
    /// Orders the query by Quantity.
    /// </summary>
    internal void Quantity()
    {
        Query = OrderBy(t => t.Quantity);
    }

    /// <summary>
    /// Orders the query by CreatedAt.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
