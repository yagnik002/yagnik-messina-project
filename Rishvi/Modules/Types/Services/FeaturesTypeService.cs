using Rishvi.Modules.AdminUsers.Services;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.DatabaseForms.Models;
using Rishvi.Modules.ErrorLogs.Models;
using Rishvi.Modules.ErrorLogs.Services;
using Rishvi.Modules.Types.CacheManagers;
using Rishvi.Modules.Types.Filters;
using Rishvi.Modules.Types.ListOrders;
using Rishvi.Modules.Types.Models;
using Rishvi.Modules.Types.Models.DTOs;
using Rishvi.Modules.Types.Validators;

using System.Data.Common;

namespace Rishvi.Modules.Types.Services;

/// <summary>
/// Service for handling FeaturesType operations.
/// </summary>
public class FeaturesTypeService : IFeaturesTypeService
{
    private readonly IRepository<FeaturesType> _featuresTypeRepository;
    private readonly IRepository<DatabaseForm> _databaseFormRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly FeaturesTypeCreateValidator _featuresTypeCreateValidator;
    private readonly FeaturesTypeEditValidator _featuresTypeEditValidator;
    private readonly FeaturesTypeDeleteValidator _featuresTypeDeleteValidator;
    private readonly IAdminUserService _adminUserService;
    public readonly ISystemLogService _systemLogService;
    private readonly IdsDtoValidator _idsDtoValidator;
    private readonly ILogger<FeaturesTypeService> _logger;
    private SqlContext _context { get; }
    public FeaturesTypeService(
        ISystemLogService systemLogService,

        IRepository<FeaturesType> featuresTypeRepository,
        IRepository<DatabaseForm> databaseFormRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        FeaturesTypeCreateValidator featuresTypeCreateValidator,
        FeaturesTypeEditValidator featuresTypeEditValidator,
        FeaturesTypeDeleteValidator featuresTypeDeleteValidator,
        IAdminUserService adminUserService, SqlContext context,
        ILogger<FeaturesTypeService> logger,
        IdsDtoValidator idsDtoValidator)
    {
        _systemLogService = systemLogService;
        _featuresTypeRepository = featuresTypeRepository;
        _databaseFormRepository = databaseFormRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _featuresTypeCreateValidator = featuresTypeCreateValidator;
        _featuresTypeEditValidator = featuresTypeEditValidator;
        _featuresTypeDeleteValidator = featuresTypeDeleteValidator;
        _adminUserService = adminUserService;
        _context = context;
        _logger = logger;
        _idsDtoValidator = idsDtoValidator;
    }

    /// <summary>
    /// Lists the FeaturesType.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(FeaturesTypeFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new FeaturesTypeFilterDto();
        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);
        var query = _featuresTypeRepository.AsNoTracking()
            .Where(w => isAdministrator || w.CreatedById == loggedInUserId);

        query = new FeaturesTypeFilter(query, filter).FilteredQuery();
        query = new FeaturesTypeListOrder(query, filter).OrderByQuery();

        var data = query.Select(s => new FeaturesTypeListDto()
        {
            Id = s.Id,
            FeatureName = s.FeatureName,
            CategoryId = s.CategoryId,
            CategoryName = s.Category.BrandName,
            GenderId = s.GenderId,
            GenderText = s.Gender.BrandName,
            EbayCategoryId = s.EbayCategoryId,
            EbayCategoryName = s.EbayCategory.EbayCategoryName,
            CreatedAt = s.CreatedAt,
            CreatedBy = s.CreatedBy.Name
        });

        var result = await new Result().SetPagingAsync(filter, data.Count());

        result.Data = data.ToPaged(result.Paging.Page, result.Paging.Size).ToList();
        return await Task.FromResult(result);
    }

    /// <summary>
    /// Deletes the FeaturesType.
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
                "Validation failed for deleting FeaturesType with Ids: {Ids}, Message: {Message}, Errors: {Errors}",
                dto.Ids, result.Message, result.Errors);

            return result;
        }

        var alreadyUsedFeatureIds = _databaseFormRepository
            .AsNoTracking()
            .Where(a => a.FeaturesTypeId != null && dto.Ids.Contains((Guid)a.FeaturesTypeId))
            .Select(s => s.FeaturesTypeId)
            .ToList();

        if (alreadyUsedFeatureIds.Count != 0)
        {
            var errorMessage = string.Format(Messages.FeaturesType_Delete_Failed, alreadyUsedFeatureIds.Count);
            
            _logger.LogWarning("DeleteAsync failed: {Count} size IDs are already used. Message: {Message}",
                alreadyUsedFeatureIds.Count, errorMessage);
            
            return await (await new Result()
                    .SetDataAsync(false))
                .SetErrorAsync(errorMessage);
        }
        else
        {
            foreach (var id in dto.Ids)
            {
                await _featuresTypeRepository.DeleteAsync(id);
            }

            await _unitOfWork.CommitAsync();

            ClearCache();
            
            var successMessage = string.Format(Messages.Common_Delete_Success, dto.Ids.Count);

            return await (await new Result()
                    .SetDataAsync(true))
                .SetSuccessAsync(successMessage);
        }
    }

    /// <summary>
    /// Edit delete for FeaturesType.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="deleteId"></param>
    /// <returns></returns>
    public async Task<Result> EditDeleteAsync(Guid id, Guid deleteId)
    {
        try
        {
            if (id == Guid.Empty || deleteId == Guid.Empty)
            {
                return await new Result()
                    .SetErrorAsync(Messages.Common_IdRequired);
            }

            DbCommand cmd = _context
                .LoadStoredProc("sp_EditDeleteForFeaturesType")
                .WithSqlParam("@id", id)
                .WithSqlParam("deleteId", deleteId);

            DbHelper.ExecuteStoredProc<dynamic>(cmd);
        }
        catch (Exception ex)
        {
            var errorDetails = ex.InnerException?.Message ?? ex.Message;

            _logger.LogError(ex, "Error occurred in EditDeleteAsync: {ErrorDetails}", errorDetails);
            
            var systemErrorLog = new SystemLog()
            {
                ModuleName = "FeaturesTypeEditDeleteAsync",
                RequestHeader = "",
                RequestJson = "",
                ResponseJson = ex.InnerException.Message + " " + ex.Message,
                Status = "Error",
                IsError = true
            };

            _systemLogService.Create(systemErrorLog);

            return await (await new Result()
                    .SetDataAsync(false))
                .SetErrorAsync(Messages.FeaturesType_EditDelete_Error);
        }
        
        _logger.LogInformation("EditDeleteAsync completed successfully for id: {Id}, deleteId: {DeleteId}", id, deleteId);
        
        return await (await new Result()
                .SetDataAsync(true))
            .SetSuccessAsync(Messages.FeaturesType_EditDelete_Success);
    }

    /// <summary>
    /// Create FeaturesType.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(FeaturesTypeCreateDto dto, IHeaderDictionary header)
    {
        var result = await _featuresTypeCreateValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            _logger.LogWarning("Validation failed for creating FeaturesType with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);
            
            return result;
        }

        var entity = _mapper.Map<FeaturesType>(dto);
        entity.IsActive = true;
        entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);

        await _featuresTypeRepository.AddAsync(entity);

        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.FeaturesType_Create_Success);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Get FeaturesType by Id.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        var entity = await _featuresTypeRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (entity is null)
        {
            _logger.LogWarning("FeaturesType with ID {Id} not found", id);

            return await new Result()
                .SetErrorAsync(Messages.FeaturesType_Get_NotFound);
        }

        var featuresTypeEditDto = _mapper.Map<FeaturesTypeEditDto>(entity);

        return await new Result().SetDataAsync(featuresTypeEditDto);
    }

    /// <summary>
    /// Edit FeaturesType.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(FeaturesTypeEditDto dto)
    {
        dto ??= new FeaturesTypeEditDto();

        var result = await _featuresTypeEditValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            _logger.LogWarning("Validation failed for editing FeaturesType with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);
            
            return result;
        }

        var entity = await _featuresTypeRepository
            .AsNoTracking()
            .FirstAsync(s => s.Id == dto.Id);

        _mapper.Map(dto, entity);
        await _featuresTypeRepository.UpdateAsync(entity);

        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.FeaturesType_Edit_Success);
        return result;
    }

    /// <summary>
    /// Clear cache.
    /// </summary>
    private static void ClearCache()
    {
        FeaturesTypeCacheManager.ClearCache();
    }

    /// <summary>
    /// Get all active features by category and ebay category.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> GetAllActiveFeaturesByCategoryAndEbayCategory(GetFeaturesTypeDto dto)
    {
        var results = _featuresTypeRepository
            .AsNoTracking()
            .Where(w => w.CategoryId == dto.CategoryId
                && w.EbayCategoryId == dto.EbayCategoryId
                && w.GenderId == dto.GenderId
                && w.IsActive)
            .OrderBy(o => o.FeatureName)
            .Select(s => new IdNameDto()
            {
                Id = s.Id,
                Name = s.FeatureName
            }).ToList();

        return await new Result().SetDataAsync(results);
    }
}
