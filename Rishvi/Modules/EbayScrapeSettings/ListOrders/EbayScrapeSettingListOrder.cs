using Rishvi.Modules.EbayScrapeSettings.Models.DTOs;

namespace Rishvi.Modules.EbayScrapeSettings.ListOrders;

/// <summary>
/// Represents a list order for EbayScrapeSettingListDto entities.
/// </summary>
/// <remarks>
/// This class inherits from <see cref="BaseListOrder{EbayScrapeSettingListDto}"/> and provides functionality to order EbayScrapeSettingListDto entities.
/// </remarks>
public class EbayScrapeSettingListOrder : BaseListOrder<EbayScrapeSettingListDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EbayScrapeSettingListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of EbayScrapeSettingListDto entities.</param>
    /// <param name="dto">The filter data transfer object.</param>
    public EbayScrapeSettingListOrder(IQueryable<EbayScrapeSettingListDto> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the ProductSearchText property of EbayScrapeSettingListDto.
    /// </summary>
    internal void ProductSearchText()
    {
        Query = OrderBy(t => t.ProductSearchText);
    }

    /// <summary>
    /// Orders the query by the NoOfRecordsSave property of EbayScrapeSettingListDto.
    /// </summary>
    internal void NoOfRecordsSave()
    {
        Query = OrderBy(t => t.NoOfRecordsSave);
    }

    /// <summary>
    /// Orders the query by the CreatedBy property of EbayScrapeSettingListDto.
    /// </summary>
    internal void AddedBy()
    {
        Query = OrderBy(t => t.CreatedBy);
    }

    /// <summary>
    /// Orders the query by the CreatedAt property of EbayScrapeSettingListDto.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
