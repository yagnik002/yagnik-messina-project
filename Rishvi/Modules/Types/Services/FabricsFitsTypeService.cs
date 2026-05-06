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
/// Service for handling FabricsFitsType related operations
/// </summary>
public class FabricsFitsTypeService : IFabricsFitsTypeService
{
    private readonly IRepository<FabricsFitsType> _fabricsFitsTypeRepository;
    private readonly IRepository<DatabaseForm> _databaseFormRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly FabricsFitsTypeCreateValidator _fabricsFitsTypeCreateValidator;
    private readonly FabricsFitsTypeEditValidator _fabricsFitsTypeEditValidator;
    private readonly FabricsFitsTypeDeleteValidator _fabricsFitsTypeDeleteValidator;
    private readonly IAdminUserService _adminUserService;
    public readonly ISystemLogService _systemLogService;
    private readonly IdsDtoValidator _idsDtoValidator;
    private readonly ILogger<FabricsFitsTypeService> _logger;
    private SqlContext _context { get; }

    public FabricsFitsTypeService(
        ISystemLogService systemLogService,
        IRepository<FabricsFitsType> fabricsFitsTypeRepository,
        IRepository<DatabaseForm> databaseFormRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        FabricsFitsTypeCreateValidator fabricsFitsTypeCreateValidator,
        FabricsFitsTypeEditValidator fabricsFitsTypeEditValidator,
        FabricsFitsTypeDeleteValidator fabricsFitsTypeDeleteValidator,
        IAdminUserService adminUserService,
        SqlContext context,
        ILogger<FabricsFitsTypeService> logger,
        IdsDtoValidator idsDtoValidator)
    {
        _systemLogService = systemLogService;
        _fabricsFitsTypeRepository = fabricsFitsTypeRepository;
        _databaseFormRepository = databaseFormRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _fabricsFitsTypeCreateValidator = fabricsFitsTypeCreateValidator;
        _fabricsFitsTypeEditValidator = fabricsFitsTypeEditValidator;
        _fabricsFitsTypeDeleteValidator = fabricsFitsTypeDeleteValidator;
        _adminUserService = adminUserService;
        _context = context;
        _logger = logger;
        _idsDtoValidator = idsDtoValidator;
    }

    /// <summary>
    /// Get list of FabricsFitsType
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(FabricsFitsTypeFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new FabricsFitsTypeFilterDto();

        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        bool isAdministrator = await _adminUserService
            .Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _fabricsFitsTypeRepository
            .AsNoTracking()
            .Where(w => isAdministrator || w.CreatedById == loggedInUserId);

        query = new FabricsFitsTypeFilter(query, filter).FilteredQuery();
        query = new FabricsFitsTypeListOrder(query, filter).OrderByQuery();

        var data = query.Select(s => new FabricsFitsTypeListDto()
        {
            Id = s.Id,
            FabricsFitsName = s.FabricsFitsName,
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
    /// Delete FabricsFitsType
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
                "Validation failed for deleting FabricsFitsType with Ids: {Ids}, Message: {Message}, Errors: {Errors}",
                dto.Ids, result.Message, result.Errors);

            return result;
        }

        var alreadyUsedFabricIds = _databaseFormRepository
            .AsNoTracking()
            .Where(a => a.FabricsFitsTypeId != null && dto.Ids.Contains((Guid)a.FabricsFitsTypeId))
            .Select(s => s.FabricsFitsTypeId)
            .ToList();


        if (alreadyUsedFabricIds.Count != 0)
        {
            var errorMessage = string.Format(Messages.FabricsFitsType_Delete_Failed, alreadyUsedFabricIds.Count);
            
            _logger.LogWarning("DeleteAsync failed: {Count} FabricsFitsType IDs are already used. Message: {Message}",
                alreadyUsedFabricIds.Count, errorMessage);
            
            return await (await new Result()
                    .SetDataAsync(false))
                .SetErrorAsync(errorMessage);
        }
        else
        {
            foreach (var id in dto.Ids)
            {
                await _fabricsFitsTypeRepository.DeleteAsync(id);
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
    /// Edit Delete FabricsFitsType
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
                .LoadStoredProc("sp_EditDeleteForFeaturesFitType")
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
                ModuleName = "FabricsEditDeleteAsync",
                RequestHeader = "",
                RequestJson = "",
                ResponseJson = ex.InnerException.Message + " " + ex.Message,
                Status = "Error",
                IsError = true
            };

            _systemLogService.Create(systemErrorLog);

            return await (await new Result()
                    .SetDataAsync(false))
                .SetErrorAsync(Messages.FabricsFitsType_EditDelete_Error);
        }
        
        _logger.LogInformation("EditDeleteAsync completed successfully for id: {Id}, deleteId: {DeleteId}", id, deleteId);
        return await (await new Result()
                .SetDataAsync(true))
            .SetSuccessAsync(Messages.FabricsFitsType_EditDelete_Success);
    }

    /// <summary>
    /// Create FabricsFitsType
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(FabricsFitsTypeCreateDto dto, IHeaderDictionary header)
    {
        var result = await _fabricsFitsTypeCreateValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            _logger.LogWarning("Validation failed for creating FabricsFitsType with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);
            
            return result;
        }

        var entity = _mapper.Map<FabricsFitsType>(dto);
        entity.IsActive = true;
        entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);

        await _fabricsFitsTypeRepository.AddAsync(entity);

        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.FabricsFitsType_Create_Success);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Get FabricsFitsType by Id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        var entity = await _fabricsFitsTypeRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (entity == null)
        {
            _logger.LogWarning("FabricsFitsType with ID {Id} not found", id);

            return await new Result()
                .SetErrorAsync(Messages.FabricsFitsType_Get_NotFound);
        }

        var fabricsFitsTypeEditDto = _mapper.Map<FabricsFitsTypeEditDto>(entity);

        return await new Result()
            .SetDataAsync(fabricsFitsTypeEditDto);
    }
    
    /// <summary>
    /// Edit FabricsFitsType
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(FabricsFitsTypeEditDto dto)
    {
        dto ??= new FabricsFitsTypeEditDto();

        var result = await _fabricsFitsTypeEditValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            _logger.LogWarning("Validation failed for editing FabricsFitsType with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);
            
            return result;
        }

        var entity = await _fabricsFitsTypeRepository
            .AsNoTracking()
            .FirstAsync(s => s.Id == dto.Id);

        _mapper.Map(dto, entity);

        await _fabricsFitsTypeRepository.UpdateAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.FabricsFitsType_Edit_Success);

        return result;
    }

    /// <summary>
    /// Clear cache
    /// </summary>
    private static void ClearCache()
    {
        FabricsFitsTypeCacheManager.ClearCache();
    }

    /// <summary>
    /// Get all active FabricsFits by category and ebay category
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> GetAllActiveFabricsFitsByCategoryAndEbayCategory(GetFabricsFitsTypeDto dto)
    {
        var results = _fabricsFitsTypeRepository
            .AsNoTracking()
            .Where(w => w.CategoryId == dto.CategoryId
                && w.EbayCategoryId == dto.EbayCategoryId
                && w.GenderId == dto.GenderId
                && w.IsActive)
            .OrderBy(o => o.FabricsFitsName)
            .Select(s => new IdNameDto()
            {
                Id = s.Id,
                Name = s.FabricsFitsName
            }).ToList();

        return await new Result().SetDataAsync(results);
    }
}
