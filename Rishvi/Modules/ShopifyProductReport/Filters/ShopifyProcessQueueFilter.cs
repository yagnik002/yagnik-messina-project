using Rishvi.Modules.Core.Filters;
using Rishvi.Modules.ShopifyProductReport.Models;
using Rishvi.Modules.ShopifyProductReport.Models.DTOs;

namespace Rishvi.Modules.ShopifyProductReport.Filters;

public class ShopifyProcessQueueFilter : BaseFilter<ShopifyProcessQueue, ShopifyProcessQueueFilterDto>
{
    public ShopifyProcessQueueFilter(IQueryable<ShopifyProcessQueue> query, ShopifyProcessQueueFilterDto dto) 
        : base(query, dto)
    {
    }

    /// <summary>
    /// Filters the query based on the <see cref="ShopifyProcessQueue.TaskType"/> property.
    /// </summary>
    internal void TaskType()
    {
        if (!string.IsNullOrEmpty(Dto.TaskType))
        {
            Query = Query.Where(w => w.TaskType.Contains(Dto.TaskType));
        }
    }

    /// <summary>
    /// Filters the query based on the <see cref="ShopifyProcessQueue.TaskStatus"/> property.
    /// </summary>
    internal void TaskStatus()
    {
        if (!string.IsNullOrEmpty(Dto.TaskStatus))
        {
            Query = Query.Where(w => w.TaskStatus.Contains(Dto.TaskStatus));
        }
    }

    /// <summary>
    /// Filters the query based on the <see cref="ShopifyProcessQueue.CreatedAt"/> property to include entities with created date from the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        if (Dto.FromCreatedAt.HasValue)
        {
            Query = Query.Where(w => w.CreatedAt.Date >= Dto.FromCreatedAt.Value.Date);
        }
    }

    /// <summary>
    /// Filters the query based on the <see cref="ShopifyProcessQueue.CreatedAt"/> property to include entities with created date up to the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        if (Dto.ToCreatedAt.HasValue)
        {
            Query = Query.Where(w => w.CreatedAt.Date <= Dto.ToCreatedAt.Value.Date);
        }
    }
}
