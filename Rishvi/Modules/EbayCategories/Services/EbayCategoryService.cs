using Rishvi.Modules.AdminUsers.Services;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.DatabaseForms.Models;
using Rishvi.Modules.EbayCategories.CacheManagers;
using Rishvi.Modules.EbayCategories.Filters;
using Rishvi.Modules.EbayCategories.ListOrders;
using Rishvi.Modules.EbayCategories.Models;
using Rishvi.Modules.EbayCategories.Models.DTOs;
using Rishvi.Modules.EbayCategories.Validators;
using Rishvi.Modules.TiktokConfiguration.Models;
using Rishvi.Modules.TiktokConfiguration.Models.DTOs;
using Rishvi.Modules.Types.Models;

using System.Data.Common;

namespace Rishvi.Modules.EbayCategories.Services;

/// <summary>
/// Service for handling ebay category.
/// </summary>
public class EbayCategoryAdminService : IEbayCategoryAdminService
{
    private readonly IRepository<EbayCategory> _ebayCategoryRepository;
    private readonly IRepository<DatabaseForm> _databaseFormRepository;
    private readonly IRepository<FeaturesType> _featuresTypeRepository;
    private readonly IRepository<FabricsFitsType> _fabricsFitsTypeRepository;
    private readonly IRepository<ItemType> _itemTypeRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly EbayCategoryCreateValidator _ebayCategoryCreateValidator;
    private readonly EbayCategoryEditValidator _ebayCategoryEditValidator;
    private readonly EbayCategoryDeleteValidator _ebayCategoryDeleteValidator;
    private readonly IAdminUserService _adminUserService;
    private readonly IRepository<TiktokEbayCategoryMapping> _tiktokEbayCategoryRepository;
    private SqlContext _context { get; }

    public EbayCategoryAdminService(
        IRepository<EbayCategory> ebayCategoryRepository,
        IRepository<DatabaseForm> databaseFormRepository,
        IRepository<FeaturesType> featuresTypeRepository,
        IRepository<FabricsFitsType> fabricsFitsTypeRepository,
        IRepository<ItemType> itemTypeRepository,
        IRepository<TiktokEbayCategoryMapping> tiktokEbayCategoryRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        EbayCategoryCreateValidator ebayCategoryCreateValidator,
        EbayCategoryEditValidator ebayCategoryEditValidator,
        EbayCategoryDeleteValidator ebayCategoryDeleteValidator,
        IAdminUserService adminUserService,
        SqlContext context)
    {
        _ebayCategoryRepository = ebayCategoryRepository;
        _databaseFormRepository = databaseFormRepository;
        _featuresTypeRepository = featuresTypeRepository;
        _fabricsFitsTypeRepository = fabricsFitsTypeRepository;
        _itemTypeRepository = itemTypeRepository;
        _unitOfWork = unitOfWork;
        _tiktokEbayCategoryRepository = tiktokEbayCategoryRepository;
        _mapper = mapper;
        _ebayCategoryCreateValidator = ebayCategoryCreateValidator;
        _ebayCategoryEditValidator = ebayCategoryEditValidator;
        _ebayCategoryDeleteValidator = ebayCategoryDeleteValidator;
        _adminUserService = adminUserService;
        _context = context;
    }

    /// <summary>
    /// List ebay category.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(EbayCategoryFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new EbayCategoryFilterDto();

        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _ebayCategoryRepository
            .AsNoTracking()
            .Where(w => isAdministrator || w.CreatedById == loggedInUserId)
            .Select(t => new EbayCategoryListDto
            {
                Id = t.Id,
                CategoryName = t.Category.BrandName,
                CategoryId = t.CategoryId,
                GenderId = t.GenderId,
                GenderText = t.Gender.BrandName,
                EbayCategoryName = t.EbayCategoryName,
                EbayCategoryCode = t.EbayCategoryCode,
                CreatedById = t.CreatedById,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
            });

        query = new EbayCategoryFilter(query, filter)
            .FilteredQuery();
        query = new EbayCategoryListOrder(query, filter)
            .OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size)
            .ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Delete ebay category.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> DeleteAsync(IdsDto dto)
    {
        try
        {
            if (dto == null || dto.Ids.Count == 0)
            {
                return await new Result()
                    .SetErrorAsync(Messages.SelectAtLeastOneItemFromList);
            }

            var result = await _ebayCategoryDeleteValidator
                .ValidateResultAsync(dto?.Ids);

            if (!result.Success)
                return result;

            var alreadyUsedEbayIds = new List<Guid>();

            var alreadyUsedEbayIds1 = _databaseFormRepository
                .AsNoTracking()
                .Where(a => a.EbayCategoryId != null && dto.Ids.Contains((Guid)a.EbayCategoryId))
                .Select(s => (Guid)s.EbayCategoryId)
                .ToList();

            var alreadyUsedEbayIds2 = _featuresTypeRepository
                .AsNoTracking()
                .Where(a => dto.Ids.Contains(a.EbayCategoryId))
                .Select(s => s.EbayCategoryId)
                .ToList();

            var alreadyUsedEbayIds3 = _fabricsFitsTypeRepository
                .AsNoTracking()
                .Where(a => dto.Ids.Contains(a.EbayCategoryId))
                .Select(s => s.EbayCategoryId)
                .ToList();

            var alreadyUsedEbayIds4 = _itemTypeRepository
                .AsNoTracking()
                .Where(a => dto.Ids.Contains(a.EbayCategoryId))
                .Select(s => s.EbayCategoryId)
                .ToList();

            alreadyUsedEbayIds.AddRange(alreadyUsedEbayIds1);
            alreadyUsedEbayIds.AddRange(alreadyUsedEbayIds2);
            alreadyUsedEbayIds.AddRange(alreadyUsedEbayIds3);
            alreadyUsedEbayIds.AddRange(alreadyUsedEbayIds4);


            if (alreadyUsedEbayIds != null && alreadyUsedEbayIds.Any())
            {
                return await new Result()
                    .SetData(false)
                    .SetErrorAsync("Total 0 record(s) has been deleted and it is used with other record(s) because we have found " + alreadyUsedEbayIds.Count + " record(s) use this ebay category to other screen.");
            }
            else
            {
                foreach (var id in dto.Ids)
                {
                    await _ebayCategoryRepository.DeleteAsync(id);
                }

                await _unitOfWork.CommitAsync();

                ClearCache();

                return await new Result()
                    .SetData(true)
                    .SetSuccessAsync("Total " + dto.Ids + " record(s) has been deleted.");
            }
        }
        catch (Exception ex)
        {

            if (ex.Message.Contains("The DELETE statement conflicted with the REFERENCE constraint \"FK_ItemType_EbayCategory_EbayCategoryId\". "))
                return await new Result()
                    .SetErrorAsync("Can not delete this ebay category. this ebay category is already in used.");
            else
                return await new Result()
                    .SetErrorAsync(ex.Message);
        }
    }

    /// <summary>
    /// Edit delete ebay category.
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
                    .SetErrorAsync(Messages.SelectAtLeastOneItemFromList);
            }

            DbCommand cmd = _context
                .LoadStoredProc("sp_EditDeleteForEbayCategory")
                .WithSqlParam("@id", id)
                .WithSqlParam("@deleteId", deleteId);

            DbHelper.ExecuteStoredProc<dynamic>(cmd);
        }
        catch (Exception ex)
        {

            if (ex.Message.Contains("The DELETE statement conflicted with the REFERENCE constraint \"FK_ItemType_EbayCategory_EbayCategoryId\". "))
                return await new Result()
                    .SetErrorAsync("Can not delete this ebay category. this ebay category is already in used.");
            else
                return await new Result()
                .SetErrorAsync(ex.Message);
        }

        return await new Result()
            .SetData(true)
            .SetSuccessAsync("Record assigned successfully.");
    }

    /// <summary>
    /// Create ebay category.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(EbayCategoryCreateDto dto, IHeaderDictionary header)
    {
        var result = await _ebayCategoryCreateValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
            return result;

        var entity = _mapper.Map<EbayCategory>(dto);
        entity.IsActive = true;
        entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);

        await _ebayCategoryRepository.AddAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Get ebay category by id.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        var ebayCategoryEditDto = new EbayCategoryEditDto();

        if (id == Guid.Empty)
        {
            return await new Result()
                .SetDataAsync(ebayCategoryEditDto);
        }

        var entity = await _ebayCategoryRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        ebayCategoryEditDto = _mapper.Map<EbayCategoryEditDto>(entity);

        return await new Result()
            .SetDataAsync(ebayCategoryEditDto);
    }

    /// <summary>
    /// Edit ebay category.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(EbayCategoryEditDto dto)
    {
        dto ??= new EbayCategoryEditDto();

        var result = await _ebayCategoryEditValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }

        var entity = await _ebayCategoryRepository
            .AsNoTracking()
            .FirstAsync(s => s.Id == dto.Id);

        _mapper.Map(dto, entity);
        entity.IsActive = true;

        await _ebayCategoryRepository.UpdateAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        return result;
    }

    /// <summary>
    /// Get all ebay category of category.
    /// </summary>
    /// <param name="Id"></param>
    /// <returns></returns>
    public async Task<Result> GetAllEbayCategoryOfCategoryAsync(Guid Id)
    {
        var results = _ebayCategoryRepository
            .AsNoTracking()
            .Where(w => w.CategoryId == Id)
            .OrderBy(o => o.EbayCategoryName)
            .Select(s => new IdNameDto()
            {
                Id = s.Id,
                Name = s.EbayCategoryName
            }).ToList();

        return await new Result()
            .SetDataAsync(results);
    }

    /// <summary>
    /// Get ebay category
    /// </summary>
    /// <param name="categoryId"></param>
    /// <param name="genderId"></param>
    /// <returns></returns>
    public async Task<Result> GetEbayCategoryFromGenderAndCategory(Guid categoryId, Guid genderId)
    {
        var results = _ebayCategoryRepository
            .AsNoTracking()
            .Where(w => w.CategoryId == categoryId && w.GenderId == genderId)
            .OrderBy(o => o.EbayCategoryName)
            .Select(s => new IdNameDto()
            {
                Id = s.Id,
                Name = s.EbayCategoryName
            }).ToList();

        return await new Result()
            .SetDataAsync(results);
    }

    /// <summary>
    /// Clear cache.
    /// </summary>
    private static void ClearCache()
    {
        EbayCategoryCacheManager.ClearCache();
    }

    /// <summary>
    /// Import ebay category.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> ImportEbayCategoryAsync(List<EbayCategoryImportCreateDto> dto)
    {
        for (int i = 0; i < dto.Count;)
        {
            var ebayCategoryList = dto.Skip(i).Take(2000).ToList();

            DbCommand cmd = _context
                .LoadStoredProc("sp_InsertEbayCategory")
                .WithSqlParam("json", JsonConvert.SerializeObject(ebayCategoryList));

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

    /// <summary>
    /// Get ebay and tiktok categories.
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetEbaytiktokCategoriesAsync()
    {
        var result = await _tiktokEbayCategoryRepository
            .AsNoTracking()
            .Where(w => w.IsActive)
            .Select(t => new TiktokEbayCategoryDto
            {
                Id = t.Id,
                EbayCategoryCode = t.EbayCategoryMapping.EbayCategoryCode,
                EbayCategoryName = t.EbayCategoryMapping.EbayCategoryName,
                TiktokCategoryCode = t.TiktokCategoryMapping.CategoryCode,
                TiktokCategoryName = t.TiktokCategoryMapping.CategoryName,
            }).ToListAsync();

        return await new Result()
            .SetDataAsync(result);
    }
}
