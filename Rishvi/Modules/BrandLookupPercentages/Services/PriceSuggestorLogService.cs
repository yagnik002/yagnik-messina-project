using Rishvi.Modules.BrandLookupPercentages.Filters;
using Rishvi.Modules.BrandLookupPercentages.ListOrders;
using Rishvi.Modules.BrandLookupPercentages.Models;
using Rishvi.Modules.BrandLookupPercentages.Models.DTOs;

namespace Rishvi.Modules.BrandLookupPercentages.Services;

/// <summary>
/// Service for handling price suggestor log.
/// </summary>
public class PriceSuggestorLogService : IPriceSuggestorLogService
{
    private readonly IRepository<PriceSuggestorLog> _priceSuggestorLogRepository;

    public PriceSuggestorLogService(
        IRepository<PriceSuggestorLog> priceSuggestorLogRepository)
    {
        _priceSuggestorLogRepository = priceSuggestorLogRepository;
    }

    /// <summary>
    /// List price suggestor log.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(PriceSuggestorLogFilterDto dto)
    {
        var filter = dto ?? new PriceSuggestorLogFilterDto();

        var query = _priceSuggestorLogRepository.AsNoTracking();

        query = new PriceSuggestorLogFilter(query, filter)
            .FilteredQuery();
        query = new PriceSuggestorLogListOrder(query, filter)
            .OrderByQuery();

        var data = query.Select(s => new PriceSuggestorLogListDto()
        {
            Id = s.Id,
            Name = s.Name,
            Description = s.Description,
            Status = s.Status,
            CreatedAt = s.CreatedAt,
            NextExecutionDate = s.NextExecutionDate
        });

        var result = await new Result()
            .SetPagingAsync(filter, data.Count());

        result.Data = data
            .ToPaged(result.Paging.Page, result.Paging.Size).ToList();

        return await Task.FromResult(result);
    }
}
