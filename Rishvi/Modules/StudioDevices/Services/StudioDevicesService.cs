using Rishvi.Modules.AdminUsers.Services;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.Reasons.Models;
using Rishvi.Modules.StudioDevices.CacheManagers;
using Rishvi.Modules.StudioDevices.Filters;
using Rishvi.Modules.StudioDevices.ListOrders;
using Rishvi.Modules.StudioDevices.Models;
using Rishvi.Modules.StudioDevices.Models.DTOs;
using Rishvi.Modules.StudioDevices.Validators;

namespace Rishvi.Modules.StudioDevices.Services;

/// <summary>
/// Represents a service for Studio device entities.
/// </summary>
public class StudioDevicesService : IStudioDevicesService
{
    private readonly IRepository<StudioDevice> _repository;
    private readonly IUnitOfWork _unitOfWork;

    private readonly IMapper _mapper;

    private readonly IAdminUserService _adminUserService;

    private readonly StudioDevicesCreateValidator _studioDevicesCreateValidator;
    private readonly StudioDevicesEditValidator _studioDevicesEditValidator;
    private readonly StudioDevicesDeleteValidator _studioDevicesDeleteValidator;
    private readonly IdsDtoValidator _idsDtoValidator;
    private readonly ILogger<StudioDevicesService> _logger;

    public StudioDevicesService(
        IRepository<StudioDevice> repository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IAdminUserService adminUserService,
        StudioDevicesCreateValidator studioDevicesCreateValidator,
        StudioDevicesEditValidator studioDevicesEditValidator,
        StudioDevicesDeleteValidator studioDevicesDeleteValidator,
        ILogger<StudioDevicesService> logger,
        IdsDtoValidator idsDtoValidator)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;

        _mapper = mapper;

        _adminUserService = adminUserService;

        _studioDevicesCreateValidator = studioDevicesCreateValidator;
        _studioDevicesEditValidator = studioDevicesEditValidator;
        _studioDevicesDeleteValidator = studioDevicesDeleteValidator;
        _logger = logger;
        _idsDtoValidator = idsDtoValidator;
    }

    /// <summary>
    /// Lists all studio Devices
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(
        StudioDevicesFilterDto dto,
        IHeaderDictionary header)
    {
        var filter = dto ?? new StudioDevicesFilterDto();

        var loggedInUserId = DeserializeToken
            .GetLoggedInUserId(header);

        var isAdministrator = await _adminUserService
            .Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _repository
            .AsNoTracking()
            .Include(t => t.Studio)
            .Include(t => t.Device)
            .Where(w => isAdministrator || w.CreatedById == loggedInUserId)
            .Select(t => new StudioDevicesListDto()
            {
                Id = t.Id,
                StudioId = t.StudioId,
                StudioName = t.Studio.BrandName,
                DeviceId = t.DeviceId,
                DeviceName = t.Device.DeviceId,
                CreatedById = t.CreatedById,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
            });

        query = new StudioDevicesFilter(query, filter)
            .FilteredQuery();

        query = new StudioDevicesListOrder(query, filter)
            .OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size)
            .ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Get studio Devices by id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        var entity = await _repository
            .AsNoTracking()
            .Include(t => t.Studio)
            .Include(t => t.Device)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (entity is null)
        {
            _logger.LogWarning("Studio Devices with ID {Id} not found", id);

            return await new Result()
                .SetErrorAsync(Messages.StudioDevices_Get_NotFound);
        }

        var studioDevices = _mapper.Map<StudioDevicesGetByIdDto>(entity);

        return await new Result()
            .SetDataAsync(studioDevices);
    }

    /// <summary>
    /// Get studioDevices by id
    /// </summary>
    /// <param name="deviceId"></param>
    /// <returns></returns>
    public async Task<Result> ByDeviceIdAsync(string deviceId)
    {
        var entity = await _repository
            .AsNoTracking()
            .Include(t => t.Studio)
            .Include(t => t.Device)
            .FirstOrDefaultAsync(s => s.Device.DeviceId == deviceId);

        if (entity is null)
        {
            _logger.LogWarning("Studio Devices with ID {DeviceId} not found", deviceId);

            return await new Result()
                .SetErrorAsync(Messages.StudioDevices_Get_NotFound);
        }

        var studioDevicesDto = _mapper.Map<StudioDevicesGetByIdDto>(entity);

        return await new Result()
            .SetDataAsync(studioDevicesDto);
    }

    /// <summary>
    /// Get all studioDevices
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetAllStudioDevicesAsync()
    {
        var studioDevices = await _repository
            .AsNoTracking()
            .Include(t => t.Studio)
            .Include(t => t.Device)
            .Select(t => new StudioDevicesListDto()
            {
                Id = t.Id,
                StudioId = t.StudioId,
                StudioName = t.Studio.BrandName,
                DeviceId = t.DeviceId,
                DeviceName = t.Device.DeviceId,
                CreatedById = t.CreatedById,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
            })
            .ToListAsync();

        var result = await new Result()
            .SetDataAsync(studioDevices);

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Creates a new studioDevices
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(
        StudioDevicesCreateDto dto,
        IHeaderDictionary header)
    {
        var result = await _studioDevicesCreateValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            _logger.LogWarning("Validation failed for creating Studio Devices with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);
            return result;
        }

        var entity = _mapper.Map<StudioDevice>(dto);
        entity.CreatedAt = DateTime.Now;
        entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);

        await _repository
            .AddAsync(entity);

        await _unitOfWork
            .CommitAsync();

        await result
            .SetIdAsync(entity.Id);

        await result
            .SetSuccessAsync(Messages.StudioDevices_Create_Success);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Edits an existing studioDevices
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(StudioDevicesEditDto dto)
    {
        dto ??= new StudioDevicesEditDto();

        var result = await _studioDevicesEditValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            _logger.LogWarning("Validation failed for editing Studio Devices with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);

            return result;
        }

        var entity = await _repository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == dto.Id);

        if (entity is null)
        {
            _logger.LogWarning("Entity not found or provided Id '{DeviceId}' is invalid.", dto.Id);

            return await new Result()
                .SetErrorAsync(Messages.Common_IdRequired);
        }

        _mapper.Map(dto, entity);
        entity.UpdatedAt = DateTime.Now;

        await _repository
            .UpdateAsync(entity);

        await _unitOfWork
            .CommitAsync();

        await result
            .SetIdAsync(entity.Id);

        await result
            .SetSuccessAsync(Messages.StudioDevices_Edit_Success);

        return result;
    }

    /// <summary>
    /// Deletes studioDevices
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
                "Validation failed for deleting studioDevices with Ids: {Ids}, Message: {Message}, Errors: {Errors}",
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
        StudioDevicesCacheManager.ClearCache();
    }
}
