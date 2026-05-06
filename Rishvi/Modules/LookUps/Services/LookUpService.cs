using Rishvi.Modules.AdminUsers.Services;
using Rishvi.Modules.BrandLookupPercentages.Models;
using Rishvi.Modules.CategoryOptions.Models;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.DatabaseForms.Models;
using Rishvi.Modules.EbayCategories.Models;
using Rishvi.Modules.ErrorLogs.Models;
using Rishvi.Modules.ErrorLogs.Services;
using Rishvi.Modules.LookUps.CacheManagers;
using Rishvi.Modules.LookUps.Filters;
using Rishvi.Modules.LookUps.ListOrders;
using Rishvi.Modules.LookUps.Models;
using Rishvi.Modules.LookUps.Models.DTOs;
using Rishvi.Modules.LookUps.Validators;
using Rishvi.Modules.Sizes.Models;
using Rishvi.Modules.StudioForms.Models;
using Rishvi.Modules.Types.Models;

using System.Data.Common;

using Rishvi.Modules.Cache.Services;

namespace Rishvi.Modules.LookUps.Services;

/// <summary>
/// Service for managing lookups
/// </summary>
public class LookUpService : ILookUpService
{
    public readonly ISystemLogService _systemLogService;
    private readonly IRepository<LookUp> _lookUpRepository;
    private readonly IRepository<LookUpMaster> _lookUpMasterRepository;
    private readonly IRepository<EbayCategory> _ebayCategoryRepository;
    private readonly IRepository<DatabaseForm> _databaseFormRepository;
    private readonly IRepository<StudioForm> _studioFormRepository;
    private readonly IRepository<FeaturesType> _featuresTypeRepository;
    private readonly IRepository<FabricsFitsType> _fabricsFitsTypeRepository;
    private readonly IRepository<ItemType> _itemTypeRepository;
    private readonly IRepository<Size> _sizeRepository;
    private readonly IRepository<BrandLookupPercentage> _brandLookupPercentageRepository;
    private readonly IRepository<CategoryWiseCategoryOption> _categoryWiseCategoryOptionRepository;
    private readonly IRepository<StudioInUse> _studioInUseRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly LookUpCreateValidator _lookUpCreateValidator;
    private readonly LookUpEditValidator _lookUpEditValidator;
    private readonly LookUpDeleteValidator _lookUpDeleteValidator;
    private readonly IAdminUserService _adminUserService;
    private readonly ICacheService _cacheService;

    private SqlContext _context { get; }

    public LookUpService(ISystemLogService systemLogService,
        IRepository<LookUp> lookUpRepository,
        IRepository<LookUpMaster> lookUpMasterRepository,
        IRepository<EbayCategory> ebayCategoryRepository,
        IRepository<StudioForm> studioFormRepository,
        IRepository<DatabaseForm> databaseFormRepository,
        IRepository<FeaturesType> featuresTypeRepository,
        IRepository<FabricsFitsType> fabricsFitsTypeRepository,
        IRepository<ItemType> itemTypeRepository,
        IRepository<Size> sizeRepository,
        IRepository<BrandLookupPercentage> brandLookupPercentageRepository,
        IRepository<CategoryWiseCategoryOption> categoryWiseCategoryOptionRepository,
        IRepository<StudioInUse> studioInUseRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        LookUpCreateValidator lookUpCreateValidator,
        LookUpEditValidator lookUpEditValidator,
        LookUpDeleteValidator lookUpDeleteValidator,
        IAdminUserService adminUserService,
        SqlContext context,
        ICacheService cacheService)
    {
        _systemLogService = systemLogService;
        _lookUpRepository = lookUpRepository;
        _lookUpMasterRepository = lookUpMasterRepository;
        _ebayCategoryRepository = ebayCategoryRepository;
        _studioFormRepository = studioFormRepository;
        _databaseFormRepository = databaseFormRepository;
        _featuresTypeRepository = featuresTypeRepository;
        _fabricsFitsTypeRepository = fabricsFitsTypeRepository;
        _itemTypeRepository = itemTypeRepository;
        _sizeRepository = sizeRepository;
        _brandLookupPercentageRepository = brandLookupPercentageRepository;
        _categoryWiseCategoryOptionRepository = categoryWiseCategoryOptionRepository;
        _studioInUseRepository = studioInUseRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _lookUpCreateValidator = lookUpCreateValidator;
        _lookUpEditValidator = lookUpEditValidator;
        _lookUpDeleteValidator = lookUpDeleteValidator;
        _adminUserService = adminUserService;
        _cacheService = cacheService;
        _context = context;
    }

    /// <summary>
    /// List all lookups
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(LookUpFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new LookUpFilterDto();

        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _lookUpRepository
            .AsNoTracking()
            .Where(w => isAdministrator || w.CreatedById == loggedInUserId);

        query = new LookUpFilter(query, filter)
            .FilteredQuery();
        query = new LookUpListOrder(query, filter)
            .OrderByQuery();

        var data = query.Select(s => new LookUpListDto()
        {
            Id = s.Id,
            Name = s.BrandName,
            LookUpMasterId = s.LookUpMasterId,
            CreatedAt = s.CreatedAt,
            CreatedBy = s.CreatedBy.Name
        });

        var result = await new Result()
            .SetPagingAsync(filter, data.Count());

        result.Data = data
            .ToPaged(result.Paging.Page, result.Paging.Size).ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Delete lookups
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> DeleteAsync(IdsDto dto)
    {
        if (dto == null || dto.Ids.Count == 0)
        {
            return await new Result()
                .SetErrorAsync(Messages.SelectAtLeastOneItemFromList);
        }

        var result = await _lookUpDeleteValidator
            .ValidateResultAsync(dto?.Ids);

        if (!result.Success)
            return result;

        int deleted = 0;
        int notdeleted = 0;

        foreach (var id in dto.Ids)
        {
            var alreadyUsedLookUpIds1 = _ebayCategoryRepository
                .AsNoTracking()
                .Any(a => a.CategoryId == id);

            var alreadyUsedLookUpIds2 = alreadyUsedLookUpIds1 || _ebayCategoryRepository.AsNoTracking().Any(a => a.GenderId == id);

            var alreadyUsedLookUpIds3 = alreadyUsedLookUpIds2 || _featuresTypeRepository.AsNoTracking().Any(a => a.CategoryId == id);

            var alreadyUsedLookUpIds4 = alreadyUsedLookUpIds3 || _featuresTypeRepository.AsNoTracking().Any(a => a.GenderId == id);

            var alreadyUsedLookUpIds5 = alreadyUsedLookUpIds4 || _fabricsFitsTypeRepository.AsNoTracking().Any(a => a.CategoryId == id);
            var alreadyUsedLookUpIds6 = alreadyUsedLookUpIds5 || _fabricsFitsTypeRepository.AsNoTracking().Any(a => a.GenderId == id);

            var alreadyUsedLookUpIds7 = alreadyUsedLookUpIds6 || _itemTypeRepository.AsNoTracking().Any(a => a.CategoryId == id);
            var alreadyUsedLookUpIds8 = alreadyUsedLookUpIds7 || _itemTypeRepository.AsNoTracking().Any(a => a.GenderId == id);

            var alreadyUsedLookUpIds9 = alreadyUsedLookUpIds8 || _sizeRepository.AsNoTracking().Any(a => a.CategoryId == id);
            var alreadyUsedLookUpIds10 = alreadyUsedLookUpIds9 || _sizeRepository.AsNoTracking().Any(a => a.GenderId == id);

            var alreadyUsedLookUpIds11 = alreadyUsedLookUpIds10 || _brandLookupPercentageRepository.AsNoTracking().Any(a => a.BrandId == id);
            var alreadyUsedLookUpIds12 = alreadyUsedLookUpIds11 || _categoryWiseCategoryOptionRepository.AsNoTracking().Any(a => a.CategoryId == id);

            var alreadyUsedLookUpIds13 = alreadyUsedLookUpIds12 || _studioFormRepository.AsNoTracking().Any(a => a.CategoryId == id);
            var alreadyUsedLookUpIds14 = alreadyUsedLookUpIds13 || _studioFormRepository.AsNoTracking().Any(a => a.GenderId == id);
            var alreadyUsedLookUpIds15 = alreadyUsedLookUpIds14 || _studioFormRepository.AsNoTracking().Any(a => a.StudioId == id);
            var alreadyUsedLookUpIds16 = alreadyUsedLookUpIds15 || _studioFormRepository.AsNoTracking().Any(a => a.ConditionId == id);

            var alreadyUsedLookUpIds17 = alreadyUsedLookUpIds16 || _databaseFormRepository.AsNoTracking().Any(a => a.CategoryId == id);
            var alreadyUsedLookUpIds18 = alreadyUsedLookUpIds17 || _databaseFormRepository.AsNoTracking().Any(a => a.GenderId == id);
            var alreadyUsedLookUpIds19 = alreadyUsedLookUpIds18 || _databaseFormRepository.AsNoTracking().Any(a => a.BrandId == id);
            var alreadyUsedLookUpIds20 = alreadyUsedLookUpIds19 || _databaseFormRepository.AsNoTracking().Any(a => a.ConditionId == id);
            var alreadyUsedLookUpIds21 = alreadyUsedLookUpIds20 || _databaseFormRepository.AsNoTracking().Any(a => a.StyleId == id);
            var alreadyUsedLookUpIds22 = alreadyUsedLookUpIds21 || _databaseFormRepository.AsNoTracking().Any(a => a.ModelId == id);
            var alreadyUsedLookUpIds23 = alreadyUsedLookUpIds22 || _databaseFormRepository.AsNoTracking().Any(a => a.ColourId == id);
            var alreadyUsedLookUpIds24 = alreadyUsedLookUpIds23 || _databaseFormRepository.AsNoTracking().Any(a => a.PatternId == id);
            var alreadyUsedLookUpIds25 = alreadyUsedLookUpIds24 || _databaseFormRepository.AsNoTracking().Any(a => a.MaterialId == id);
            var alreadyUsedLookUpIds26 = alreadyUsedLookUpIds25 || _databaseFormRepository.AsNoTracking().Any(a => a.ClouserId == id);
            var alreadyUsedLookUpIds27 = alreadyUsedLookUpIds26 || _databaseFormRepository.AsNoTracking().Any(a => a.FitId == id);
            var alreadyUsedLookUpIds28 = alreadyUsedLookUpIds27 || _databaseFormRepository.AsNoTracking().Any(a => a.FabricTypeId == id);
            var alreadyUsedLookUpIds29 = alreadyUsedLookUpIds28 || _databaseFormRepository.AsNoTracking().Any(a => a.NecklineId == id);
            var alreadyUsedLookUpIds30 = alreadyUsedLookUpIds29 || _databaseFormRepository.AsNoTracking().Any(a => a.SleeveLengthId == id);
            var alreadyUsedLookUpIds31 = alreadyUsedLookUpIds30 || _databaseFormRepository.AsNoTracking().Any(a => a.AccentsIds != null && a.AccentsIds.Contains(id.ToString()));


            if (!alreadyUsedLookUpIds31)
            {
                await _lookUpRepository.DeleteAsync(id);
                deleted++;
            }
            else
                notdeleted++;
        }

        await _unitOfWork.CommitAsync();

        ClearCache();

        if (notdeleted > 0)
        {
            var r = await new Result()
                .SetData(false)
                .SetErrorAsync("Total " + deleted + " record(s) has been deleted and " + notdeleted + " record(s) not deleted because it is used with other records.");
            return r;
        }
        else
            return await new Result()
                .SetData(true)
                .SetSuccessAsync("Total " + deleted + " record(s) has been deleted.");
    }

    /// <summary>
    /// Create lookups
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(LookUpCreateDto dto, IHeaderDictionary header)
    {
        var result = await _lookUpCreateValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
            return result;

        var entity = _mapper.Map<LookUp>(dto);
        entity.IsActive = true;
        entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);

        await _lookUpRepository.AddAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        var cacheKey = $"Lookup_{entity.LookUpMasterId}";
        await _cacheService.RemoveAsync(cacheKey);
        
        ClearCache();

        return result;
    }

    /// <summary>
    /// Get lookups by id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        var lookUpEditDto = new LookUpEditDto();

        if (id == Guid.Empty)
        {
            return await new Result()
                .SetDataAsync(lookUpEditDto);
        }

        var entity = await _lookUpRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        lookUpEditDto = _mapper.Map<LookUpEditDto>(entity);

        return await new Result()
            .SetDataAsync(lookUpEditDto);
    }

    /// <summary>
    /// Edit lookups
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(LookUpEditDto dto)
    {
        dto ??= new LookUpEditDto();

        var result = await _lookUpEditValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }

        var entity = await _lookUpRepository
            .AsNoTracking()
            .FirstAsync(s => s.Id == dto.Id);

        _mapper.Map(dto, entity);
        entity.IsActive = true;

        await _lookUpRepository.UpdateAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        var cacheKey = $"Lookup_{entity.LookUpMasterId}";
        await _cacheService.RemoveAsync(cacheKey);
        
        return result;
    }

    /// <summary>
    /// Edit delete lookups
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditDeleteAsync(LookUpEditDeleteDto dto)
    {
        try
        {
            if (dto == null)
                return await new Result()
                    .SetData(false)
                    .SetErrorAsync("Invelid request");

            if (dto.DeleteId == dto.Id)
                return await new Result()
                    .SetData(false)
                    .SetErrorAsync("Record should be different");

            var entity = await _lookUpRepository
                .AsNoTracking()
                .FirstAsync(s => s.Id == dto.Id);

            if (entity == null)
            {
                return new Result() { Success = false };
            }

            DbCommand cmd = _context
                .LoadStoredProc("sp_EditDeleteForLookUps")
                .WithSqlParam("@id", dto.Id)
                .WithSqlParam("deleteId", dto.DeleteId);

            DbHelper.ExecuteStoredProc<dynamic>(cmd);
            
            var cacheKey = $"Lookup_{entity.LookUpMasterId}";
            await _cacheService.RemoveAsync(cacheKey);
        }
        catch (Exception ex)
        {
            var systemErrorLog = new SystemLog()
            {
                ModuleName = "EditDeleteAsync",
                RequestHeader = "",
                RequestJson = "",
                ResponseJson = ex.InnerException.Message + " " + ex.Message,
                Status = "Error",
                IsError = true
            };

            _systemLogService.Create(systemErrorLog);

            return await new Result()
                .SetData(false)
                .SetErrorAsync("Record failed to assign.");
        }

        return await new Result()
            .SetData(true)
            .SetSuccessAsync("Record assigned successfully.");
    }

    /// <summary>
    /// Get all lookups master
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetAllLookUpMaster()
    {
        var results = _lookUpMasterRepository
            .AsNoTracking()
            .Where(w => w.IsActive)
            .OrderBy(w => w.Name)
            .Select(s => new IdNameIntDto()
            {
                Id = s.Id,
                Name = s.Name
            }).ToList();

        return await new Result()
            .SetDataAsync(results);
    }

    /// <summary>
    /// Get all lookups
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetAllLookUp()
    {
        var results = _lookUpRepository
            .AsNoTracking()
            .Where(w => w.IsActive)
            .OrderBy(o => o.BrandName)
            .Select(s => new LookUpListForDropdownDto()
            {
                Id = s.Id,
                Name = s.BrandName,
                LookUpMasterId = s.LookUpMasterId
            }).ToList();

        return await new Result()
            .SetDataAsync(results);
    }

    /// <summary>
    /// Get lookups for dropdown
    /// </summary>
    /// <param name="Id"></param>
    /// <returns></returns>
    public async Task<Result> GetLookUpForDropdown(int Id)
    {
        var cacheKey = $"Lookup_{Id}";
        
        var cachedResult = await _cacheService.GetAsync<List<IdNameDto>>(cacheKey);
        if (cachedResult != null)
        {
            return new Result()
                .SetData(cachedResult);
        }
        
        var results = _lookUpRepository
            .AsNoTracking()
            .Where(w => w.LookUpMasterId == Id)
            .OrderBy(o => o.BrandName)
            .Select(s => new IdNameDto()
            {
                Id = s.Id,
                Name = s.BrandName
            }).ToList();
        
        await _cacheService.SetAsync(cacheKey, results);

        return await new Result()
            .SetDataAsync(results);
    }

    /// <summary>
    /// Get studio lookups for dropdown
    /// </summary>
    /// <param name="Id"></param>
    /// <returns></returns>
    public async Task<Result> GetStudioLookUpForDropdown(int Id)
    {
        var results = _lookUpRepository
            .AsNoTracking()
            .Where(w => w.LookUpMasterId == Id)
            .OrderBy(o => o.BrandName)
            .Select(s => new IdNameDto()
            {
                Id = s.Id,
                Name = s.BrandName + (_studioInUseRepository.AsNoTracking().Any(a => a.StudioId == s.Id) ? " (In Use)" : "")
            }).ToList();

        return await new Result().SetDataAsync(results);
    }

    /// <summary>
    /// Clear cache
    /// </summary>
    private static void ClearCache()
    {
        LookUpCacheManager.ClearCache();
    }

    /// <summary>
    /// Import lookups
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> ImportLookUpsAsync(List<LookUpCreateDto> dto)
    {
        for (int i = 0; i < dto.Count;)
        {
            var lookUpList = dto.Skip(i).Take(2000).ToList();

            DbCommand cmd = _context
                .LoadStoredProc("sp_InsertLookUp")
                .WithSqlParam("json", JsonConvert.SerializeObject(lookUpList));

            var insertresult = await DbHelper
                .ExecuteStoredProcWithReturnList<SPResponseDto>(cmd);

            if (insertresult != null && insertresult.Count > 0)
            {
                return await new Result()
                    .SetErrorAsync(insertresult[0].ErrorMessage);
            }

            i += 2000;
        }

        return await new Result()
            .SetSuccessAsync("Data has been imported successfully.");
    }
}
