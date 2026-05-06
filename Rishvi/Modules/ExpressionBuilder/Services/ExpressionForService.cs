using Rishvi.Modules.AdminUsers.Services;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.ExpressionBuilder.CacheManagers;
using Rishvi.Modules.ExpressionBuilder.Filters;
using Rishvi.Modules.ExpressionBuilder.ListOrders;
using Rishvi.Modules.ExpressionBuilder.Models;
using Rishvi.Modules.ExpressionBuilder.Models.DTOs;
using Rishvi.Modules.ExpressionBuilder.Validators;

using System.Data.Common;

namespace Rishvi.Modules.ExpressionBuilder.Services;

/// <summary>
/// Service for managing expression for
/// </summary>
public class ExpressionForAdminService : IExpressionForAdminService
{
    private readonly IRepository<ExpressionFor> _expressionForRepository;
    private readonly IRepository<Models.ExpressionBuilder> _expressionBuilderRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ExpressionForCreateValidator _expressionForCreateValidator;
    private readonly ExpressionForEditValidator _expressionForEditValidator;
    private readonly ExpressionForDeleteValidator _expressionForDeleteValidator;
    private readonly IAdminUserService _adminUserService;
    private SqlContext _context { get; }

    public ExpressionForAdminService(
        IRepository<ExpressionFor> expressionForRepository,
        IRepository<Models.ExpressionBuilder> expressionBuilderRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ExpressionForCreateValidator expressionForCreateValidator,
        ExpressionForEditValidator expressionForEditValidator,
        ExpressionForDeleteValidator expressionForDeleteValidator,
        IAdminUserService adminUserService,
        SqlContext context)
    {
        _expressionForRepository = expressionForRepository;
        _expressionBuilderRepository = expressionBuilderRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _expressionForCreateValidator = expressionForCreateValidator;
        _expressionForEditValidator = expressionForEditValidator;
        _expressionForDeleteValidator = expressionForDeleteValidator;
        _adminUserService = adminUserService;
        _context = context;
    }

    /// <summary>
    /// List all expression for
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(ExpressionForFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new ExpressionForFilterDto();

        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _expressionForRepository
            .AsNoTracking()
            .Where(w => isAdministrator || w.CreatedById == loggedInUserId)
            .Select(t => new ExpressionForListDto
            {
                Id = t.Id,
                Name = t.Name,
                CreatedById = t.CreatedById,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
            });

        query = new ExpressionForFilter(query, filter)
            .FilteredQuery();
        query = new ExpressionForListOrder(query, filter)
            .OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size).ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Create expression for
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(ExpressionForCreateDto dto, IHeaderDictionary header)
    {
        var result = await _expressionForCreateValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
            return result;

        var entity = _mapper.Map<ExpressionFor>(dto);
        entity.IsActive = true;
        entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);

        await _expressionForRepository.AddAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Edit expression for
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(ExpressionForEditDto dto)
    {
        dto ??= new ExpressionForEditDto();

        var result = await _expressionForEditValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }

        var entity = await _expressionForRepository
            .AsNoTracking()
            .FirstAsync(s => s.Id == dto.Id);

        _mapper.Map(dto, entity);
        entity.IsActive = true;

        await _expressionForRepository.UpdateAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        return result;
    }

    /// <summary>
    /// Delete expression for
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

            var result = await _expressionForDeleteValidator
                .ValidateResultAsync(dto?.Ids);

            if (!result.Success)
                return result;

            var alreadyUsedExpressionForIds = new List<Guid>();
            var alreadyUsedExpressionForIds1 = _expressionBuilderRepository
                .AsNoTracking()
                .Where(a => dto.Ids.Contains(a.ExpressionForId))
                .Select(s => s.ExpressionForId).ToList();

            alreadyUsedExpressionForIds.AddRange(alreadyUsedExpressionForIds1);

            if (alreadyUsedExpressionForIds.Count != 0)
            {
                return await new Result()
                    .SetData(false)
                    .SetSuccessAsync("Total 0 record(s) has been deleted and it is used with other record(s) because we have found " + alreadyUsedExpressionForIds.Count + " record(s) use this expression for to other screen.");
            }
            else
            {
                foreach (var id in dto.Ids)
                {
                    await _expressionForRepository.DeleteAsync(id);
                }

                await _unitOfWork.CommitAsync();

                ClearCache();

                return await new Result()
                    .SetData(true)
                    .SetSuccessAsync("Total " + dto.Ids.Count + " record(s) has been deleted.");
            }
        }
        catch (Exception ex)
        {
            if (ex.Message.Contains("The DELETE statement conflicted with the REFERENCE constraint \"FK_ExpressionBuilder_ExpressionFor_ExpressionForId\". "))
                return await new Result()
                    .SetErrorAsync("Can not delete this expression for. this expression for is already in used.");
            else
                return await new Result()
                    .SetErrorAsync(ex.Message);
        }
    }

    /// <summary>
    /// Get expression for by id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> EditDeleteAsync(Guid id, Guid deleteId)
    {

        if (deleteId == id)
            return await new Result()
                .SetData(false)
                .SetErrorAsync("Record should be different");

        var entity = await _expressionBuilderRepository
            .AsNoTracking()
            .Where(s => s.ExpressionForId == deleteId).ToListAsync();

        if (entity == null)
        {
            return new Result() { Success = false };
        }

        DbCommand cmd = _context
            .LoadStoredProc("sp_EditDeleteExpressionFor")
            .WithSqlParam("@id", id)
            .WithSqlParam("@deleteId", deleteId);

        DbHelper.ExecuteStoredProc<dynamic>(cmd);

        return await new Result()
            .SetData(true)
            .SetSuccessAsync("Record assigned successfully.");
    }

    /// <summary>
    /// Get expression for by id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        var ExpressionForEditDto = new ExpressionForEditDto();

        if (id == Guid.Empty)
        {
            return await new Result()
                .SetDataAsync(ExpressionForEditDto);
        }

        var entity = await _expressionForRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        ExpressionForEditDto = _mapper.Map<ExpressionForEditDto>(entity);

        return await new Result()
            .SetDataAsync(ExpressionForEditDto);
    }

    /// <summary>
    /// Clear cache
    /// </summary>
    private static void ClearCache()
    {
        ExpressionForCacheManager.ClearCache();
    }

    /// <summary>
    /// Import expression for
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> ImportExpressionForAsync(List<ExpressionForImportCreateDto> dto)
    {
        for (int i = 0; i < dto.Count;)
        {
            var ExpressionForList = dto.Skip(i).Take(2000).ToList();

            DbCommand cmd = _context
                .LoadStoredProc("sp_InsertExpressionFor")
                .WithSqlParam("json", JsonConvert.SerializeObject(ExpressionForList));

            var insertresult = await DbHelper.ExecuteStoredProcWithReturnList<SPResponseDto>(cmd);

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
    /// Get expression for dropdown
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetExpressionForDropdown()
    {
        var results = _expressionForRepository
            .AsNoTracking()
            .OrderBy(o => o.Name)
            .Select(s => new IdNameDto()
            {
                Id = s.Id,
                Name = s.Name
            }).ToList();

        return await new Result()
            .SetDataAsync(results);
    }
}
