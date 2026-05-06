using Rishvi.Modules.AdminUsers.Services;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.DatabaseForms.Models;
using Rishvi.Modules.ErrorLogs.Models;
using Rishvi.Modules.ErrorLogs.Services;
using Rishvi.Modules.Sizes.CacheManagers;
using Rishvi.Modules.Sizes.Filters;
using Rishvi.Modules.Sizes.ListOrders;
using Rishvi.Modules.Sizes.Models;
using Rishvi.Modules.Sizes.Models.DTOs;
using Rishvi.Modules.Sizes.Validators;
using System.Data.Common;

namespace Rishvi.Modules.Sizes.Services;

/// <summary>
/// Service for managing sizes
/// </summary>


/// <summary>
/// Service for managing sizes
/// </summary>
public class SizeAdminService : ISizeAdminService
{
    private readonly IRepository<Size> _sizeRepository;
    private readonly IRepository<DatabaseForm> _databaseFormRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly SizeCreateValidator _sizeCreateValidator;
    private readonly SizeEditValidator _sizeEditValidator;
    private readonly SizeDeleteValidator _sizeDeleteValidator;
    private readonly IAdminUserService _adminUserService;
    public readonly ISystemLogService _systemLogService;
    private readonly IdsDtoValidator _idsDtoValidator;
    private SqlContext _context { get; }
    
    private readonly ILogger<SizeAdminService> _logger;
    

    public SizeAdminService(
        ISystemLogService systemLogService,
        IRepository<Size> sizeRepository,
        IRepository<DatabaseForm> databaseFormRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        SizeCreateValidator sizeCreateValidator,
        SizeEditValidator sizeEditValidator,
        SizeDeleteValidator sizeDeleteValidator,
        IAdminUserService adminUserService,
        SqlContext context,
        ILogger<SizeAdminService> logger,
        IdsDtoValidator idsDtoValidator)
    {
        _systemLogService = systemLogService;
        _sizeRepository = sizeRepository;
        _databaseFormRepository = databaseFormRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _sizeCreateValidator = sizeCreateValidator;
        _sizeEditValidator = sizeEditValidator;
        _sizeDeleteValidator = sizeDeleteValidator;
        _adminUserService = adminUserService;
        _context = context;
        _logger = logger;
        _idsDtoValidator = idsDtoValidator;
    }

    /// <summary>
    /// Lists all sizes
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(SizeFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new SizeFilterDto();

        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _sizeRepository
            .AsNoTracking()
            .Where(w => isAdministrator || w.CreatedById == loggedInUserId)
            .Select(t => new SizeListDto
            {
                Id = t.Id,
                CategoryName = t.Category.BrandName,
                CategoryId = t.CategoryId,
                GenderId = t.GenderId,
                GenderText = t.Gender.BrandName,
                SizeName = t.SizeName,
                SizeTitle = t.SizeTitle,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
                CreatedById = t.CreatedById
            });

        query = new SizeFilter(query, filter)
            .FilteredQuery();
        query = new SizeListOrder(query, filter)
            .OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size)
            .ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Delete sizes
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
                "Validation failed for deleting Sizes with Ids: {Ids}, Message: {Message}, Errors: {Errors}",
                dto.Ids, result.Message, result.Errors);

            return result;
        }

        var alreadyUsedSizeIds = _databaseFormRepository
            .AsNoTracking()
            .Where(a => a.SizeId != null && dto.Ids.Contains((Guid)a.SizeId)).Select(s => s.SizeId)
            .ToList();


        if (alreadyUsedSizeIds.Count != 0)
        {
            var errorMessage = string.Format(Messages.Sizes_Delete_Failed, alreadyUsedSizeIds.Count);
            
            _logger.LogWarning("DeleteAsync failed: {Count} size IDs are already used. Message: {Message}",
                alreadyUsedSizeIds.Count, errorMessage);

            
            return await new Result()
                .SetData(false)
                .SetErrorAsync(errorMessage);
            
        }
        else
        {
            foreach (var id in dto.Ids)
            {
                await _sizeRepository.DeleteAsync(id);
            }
            await _unitOfWork.CommitAsync();
            

            ClearCache();
            
            var successMessage = string.Format(Messages.Common_Delete_Success, dto.Ids.Count);

            return await new Result()
                .SetData(true)
                .SetSuccessAsync(successMessage);
        }
    }

    /// <summary>
    /// Edit delete sizes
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
                .LoadStoredProc("sp_EditDeleteForSize")
                .WithSqlParam("@id", id)
                .WithSqlParam("@deleteId", deleteId);

            DbHelper.ExecuteStoredProc<dynamic>(cmd);
        }
        catch (Exception ex)
        {
            var errorDetails = ex.InnerException?.Message ?? ex.Message;

            _logger.LogError(ex, "Error occurred in EditDeleteAsync: {ErrorDetails}", errorDetails);
            
            var systemErrorLog = new SystemLog()
            {
                ModuleName = "SizeEditDeleteAsync",
                RequestHeader = "",
                RequestJson = "",
                ResponseJson = ex.InnerException.Message + " " + ex.Message,
                Status = "Error",
                IsError = true
            };

            _systemLogService.Create(systemErrorLog);

            return await new Result()
                .SetData(false)
                .SetErrorAsync(Messages.Sizes_EditDelete_Error);
        }
        
        _logger.LogInformation("EditDeleteAsync completed successfully for id: {Id}, deleteId: {DeleteId}", id, deleteId);
        
        return await new Result()
            .SetData(true)
            .SetSuccessAsync(Messages.Sizes_EditDelete_Success);

    }

    /// <summary>
    /// Create sizes
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(SizeCreateDto dto, IHeaderDictionary header)
    {

        var result = await _sizeCreateValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            _logger.LogWarning("Validation failed for creating Size with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);
            
            return result;
        }
            

        var entity = _mapper.Map<Size>(dto);
        entity.IsActive = true;
        entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);

        await _sizeRepository.AddAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.Sizes_Create_Success);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Get size by id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        var entity = await _sizeRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (entity is null)
        {
            _logger.LogWarning("Size with ID {Id} not found", id);

            return await new Result()
                .SetErrorAsync(Messages.Sizes_Get_NotFound);
        }

        var sizeEditDto = _mapper.Map<SizeEditDto>(entity);

        return await new Result()
            .SetDataAsync(sizeEditDto);
    }

    /// <summary>
    /// Edit sizes
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(SizeEditDto dto)
    {
        dto ??= new SizeEditDto();

        var result = await _sizeEditValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            _logger.LogWarning("Validation failed for editing Size with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);
            
            return result;
        }

        var entity = await _sizeRepository
            .AsNoTracking()
            .FirstAsync(s => s.Id == dto.Id);

        _mapper.Map(dto, entity);

        await _sizeRepository.UpdateAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.Sizes_Edit_Success);

        return result;
    }

    /// <summary>
    /// Get gender
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetGenderAsync()
    {
        List<IdNameIntDto> data = Enumeration.GetAllWithInt<Gender>();

        return await new Result()
            .SetDataAsync(data.OrderBy(o => o.Name));
    }

    /// <summary>
    /// Get all active size by category and
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> GetAllActiveSizeByCategoryAndGender(GetSizeDto dto)
    {
        var results = _sizeRepository
            .AsNoTracking()
            .Where(w => w.CategoryId == dto.CategoryId && w.GenderId == dto.GenderId)
            .OrderBy(o => o.SizeName)
            .Select(s => new SizeActiveListDto()
            {
                Id = s.Id,
                SizeName = s.SizeName,
                SizeTitle = s.SizeTitle
            }).ToList();

        return await new Result()
            .SetDataAsync(results);
    }

    /// <summary>
    /// Get all sizes
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetAllSizesAsync()
    {

        var query = _sizeRepository
            .AsNoTracking()
            .OrderBy(o => o.SizeName)
            .Select(t => new SizeListDto()
            {
                Id = t.Id,
                CategoryName = t.Category.BrandName,
                CategoryId = t.CategoryId,
                GenderId = t.GenderId,
                GenderText = t.Gender.BrandName,
                SizeName = t.SizeName,
                SizeTitle = t.SizeTitle,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
            }).ToList();

        return await new Result()
            .SetDataAsync(query);
    }

    /// <summary>
    /// Clear cache
    /// </summary>
    private static void ClearCache()
    {
        SizeCacheManager.ClearCache();
    }

    /// <summary>
    /// Import sizes
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> ImportSizeAsync(List<SizeImportCreateDto> dto)
    {
        for (int i = 0; i < dto.Count;)
        {
            var sizeList = dto.Skip(i).Take(2000).ToList();

            DbCommand cmd = _context
                .LoadStoredProc("sp_InsertSize")
                .WithSqlParam("json", JsonConvert.SerializeObject(sizeList));

            var insertresult = await DbHelper
                .ExecuteStoredProcWithReturnList<SPResponseDto>(cmd);

            if (insertresult != null && insertresult.Count > 0)
            {
                _logger.LogWarning("Insert operation failed: {Error}", insertresult[0].ErrorMessage);
                
                return await new Result()
                    .SetErrorAsync(insertresult[0].ErrorMessage);
            }

            i += 2000;
        }

        return await new Result()
            .SetSuccessAsync(Messages.Sizes_Import_Success);
    }
}
