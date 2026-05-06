using LinnworksAPI;

using LinnworksMacroHelpers;

using Rishvi.Modules.AdminUsers.Services;
using Rishvi.Modules.CollectItems.CacheManagers;
using Rishvi.Modules.CollectItems.Filters;
using Rishvi.Modules.CollectItems.ListOrders;
using Rishvi.Modules.CollectItems.Models;
using Rishvi.Modules.CollectItems.Models.DTOs;
using Rishvi.Modules.CollectItems.Validators;
using Rishvi.Modules.Core.Authorization;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.DatabaseForms.Models;

namespace Rishvi.Modules.CollectItems.Services;

/// <summary>
/// Represents a service for CollectItem entities.
/// </summary>
public class CollectItemService : ICollectItemService
{
    private readonly IRepository<CollectItem> _repository;
    private readonly IRepository<DatabaseForm> _databaseFormRepository;

    private readonly IUnitOfWork _unitOfWork;

    private readonly IAdminUserService _adminUserService;

    private readonly IMapper _mapper;

    private readonly MoveToCollectItemDtoValidator _moveToCollectItemDtoValidator;
    private readonly MoveToCollectedItemDtoValidator _moveToCollectedItemDtoValidator;
    private readonly RecoverFromCollectItemDtoValidator _recoverFromCollectItemDtoValidator;

    private readonly LinnworkAppCredentialSettings _linnworkAppCredentialSettings;

    private const string DefaultLocationName = "Default";
    private const string DefaultBinRack = "Not Found";

    public CollectItemService(
        IRepository<CollectItem> repository,
        IRepository<DatabaseForm> databaseFormRepository,
        IUnitOfWork unitOfWork,
        IAdminUserService adminUserService,
        IMapper mapper,
        MoveToCollectItemDtoValidator moveToCollectItemDtoValidator,
        MoveToCollectedItemDtoValidator moveToCollectedItemDtoValidator,
        RecoverFromCollectItemDtoValidator recoverFromCollectItemDtoValidator,
        IOptions<LinnworkAppCredentialSettings> linnworkAppCredentialSettings)
    {
        _repository = repository;
        _databaseFormRepository = databaseFormRepository;

        _unitOfWork = unitOfWork;

        _adminUserService = adminUserService;

        _mapper = mapper;

        _moveToCollectItemDtoValidator = moveToCollectItemDtoValidator;
        _moveToCollectedItemDtoValidator = moveToCollectedItemDtoValidator;
        _recoverFromCollectItemDtoValidator = recoverFromCollectItemDtoValidator;

        _linnworkAppCredentialSettings = linnworkAppCredentialSettings.Value;
    }

    /// <summary>
    /// List CollectItem entities.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(
        CollectItemFilterDto dto,
        IHeaderDictionary header)
    {
        var filter = dto ?? new CollectItemFilterDto();

        var loggedInUserId = DeserializeToken
            .GetLoggedInUserId(header);

        var isAdministrator = await _adminUserService
            .Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _repository
            .AsNoTracking()
            .Where(w => (isAdministrator || w.CreatedById == loggedInUserId) && !w.IsDeleted)
            .Select(x => new CollectItemListDto()
            {
                Id = x.Id,

                StudioName = x.StudioName,
                SKU = x.SKU,

                ImageUrl = x.DatabaseForm.DatabaseFormImages.OrderBy(y => y.ImageName).FirstOrDefault().ImageLink,

                Reason = x.Reason,
                BinRack = x.BinRack,

                CreatedAt = x.CreatedAt,
                CreatedById = x.CreatedById,
                CreatedBy = x.CreatedBy.Name,

                IsCollected = x.IsCollected,

                CollectedAt = x.CollectedAt,
                CollectedById = x.CollectedById,
                CollectedBy = x.CollectedBy != null ? x.CollectedBy.Name : null,
            });

        query = new CollectItemFilter(query, filter)
            .FilteredQuery();

        query = new CollectItemListOrder(query, filter)
            .OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size)
            .ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Move to collect item.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> MoveToCollectAsync(
        MoveToCollectItemDto dto,
        IHeaderDictionary header)
    {
        var result = await _moveToCollectItemDtoValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }

        var databaseFrom = _databaseFormRepository
            .AsNoTracking()
            .Include(x => x.StudioForm)
            .ThenInclude(x => x.Studio)
            .FirstOrDefault(x => x.Id == dto.DatabaseFormId);

        if (databaseFrom == null)
        {
            return await new Result()
                .SetErrorAsync(Messages.SelectAtLeastOneItemFromList);
        }

        // Fetch BinRack from Linnworks
        var binRackValue = GetBinRackValueFromLinnworks(databaseFrom.SKU);

        var entity = _mapper.Map<CollectItem>(dto);

        entity.SKU = databaseFrom.SKU;
        entity.StudioName = databaseFrom.StudioForm.Studio.BrandName;

        entity.BinRack = binRackValue;

        entity.IsDeleted = false;
        entity.IsCollected = false;

        entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);
        entity.CreatedAt = DateTime.Now;

        await _repository.AddAsync(entity);

        // Update database form
        databaseFrom.IsMovedToCollectItems = true;

        await _databaseFormRepository.UpdateAsync(databaseFrom);

        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Move to collected item.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> MoveToCollectedAsync(
        MoveToCollectedItemDto dto,
        IHeaderDictionary header)
    {
        var result = await _moveToCollectedItemDtoValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }

        var entity = await _repository
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == dto.Id);

        if (entity == null)
        {
            return await new Result()
                .SetErrorAsync(Messages.SelectAtLeastOneItemFromList);
        }

        entity.IsCollected = true;
        entity.CollectedById = DeserializeToken.GetLoggedInUserId(header);
        entity.CollectedAt = DateTime.Now;
        entity.UpdatedAt = DateTime.Now;

        await _repository.UpdateAsync(entity);

        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Recover from collect item.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> RecoverFromCollectAsync(
        RecoverFromCollectItemDto dto,
        IHeaderDictionary header)
    {
        var result = await _recoverFromCollectItemDtoValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }

        var entity = await _repository
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == dto.Id);

        if (entity == null)
        {
            return await new Result()
                .SetErrorAsync(Messages.SelectAtLeastOneItemFromList);
        }

        var databaseForm = await _databaseFormRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == entity.DatabaseFormId);

        if (databaseForm == null)
        {
            return await new Result()
                .SetErrorAsync(Messages.SelectAtLeastOneItemFromList);
        }

        // Update collect item
        entity.IsDeleted = true;
        entity.DeletedById = DeserializeToken.GetLoggedInUserId(header);
        entity.DeletedAt = DateTime.Now;

        await _repository.UpdateAsync(entity);

        // Update database form
        databaseForm.IsMovedToCollectItems = false;

        await _databaseFormRepository.UpdateAsync(databaseForm);

        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Clear cache.
    /// </summary>
    private static void ClearCache()
    {
        CollectItemCacheManager.ClearCache();
    }

    /// <summary>
    /// Get BinRack value from Linnworks.
    /// </summary>
    /// <param name="sku"></param>
    /// <returns></returns>
    private string GetBinRackValueFromLinnworks(string sku)
    {
        LinnworksMacroBaseStatic
            .AuthorizeByApplication(
            Guid.Parse(_linnworkAppCredentialSettings.Token),
            Guid.Parse(_linnworkAppCredentialSettings.ApplicationId),
            Guid.Parse(_linnworkAppCredentialSettings.ApplicationSecret));

        var skus = new List<string>() { sku };

        var request = new GetStockItemIdsBySKURequest()
        {
            SKUS = skus
        };

        var itemDetails = LinnworksMacroBaseStatic
            .Api
            .Inventory
            .GetStockItemIdsBySKU(request)
            .Items
            .FirstOrDefault(x => x.SKU == sku);

        if (itemDetails is null)
        {
            return DefaultBinRack;
        }

        var binRackDetails = LinnworksMacroBaseStatic
            .Api
            .Inventory
            .GetInventoryItemLocations(itemDetails.StockItemId)
            .FirstOrDefault(x => x.LocationName == DefaultLocationName);

        return string.IsNullOrWhiteSpace(binRackDetails?.BinRack)
            ? DefaultBinRack
            : binRackDetails.BinRack;
    }
}
