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
/// Service responsible for managing item types.
/// </summary>
public class ItemTypeService : IItemTypeService
{
    private readonly IRepository<ItemType> _itemTypeRepository;
    private readonly IRepository<DatabaseForm> _databaseFormRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ItemTypeCreateValidator _itemTypeCreateValidator;
    private readonly ItemTypeEditValidator _itemTypeEditValidator;
    private readonly ItemTypeDeleteValidator _itemTypeDeleteValidator;
    private readonly IAdminUserService _adminUserService;
    public readonly ISystemLogService _systemLogService;
    private readonly IdsDtoValidator _idsDtoValidator;
    private readonly ILogger<ItemTypeService> _logger;
    private SqlContext _context { get; }
    public ItemTypeService(
        ISystemLogService systemLogService,

        IRepository<ItemType> itemTypeRepository,
        IRepository<DatabaseForm> databaseFormRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ItemTypeCreateValidator itemTypeCreateValidator,
        ItemTypeEditValidator itemTypeEditValidator,
        ItemTypeDeleteValidator itemTypeDeleteValidator,
        IAdminUserService adminUserService,
        SqlContext context,
        ILogger<ItemTypeService> logger,
        IdsDtoValidator idsDtoValidator)
    {
        _systemLogService = systemLogService;
        _itemTypeRepository = itemTypeRepository;
        _databaseFormRepository = databaseFormRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _itemTypeCreateValidator = itemTypeCreateValidator;
        _itemTypeEditValidator = itemTypeEditValidator;
        _itemTypeDeleteValidator = itemTypeDeleteValidator;
        _adminUserService = adminUserService;
        _context = context;
        _logger = logger;
        _idsDtoValidator = idsDtoValidator;
    }

    /// <summary>
    /// Retrieves a list of item types.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(ItemTypeFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new ItemTypeFilterDto();

        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _itemTypeRepository
            .AsNoTracking()
            .Where(w => isAdministrator || w.CreatedById == loggedInUserId);

        query = new ItemTypeFilter(query, filter).FilteredQuery();
        query = new ItemTypeListOrder(query, filter).OrderByQuery();

        var data = query.Select(s => new ItemTypeListDto()
        {
            Id = s.Id,
            ItemName = s.ItemName,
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

        result.Data = data
            .ToPaged(result.Paging.Page, result.Paging.Size)
            .ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Deletes a list of item types.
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
                "Validation failed for deleting item types with Ids: {Ids}, Message: {Message}, Errors: {Errors}",
                dto.Ids, result.Message, result.Errors);

            return result;
        }

        var alreadyUsedItemIds = _databaseFormRepository
            .AsNoTracking()
            .Where(a => a.ItemTypeId != null && dto.Ids.Contains((Guid)a.ItemTypeId))
            .Select(s => s.ItemTypeId)
            .ToList();

        if (alreadyUsedItemIds.Count != 0)
        {
            var errorMessage = string.Format(Messages.ItemType_Delete_Failed, alreadyUsedItemIds.Count);
            
            _logger.LogWarning("DeleteAsync failed: {Count} item type IDs are already used. Message: {Message}",
                alreadyUsedItemIds.Count, errorMessage);

            return await (await new Result()
                    .SetDataAsync(false))
                .SetErrorAsync(errorMessage);
        }
        else
        {
            foreach (var id in dto.Ids)
            {
                await _itemTypeRepository.DeleteAsync(id);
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
    /// Edit delete for item type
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
                .LoadStoredProc("sp_EditDeleteForItemType")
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
                ModuleName = "ItemEditDeleteAsync",
                RequestHeader = "",
                RequestJson = "",
                ResponseJson = ex.InnerException.Message + " " + ex.Message,
                Status = "Error",
                IsError = true
            };

            await _systemLogService.CreateAsync(systemErrorLog);

            return await (await new Result()
                    .SetDataAsync(false))
                .SetErrorAsync(Messages.ItemType_EditDelete_Error);
        }
        _logger.LogInformation("EditDeleteAsync completed successfully for id: {Id}, deleteId: {DeleteId}", id, deleteId);

        return await (await new Result()
                .SetDataAsync(true))
            .SetSuccessAsync(Messages.ItemType_EditDelete_Success);
    }

    /// <summary>
    /// Creates a new item type.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(ItemTypeCreateDto dto, IHeaderDictionary header)
    {
        var result = await _itemTypeCreateValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            _logger.LogWarning("Validation failed for creating item type with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);
            
            return result;
        }

        var entity = _mapper.Map<ItemType>(dto);
        entity.IsActive = true;
        entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);

        await _itemTypeRepository.AddAsync(entity);

        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.ItemType_Create_Success);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Retrieves an item type by its unique identifier.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        var entity = await _itemTypeRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (entity is null)
        {
            _logger.LogWarning("item type with ID {Id} not found", id);

            return await new Result()
                .SetErrorAsync(Messages.ItemType_Get_NotFound);
        }

        var itemTypeEditDto = _mapper.Map<ItemTypeEditDto>(entity);

        return await new Result().SetDataAsync(itemTypeEditDto);
    }

    /// <summary>
    /// Edits an existing item type.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(ItemTypeEditDto dto)
    {
        dto ??= new ItemTypeEditDto();

        var result = await _itemTypeEditValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            _logger.LogWarning("Validation failed for editing item type with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);
            
            return result;
        }

        var entity = await _itemTypeRepository
            .AsNoTracking()
            .FirstAsync(s => s.Id == dto.Id);

        _mapper.Map(dto, entity);
        await _itemTypeRepository.UpdateAsync(entity);

        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.ItemType_Edit_Success);
        return result;
    }

    /// <summary>
    /// Clears the cache for the item type.
    /// </summary>
    private static void ClearCache()
    {
        ItemTypeCacheManager.ClearCache();
    }

    /// <summary>
    /// Retrieves all active items by category and eBay category.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> GetAllActiveItemByCategoryAndEbayCategory(GetItemTypeDto dto)
    {
        var results = _itemTypeRepository
            .AsNoTracking()
            .Where(w => w.CategoryId == dto.CategoryId
                && w.EbayCategoryId == dto.EbayCategoryId
                && w.GenderId == dto.GenderId
                && w.IsActive)
            .OrderBy(o => o.ItemName)
            .Select(s => new IdNameDto()
            {
                Id = s.Id,
                Name = s.ItemName
            }).ToList();

        return await new Result().SetDataAsync(results);
    }
}
