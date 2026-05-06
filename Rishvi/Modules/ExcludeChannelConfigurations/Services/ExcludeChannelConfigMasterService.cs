using Rishvi.Modules.ExcludeChannelConfigurations.CacheManagers;
using Rishvi.Modules.ExcludeChannelConfigurations.Models;
using Rishvi.Modules.ExcludeChannelConfigurations.Models.DTOs;

namespace Rishvi.Modules.ExcludeChannelConfigurations.Services;

/// <summary>
/// Service for managing exclude channel configurations
/// </summary>
public class ExcludeChannelConfigMasterService : IExcludeChannelConfigMasterService
{
    private readonly IRepository<ExcludeChannelConfigMaster> _excludeChannelConfigMasterRepository;
    private readonly IRepository<ExcludeChannelConfig> _excludeChannelConfigRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ExcludeChannelConfigMasterService(
        IRepository<ExcludeChannelConfig> excludeChannelConfigRepository,
        IRepository<ExcludeChannelConfigMaster> excludeChannelConfigMasterRepository,
        IUnitOfWork unitOfWork)
    {
        _excludeChannelConfigMasterRepository = excludeChannelConfigMasterRepository;
        _excludeChannelConfigRepository = excludeChannelConfigRepository;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Get all exclude channels
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetAllExcludeChannelsAsync()
    {

        var excludeChannels = _excludeChannelConfigMasterRepository
            .AsNoTracking()
            .Select(s => new ExcludeChannelConfigMasterListDto()
            {
                Id = s.Id,
                ChannelName = s.ChannelName
            }).ToList();

        if (excludeChannels == null || excludeChannels.Count == 0)
            return await new Result()
                .SetErrorAsync(Messages.RecordNotFound);

        return await new Result()
            .SetDataAsync(excludeChannels);
    }


    /// <summary>
    /// Add or update exclude channels
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> AddUpdateExcludeChannels(ExcludeChannelConfigMasterCreateDto dto)
    {
        if (dto == null || dto.ExcludeChannelConfigMasterId == Guid.Empty)
            return await new Result()
                .SetErrorAsync("Invalid request");

        var excludeChannel = await _excludeChannelConfigMasterRepository
            .AsNoTracking()
            .Where(w => w.Id == dto.ExcludeChannelConfigMasterId)
            .FirstOrDefaultAsync();

        if (excludeChannel == null)
        {
            return await new Result()
                .SetErrorAsync("Invalid exclude channel Id");
        }

        var detail = _excludeChannelConfigRepository
            .AsNoTracking()
            .Where(w => w.ExcludeChannelConfigMasterId == dto.ExcludeChannelConfigMasterId)
            .Select(s => s.Id)
            .ToList();

        foreach (var id in detail)
        {
            await _excludeChannelConfigRepository.DeleteAsync(id);
        }

        foreach (var item in dto.excludeChannelsConfigDto)
        {
            var entity = new ExcludeChannelConfig()
            {
                ExcludeChannelConfigMasterId = dto.ExcludeChannelConfigMasterId,
                ExcludeCharacter = item.ExcludeCharacter,
                IsActive = item.IsActive,
                CreatedAt = DateTime.Now
            };

            await _excludeChannelConfigRepository.AddAsync(entity);
        }

        await _unitOfWork.CommitAsync();

        return await new Result()
            .SetSuccessAsync(Messages.RecordSaved);
    }

    /// <summary>
    /// Get exclude channel config by id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> GetExcludeChannelConfigByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
            return await new Result()
                .SetErrorAsync(Messages.SelectAtLeastOneItemFromList);

        var excludeChannels = _excludeChannelConfigRepository
            .AsNoTracking()
            .Where(w => w.ExcludeChannelConfigMasterId == id)
            .Select(s => new ExcludeChannelConfigsListDto()
            {
                ExcludeCharacter = s.ExcludeCharacter,
                CreatedAt = s.CreatedAt,
                IsActive = s.IsActive

            }).ToList();

        return await new Result()
            .SetDataAsync(excludeChannels);
    }
}
