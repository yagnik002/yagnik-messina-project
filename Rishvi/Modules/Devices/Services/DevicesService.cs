using Rishvi.Modules.AdminUsers.Services;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.Devices.CacheManagers;
using Rishvi.Modules.Devices.Filters;
using Rishvi.Modules.Devices.ListOrders;
using Rishvi.Modules.Devices.Models;
using Rishvi.Modules.Devices.Models.DTOs;
using Rishvi.Modules.Devices.Validators;

namespace Rishvi.Modules.Devices.Services;

/// <summary>
/// Represents a service for device entities.
/// </summary>
public class DevicesService : IDevicesService
{
    private readonly IRepository<Device> _repository;
    private readonly IUnitOfWork _unitOfWork;

    private readonly IMapper _mapper;

    private readonly IAdminUserService _adminUserService;

    private readonly DevicesCreateValidator _devicesCreateValidator;
    private readonly DevicesDeleteValidator _devicesDeleteValidator;
    
    private readonly IdsDtoValidator _idsDtoValidator;
    private readonly ILogger<DevicesService> _logger;

    public DevicesService(
        IRepository<Device> repository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IAdminUserService adminUserService,
        DevicesCreateValidator devicesCreateValidator,
        DevicesDeleteValidator devicesDeleteValidator,
        ILogger<DevicesService> logger,
        IdsDtoValidator idsDtoValidator)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;

        _mapper = mapper;

        _adminUserService = adminUserService;

        _devicesCreateValidator = devicesCreateValidator;
        _devicesDeleteValidator = devicesDeleteValidator;
        _logger = logger;
        _idsDtoValidator = idsDtoValidator;
    }

    /// <summary>
    /// Lists all devices
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(
        DevicesFilterDto dto,
        IHeaderDictionary header)
    {
        var filter = dto ?? new DevicesFilterDto();

        var loggedInUserId = DeserializeToken
            .GetLoggedInUserId(header);

        var isAdministrator = await _adminUserService
            .Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _repository
            .AsNoTracking()
            .Where(w => isAdministrator || w.CreatedById == loggedInUserId)
            .Select(t => new DevicesListDto()
            {
                Id = t.Id,
                DeviceId = t.DeviceId,
                CreatedById = t.CreatedById,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
            });

        query = new DevicesFilter(query, filter)
            .FilteredQuery();

        query = new DevicesListOrder(query, filter)
            .OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size)
            .ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Get device by id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        var entity = await _repository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (entity is null)
        {
            _logger.LogWarning("Device with ID {Id} not found", id);
            
            return await new Result()
                .SetErrorAsync(Messages.Devices_Get_NotFound);
        }

        var deviceDto = _mapper.Map<DevicesGetByIdDto>(entity);

        return await new Result()
            .SetDataAsync(deviceDto);
    }

    /// <summary>
    /// Get all devices
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetAllDevicesAsync()
    {
        var devices = await _repository
            .AsNoTracking()
            .Select(t => new DevicesListDto()
            {
                Id = t.Id,
                DeviceId = t.DeviceId,
                CreatedById = t.CreatedById,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
            })
            .ToListAsync();

        var result = await new Result()
            .SetDataAsync(devices);

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Creates a new device
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(
        DevicesCreateDto dto,
        IHeaderDictionary header)
    {
        var result = await _devicesCreateValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            _logger.LogWarning("Validation failed for creating Device with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);
            
            return result;
        }

        var entity = _mapper.Map<Device>(dto);
        entity.CreatedAt = DateTime.Now;
        entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);

        await _repository
            .AddAsync(entity);

        await _unitOfWork
            .CommitAsync();

        await result
            .SetIdAsync(entity.Id);

        await result
            .SetSuccessAsync(Messages.Devices_Create_Success);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Deletes devices
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> DeleteAsync(IdsDto dto)
    {
        var result = await _idsDtoValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            _logger.LogWarning(
                "Validation failed for deleting Device with Ids: {Ids}, Message: {Message}, Errors: {Errors}",
                dto.Ids, result.Message, result.Errors);

            return result;
        }

        foreach (var id in dto.Ids)
        {
            await _repository
                .DeleteAsync(id);
        }

        await _unitOfWork
            .CommitAsync();

        ClearCache();
        
        var successMessage = string.Format(Messages.Common_Delete_Success, dto.Ids.Count);

        return await new Result()
            .SetData(true)
            .SetSuccessAsync(successMessage);
    }

    /// <summary>
    /// Clear cache
    /// </summary>
    private static void ClearCache()
    {
        DevicesCacheManager.ClearCache();
    }
}
