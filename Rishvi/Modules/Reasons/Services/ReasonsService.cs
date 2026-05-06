using Rishvi.Modules.AdminUsers.Services;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.Notes.CacheManagers;
using Rishvi.Modules.Reasons.Filters;
using Rishvi.Modules.Reasons.ListOrders;
using Rishvi.Modules.Reasons.Models;
using Rishvi.Modules.Reasons.Models.DTOs;
using Rishvi.Modules.Reasons.Validators;

namespace Rishvi.Modules.Reasons.Services;

/// <summary>
/// Represents a service for Reasons entities.
/// </summary>
public class ReasonsService : IReasonsService
{
    private readonly IRepository<Reason> _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    private readonly IAdminUserService _adminUserService;

    private readonly ReasonsCreateValidator _reasonsCreateValidator;
    private readonly ReasonsEditValidator _reasonsEditValidator;
    private readonly ReasonsDeleteValidator _reasonsDeleteValidator;
    private readonly ILogger<ReasonsService> _logger;

    public ReasonsService(
        IRepository<Reason> repository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IAdminUserService adminUserService,
        ReasonsCreateValidator reasonsCreateValidator,
        ReasonsEditValidator reasonsEditValidator,
        ReasonsDeleteValidator reasonsDeleteValidator,
        ILogger<ReasonsService> logger)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _logger = logger;
        _mapper = mapper;

        _adminUserService = adminUserService;

        _reasonsCreateValidator = reasonsCreateValidator;
        _reasonsEditValidator = reasonsEditValidator;
        _reasonsDeleteValidator = reasonsDeleteValidator;
    }

    /// <summary>
    /// Lists all reasons
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(
        ReasonsFilterDto dto,
        IHeaderDictionary header)
    {
        var filter = dto ?? new ReasonsFilterDto();

        var loggedInUserId = DeserializeToken
            .GetLoggedInUserId(header);

        var isAdministrator = await _adminUserService
            .Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _repository
            .AsNoTracking()
            .Where(w => isAdministrator || w.CreatedById == loggedInUserId)
            .Select(t => new ReasonsListDto()
            {
                Id = t.Id,
                Reason = t.ReasonName,
                CreatedById = t.CreatedById,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
            });

        query = new ReasonsFilter(query, filter)
            .FilteredQuery();

        query = new ReasonsListOrder(query, filter)
            .OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size)
            .ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Get reason by id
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
            _logger.LogWarning("Reason with ID {Id} not found.", id);

            return await new Result()
                .SetErrorAsync(Messages.Reasons_Get_NotFound);
        }

        var reasonDto = _mapper.Map<ReasonsGetByIdDto>(entity);

        return await new Result()
            .SetDataAsync(reasonDto);
    }

    /// <summary>
    /// Get all reasons
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetAllReasonsAsync()
    {
        var reasons = await _repository
            .AsNoTracking()
            .Select(t => new ReasonsListDto()
            {
                Id = t.Id,
                Reason = t.ReasonName,
                CreatedById = t.CreatedById,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
            })
            .ToListAsync();

        var result = await new Result()
            .SetDataAsync(reasons);

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Creates a new reason
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(
        ReasonsCreateDto dto,
        IHeaderDictionary header)
    {
        var result = await _reasonsCreateValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            _logger.LogWarning("Validation failed for creating Reason with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);

            return result;
        }

        var entity = _mapper.Map<Reason>(dto);
        entity.CreatedAt = DateTime.Now;
        entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);

        await _repository
            .AddAsync(entity);

        await _unitOfWork
            .CommitAsync();

        await result
            .SetIdAsync(entity.Id);

        await result
            .SetSuccessAsync(Messages.Reasons_Create_Success);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Edits an existing reason
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(ReasonsEditDto dto)
    {
        dto ??= new ReasonsEditDto();

        var result = await _reasonsEditValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            _logger.LogWarning("Validation failed for editing Reason with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);
            return result;
        }

        var entity = await _repository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == dto.Id);

        if (entity is null)
        {
            _logger.LogWarning("Reason with ID {Id} not found.", dto.Id);

            return await new Result()
                .SetErrorAsync(Messages.Reasons_Get_NotFound);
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
            .SetSuccessAsync(Messages.Reasons_Edit_Success);

        return result;
    }

    /// <summary>
    /// Deletes reasons
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> DeleteAsync(IdsDto dto)
    {
        if (dto == null || dto.Ids.Count == 0)
        {
            return await new Result()
                .SetErrorAsync(Messages.Common_Delete_IdNotProvided);
        }

        var result = await _reasonsDeleteValidator
            .ValidateResultAsync(dto?.Ids);

        if (!result.Success)
        {
            _logger.LogWarning(
                "Validation failed for deleting Reasons with Ids: {Ids}, Message: {Message}, Errors: {Errors}",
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
        NotesCacheManager.ClearCache();
    }
}
