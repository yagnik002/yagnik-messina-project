using Rishvi.Modules.CategoryOptions.CacheManagers;
using Rishvi.Modules.CategoryOptions.Filters;
using Rishvi.Modules.CategoryOptions.ListOrders;
using Rishvi.Modules.CategoryOptions.Models;
using Rishvi.Modules.CategoryOptions.Models.DTOs;
using Rishvi.Modules.CategoryOptions.Validators;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.StudioForms.Models.DTOs;
using Rishvi.Modules.ErrorLogs.Models;
using System.Data.Common;
using Rishvi.Modules.ErrorLogs.Services;
using Rishvi.Modules.AdminUsers.Services;

namespace Rishvi.Modules.CategoryOptions.Services;

/// <summary>
/// Service for handling category options.
/// </summary>
public class CategoryOptionAdminService : ICategoryOptionAdminService
{
    private readonly IRepository<CategoryOption> _categoryOptionRepository;
    private readonly IRepository<CategoryWiseCategoryOption> _categoryWiseCategoryOptionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly CategoryOptionCreateValidator _categoryOptionCreateValidator;
    private readonly CategoryOptionEditValidator _categoryOptionEditValidator;
    private readonly CategoryOptionDeleteValidator _categoryOptionDeleteValidator;
    private readonly IAdminUserService _adminUserService;
    public readonly ISystemLogService _systemLogService;
    private SqlContext _context { get; }

    public CategoryOptionAdminService(
        IRepository<CategoryOption> categoryOptionRepository,
        IRepository<CategoryWiseCategoryOption> categoryWiseCategoryOptionRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        CategoryOptionCreateValidator categoryOptionCreateValidator,
        CategoryOptionEditValidator categoryOptionEditValidator,
        CategoryOptionDeleteValidator categoryOptionDeleteValidator,
        IAdminUserService adminUserService,
        SqlContext context, ISystemLogService systemLogService)
    {
        _categoryOptionRepository = categoryOptionRepository;
        _categoryWiseCategoryOptionRepository = categoryWiseCategoryOptionRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _categoryOptionCreateValidator = categoryOptionCreateValidator;
        _categoryOptionEditValidator = categoryOptionEditValidator;
        _categoryOptionDeleteValidator = categoryOptionDeleteValidator;
        _adminUserService = adminUserService;
        _context = context;
        _systemLogService = systemLogService;
    }

    /// <summary>
    /// List category options.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(CategoryOptionFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new CategoryOptionFilterDto();

        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        var isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _categoryOptionRepository
            .AsNoTracking()
            .Where(w => isAdministrator || w.CreatedById == loggedInUserId)
            .Select(t => new CategoryOptionListDto
            {
                Id = t.Id,
                ShortOrder = t.ShortOrder,
                CategoryOptionName = t.CategoryOptionName,
                CreatedById = t.CreatedById,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
                MasterCategoryIds = t.CategoryWiseCategoryOption.Select(s => s.CategoryId).ToList(),
                MasterCategory = t.CategoryWiseCategoryOption.Select(s => s.Category.BrandName).ToList()
            });

        query = new CategoryOptionFilter(query, filter)
            .FilteredQuery();

        if (dto.MasterCategoryIds is { Count: > 0 })
        {
            query = query
                .Where(w => w.MasterCategoryIds.Intersect(dto.MasterCategoryIds).Any())
                .AsQueryable();
        }

        query = new CategoryOptionListOrder(query, filter)
            .OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size).ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Delete category options.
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

        var result = await _categoryOptionDeleteValidator
            .ValidateResultAsync(dto?.Ids);

        if (!result.Success)
            return result;

        try
        {
            foreach (var id in dto.Ids)
            {
                DbCommand cmd = _context
                    .LoadStoredProc("sp_EditDeleteForMeasurementOption")
                    .WithSqlParam("deleteId", id);

                DbHelper.ExecuteStoredProc<dynamic>(cmd);
            }
        }
        catch (Exception ex)
        {
            var systemErrorLog = new SystemLog()
            {
                ModuleName = "MeasurementEditDeleteAsync",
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
            .SetSuccessAsync("Total " + dto.Ids.Count + " record(s) has been deleted.");
    }

    /// <summary>
    /// Edit delete category options.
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
                .LoadStoredProc("sp_EditDeleteForMeasurementOption")
                .WithSqlParam("@id", id)
                .WithSqlParam("@deleteId", deleteId);

            DbHelper.ExecuteStoredProc<dynamic>(cmd);
        }
        catch (Exception ex)
        {
            var systemErrorLog = new SystemLog
            {
                ModuleName = "MeasurementEditDeleteAsync",
                RequestHeader = string.Empty,
                RequestJson = string.Empty,
                ResponseJson = $"{ex.InnerException?.Message} {ex.Message}",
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
    /// Create category options.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(CategoryOptionCreateDto dto, IHeaderDictionary header)
    {
        var result = await _categoryOptionCreateValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
            return result;

        var entity = _mapper.Map<CategoryOption>(dto);
        entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);
        entity.CategoryWiseCategoryOption = new List<CategoryWiseCategoryOption>();

        await _categoryOptionRepository.AddAsync(entity);

        foreach (Guid item in dto.CategoryId)
        {
            entity.CategoryWiseCategoryOption.Add(new CategoryWiseCategoryOption()
            {
                CategoryId = item
            });
        }

        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Get category options by id.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        var categoryOptionEditDto = new CategoryOptionEditDto();

        if (id == Guid.Empty)
        {
            return await new Result()
                .SetDataAsync(categoryOptionEditDto);
        }

        categoryOptionEditDto = await _categoryOptionRepository
            .AsNoTracking()
            .Include(i => i.CategoryWiseCategoryOption)
            .ThenInclude(i => i.Category)
            .Where(w => w.Id == id)
            .Select(t => new CategoryOptionEditDto()
            {
                Id = t.Id,
                ShortOrder = t.ShortOrder,
                CategoryOptionName = t.CategoryOptionName,
                CategoryId = t.CategoryWiseCategoryOption.Select(s => s.CategoryId).ToList()
            })
            .FirstOrDefaultAsync();

        return await new Result()
            .SetDataAsync(categoryOptionEditDto);
    }

    /// <summary>
    /// Edit category options.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(CategoryOptionEditDto dto)
    {
        dto ??= new CategoryOptionEditDto();

        var result = await _categoryOptionEditValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }

        var entity = await _categoryOptionRepository
            .AsNoTracking()
            .Include(i => i.CategoryWiseCategoryOption)
            .FirstAsync(s => s.Id == dto.Id);

        _mapper.Map(dto, entity);
        await _categoryOptionRepository.UpdateAsync(entity);

        var currentRecords = entity.CategoryWiseCategoryOption
            .Select(s => s.CategoryId)
            .ToList();

        var addedRecords = dto.CategoryId
            .Except(currentRecords)
            .ToList();

        foreach (var record in addedRecords)
        {
            entity.CategoryWiseCategoryOption.Add(
                new CategoryWiseCategoryOption()
                {
                    CategoryId = record
                });
        }

        var deletedRecords = currentRecords
            .Except(dto.CategoryId)
            .ToList();

        foreach (var record in deletedRecords)
        {
            entity.CategoryWiseCategoryOption
                .Remove(entity.CategoryWiseCategoryOption.First(w => w.CategoryId == record));
        }
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        return result;
    }

    /// <summary>
    /// Clear cache.
    /// </summary>
    private static void ClearCache()
    {
        CategoryOptionCacheManager.ClearCache();
    }

    /// <summary>
    /// Get category wise category options.
    /// </summary>
    /// <param name="Id"></param>
    /// <returns></returns>
    public async Task<Result> GetCategoryWiseCategoryOptions(Guid? Id)
    {
        var results = _categoryWiseCategoryOptionRepository
            .AsNoTracking()
            .Where(w => !Id.HasValue || w.CategoryId == Id)
            .OrderBy(x => x.CategoryOption.ShortOrder)
            .Select(s => new StudioFormCategoryOptionEditDto()
            {
                CategoryOptionId = s.CategoryOptionId,
                CategoryOptionName = s.CategoryOption.CategoryOptionName,
                CategoryOptionValue = ""
            }).ToList();

        return await new Result()
            .SetDataAsync(results);
    }
}
