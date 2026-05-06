using Rishvi.Modules.Core.ListOrders;
using Rishvi.Modules.ShopifyProductReport.Models;
using Rishvi.Modules.ShopifyProductReport.Models.DTOs;

namespace Rishvi.Modules.ShopifyProductReport.Filters;

public class ShopifyProcessDataListOrder : BaseListOrder<ShopifyProcessData>
{
    public ShopifyProcessDataListOrder(IQueryable<ShopifyProcessData> query, ShopifyProcessDataFilterDto dto) 
        : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the <see cref="ShopifyProcessDataListDto.ProcessType"/> property.
    /// </summary>
    internal void ProcessType()
    {
        Query = OrderBy(t => t.ProcessType);
    }

    /// <summary>
    /// Orders the query by the <see cref="ShopifyProcessDataListDto.StartDate"/> property.
    /// </summary>
    internal void StartDate()
    {
        Query = OrderBy(t => t.StartDate);
    }

    /// <summary>
    /// Orders the query by the <see cref="ShopifyProcessDataListDto.EndDate"/> property.
    /// </summary>
    internal void EndDate()
    {
        Query = OrderBy(t => t.EndDate);
    }

    /// <summary>
    /// Orders the query by the <see cref="ShopifyProcessDataListDto.TotalProcessedRecords"/> property.
    /// </summary>
    internal void TotalProcessedRecords()
    {
        Query = OrderBy(t => t.TotalProcessedRecords);
    }

    /// <summary>
    /// Orders the query by the <see cref="ShopifyProcessDataListDto.CreatedAt"/> property.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }

    /// <summary>
    /// Orders the query by the <see cref="ShopifyProcessDataListDto.UpdatedAt"/> property.
    /// </summary>
    internal void UpdatedAt()
    {
        Query = OrderBy(t => t.UpdatedAt);
    }
}
