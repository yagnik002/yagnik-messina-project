using Rishvi.Modules.Core.ListOrders;
using Rishvi.Modules.ShopifyProductReport.Models;
using Rishvi.Modules.ShopifyProductReport.Models.DTOs;

namespace Rishvi.Modules.ShopifyProductReport.Filters;

public class ShopifyProcessQueueListOrder : BaseListOrder<ShopifyProcessQueue>
{
    public ShopifyProcessQueueListOrder(IQueryable<ShopifyProcessQueue> query, ShopifyProcessQueueFilterDto dto) 
        : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the <see cref="ShopifyProcessQueueListDto.TaskType"/> property.
    /// </summary>
    internal void TaskType()
    {
        Query = OrderBy(t => t.TaskType);
    }

    /// <summary>
    /// Orders the query by the <see cref="ShopifyProcessQueueListDto.TaskStatus"/> property.
    /// </summary>
    internal void TaskStatus()
    {
        Query = OrderBy(t => t.TaskStatus);
    }

    /// <summary>
    /// Orders the query by the <see cref="ShopifyProcessQueueListDto.Priority"/> property.
    /// </summary>
    internal void Priority()
    {
        Query = OrderBy(t => t.Priority);
    }

    /// <summary>
    /// Orders the query by the <see cref="ShopifyProcessQueueListDto.RetryCount"/> property.
    /// </summary>
    internal void RetryCount()
    {
        Query = OrderBy(t => t.RetryCount);
    }

    /// <summary>
    /// Orders the query by the <see cref="ShopifyProcessQueueListDto.CreatedAt"/> property.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }

    /// <summary>
    /// Orders the query by the <see cref="ShopifyProcessQueueListDto.UpdatedAt"/> property.
    /// </summary>
    internal void UpdatedAt()
    {
        Query = OrderBy(t => t.UpdatedAt);
    }
}
