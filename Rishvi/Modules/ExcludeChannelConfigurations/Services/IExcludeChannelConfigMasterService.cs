using Rishvi.Modules.ExcludeChannelConfigurations.Models.DTOs;

namespace Rishvi.Modules.ExcludeChannelConfigurations.Services;

/// <summary>
/// Service for managing exclude channel configurations
/// </summary>
public interface IExcludeChannelConfigMasterService
{
    Task<Result> GetAllExcludeChannelsAsync();
    
    Task<Result> GetExcludeChannelConfigByIdAsync(
        Guid id);
    
    Task<Result> AddUpdateExcludeChannels(
        ExcludeChannelConfigMasterCreateDto dto);
    
}
