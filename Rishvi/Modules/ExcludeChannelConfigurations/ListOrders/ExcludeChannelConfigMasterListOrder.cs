using Rishvi.Modules.ExcludeChannelConfigurations.Models;

namespace Rishvi.Modules.ExcludeChannelConfigurations.ListOrders;

/// <summary>
/// Represents a list order for ExcludeChannelConfigMaster entities.
/// </summary>
/// <param name="query">The queryable collection of ExcludeChannelConfigMaster entities.</param>
/// <param name="dto">The filter criteria used to order the entities.</param>
public class ExcludeChannelConfigMasterListOrder : BaseListOrder<ExcludeChannelConfigMaster>
{
    public ExcludeChannelConfigMasterListOrder(IQueryable<ExcludeChannelConfigMaster> query, BaseFilterDto dto) : base(query, dto)
    {
    }
}
