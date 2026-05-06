using Rishvi.Modules.Core.Filters;
using Rishvi.Modules.ShopifyProductReport.Models;
using Rishvi.Modules.ShopifyProductReport.Models.DTOs;

namespace Rishvi.Modules.ShopifyProductReport.Filters;

public class ShopifyProcessDataFilter : BaseFilter<ShopifyProcessData, ShopifyProcessDataFilterDto>
{
    public ShopifyProcessDataFilter(IQueryable<ShopifyProcessData> query, ShopifyProcessDataFilterDto dto) 
        : base(query, dto)
    {
    }

    /// <summary>
    /// Filters the query based on the <see cref="ShopifyProcessData.ProcessType"/> property.
    /// </summary>
    internal void ProcessType()
    {
        if (!string.IsNullOrEmpty(Dto.ProcessType))
        {
            Query = Query.Where(w => w.ProcessType.Contains(Dto.ProcessType));
        }
    }

    /// <summary>
    /// Filters the query based on the <see cref="ShopifyProcessData.StartDate"/> property to include entities with start date from the specified date.
    /// </summary>
    internal void StartDate()
    {
        if (Dto.StartDate.HasValue)
        {
            Query = Query.Where(w => w.StartDate.Date >= Dto.StartDate.Value.Date);
        }
    }

    /// <summary>
    /// Filters the query based on the <see cref="ShopifyProcessData.EndDate"/> property to include entities with end date up to the specified date.
    /// </summary>
    internal void EndDate()
    {
        if (Dto.EndDate.HasValue)
        {
            Query = Query.Where(w => w.EndDate.Date <= Dto.EndDate.Value.Date);
        }
    }
}
