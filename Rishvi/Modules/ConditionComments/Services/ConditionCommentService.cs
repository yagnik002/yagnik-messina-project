using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.ConditionComments.CacheManagers;
using Rishvi.Modules.ConditionComments.Filters;
using Rishvi.Modules.ConditionComments.ListOrders;
using Rishvi.Modules.ConditionComments.Models;
using Rishvi.Modules.ConditionComments.Models.DTOs;
using Rishvi.Modules.ConditionComments.Validators;
using System.Data.Common;
using Rishvi.Modules.AdminUsers.Services;


namespace Rishvi.Modules.ConditionComments.Services;


/// <summary>
/// Service for handling condition comment.
/// </summary>
public class ConditionCommentAdminService : IConditionCommentAdminService
{
    private readonly IRepository<ConditionComment> _conditionCommentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ConditionCommentCreateValidator _conditionCommentCreateValidator;
    private readonly ConditionCommentEditValidator _conditionCommentEditValidator;
    private readonly ConditionCommentDeleteValidator _conditionCommentDeleteValidator;
    private readonly IAdminUserService _adminUserService;
    private readonly IdsDtoValidator _idsDtoValidator;
    private readonly ILogger<ConditionCommentAdminService> _logger;
    private SqlContext _context { get; }

    public ConditionCommentAdminService(
        IRepository<ConditionComment> conditionCommentRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ConditionCommentCreateValidator conditionCommentCreateValidator,
        ConditionCommentEditValidator conditionCommentEditValidator,
        ConditionCommentDeleteValidator conditionCommentDeleteValidator,
        IAdminUserService adminUserService,
        SqlContext context,
        ILogger<ConditionCommentAdminService> logger,
        IdsDtoValidator idsDtoValidator)
    {
        _conditionCommentRepository = conditionCommentRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _conditionCommentCreateValidator = conditionCommentCreateValidator;
        _conditionCommentEditValidator = conditionCommentEditValidator;
        _conditionCommentDeleteValidator = conditionCommentDeleteValidator;
        _adminUserService = adminUserService;
        _context = context;
        _logger = logger;
        _idsDtoValidator = idsDtoValidator;
    }

    /// <summary>
    /// List condition comment.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(ConditionCommentFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new ConditionCommentFilterDto();

        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _conditionCommentRepository
            .AsNoTracking()
            .Where(w => isAdministrator || w.CreatedById == loggedInUserId)
            .Select(t => new ConditionCommentListDto
            {
                Id = t.Id,
                ConditionCommentName = t.ConditionCommentName,
                CreatedById = t.CreatedById,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
            });

        query = new ConditionCommentFilter(query, filter)
            .FilteredQuery();
        query = new ConditionCommentListOrder(query, filter)
            .OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size)
            .ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Create condition comment.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(ConditionCommentCreateDto dto, IHeaderDictionary header)
    {
        var result = await _conditionCommentCreateValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            _logger.LogWarning("Validation failed for creating Condition Comment with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);
            
            return result;
        }

        var entity = _mapper.Map<ConditionComment>(dto);
        entity.IsActive = true;
        entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);

        await _conditionCommentRepository.AddAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.ConditionComments_Create_Success);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Edit condition comment.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(ConditionCommentEditDto dto)
    {
        dto ??= new ConditionCommentEditDto();

        var result = await _conditionCommentEditValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            _logger.LogWarning("Validation failed for editing Condition Comment with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);
            
            return result;
        }

        var entity = await _conditionCommentRepository
            .AsNoTracking()
            .FirstAsync(s => s.Id == dto.Id);

        _mapper.Map(dto, entity);
        entity.IsActive = true;

        await _conditionCommentRepository.UpdateAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.ConditionComments_Edit_Success);

        return result;
    }

    /// <summary>
    /// Delete condition comment.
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
                "Validation failed for deleting Condition Comment with Ids: {Ids}, Message: {Message}, Errors: {Errors}",
                dto.Ids, result.Message, result.Errors);

            return result;
        }

        foreach (var id in dto.Ids)
        {
            await _conditionCommentRepository.DeleteAsync(id);
        }

        await _unitOfWork.CommitAsync();

        ClearCache();
        
        var successMessage = string.Format(Messages.Common_Delete_Success, dto.Ids.Count);

        return await new Result()
            .SetData(true)
            .SetSuccessAsync(successMessage);
    }

    /// <summary>
    /// Get condition comment by id.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        var entity = await _conditionCommentRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (entity is null)
        {
            _logger.LogWarning("Condition Comment with ID {Id} not found", id);

            return await new Result()
                .SetErrorAsync(Messages.ConditionComments_Get_NotFound);
        }

        var conditionCommentEditDto = _mapper.Map<ConditionCommentEditDto>(entity);

        return await new Result()
            .SetDataAsync(conditionCommentEditDto);
    }

    /// <summary>
    /// Clear cache.
    /// </summary>
    private static void ClearCache()
    {
        ConditionCommentCacheManager.ClearCache();
    }

    /// <summary>
    /// Import condition comment.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> ImportConditionCommentAsync(List<ConditionCommentImportCreateDto> dto)
    {
        for (int i = 0; i < dto.Count;)
        {
            var ConditionCommentList = dto.Skip(i).Take(2000).ToList();

            DbCommand cmd = _context
                .LoadStoredProc("sp_InsertConditionComment")
                .WithSqlParam("json", JsonConvert.SerializeObject(ConditionCommentList));

            var insertresult = await DbHelper.ExecuteStoredProcWithReturnList<SPResponseDto>(cmd);

            if (insertresult != null && insertresult.Count > 0)
            {
                _logger.LogWarning("Insert operation failed: {Error}", insertresult[0].ErrorMessage);
                
                return await new Result()
                    .SetErrorAsync(insertresult[0].ErrorMessage);
            }

            i += 2000;
        }

        return await new Result()
            .SetSuccessAsync(Messages.ConditionComments_Import_Success);
    }

    /// <summary>
    /// Search condition comment.
    /// </summary>
    /// <param name="search"></param>
    /// <returns></returns>
    public async Task<Result> SearchAsync(string search)
    {
        if (!string.IsNullOrEmpty(search) && search.Length >= 2)
        {
            _logger.LogInformation("Searching Condition Comment with term: {Search}", search);
            
            var ConditionComment = _conditionCommentRepository
                .AsNoTracking()
                .Where(w => w.ConditionCommentName.Contains(search))
                .Select(t => new { Id = t.Id, ConditionCommentName = t.ConditionCommentName }).Take(5);

            return await new Result()
                .SetDataAsync(ConditionComment);
        }
        else
        {
            _logger.LogWarning("Invalid search term provided. Term: {Search}", search);
            
            return new Result();
        }
    }
}
