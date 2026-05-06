using Rishvi.Modules.AdminUsers.Services;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.Tags.CacheManagers;
using Rishvi.Modules.Tags.Filters;
using Rishvi.Modules.Tags.ListOrders;
using Rishvi.Modules.Tags.Models.DTOs;
using Rishvi.Modules.Tags.Validators;

namespace Rishvi.Modules.Tags.Services;

/// <summary>
/// Service responsible for managing tags.
/// </summary>
public class TagsAdminService : ITagsAdminService
{
    private readonly IRepository<Models.Tags> _tagsRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly TagsCreateValidator _tagsCreateValidator;
    private readonly TagsEditValidator _tagsEditValidator;
    private readonly TagsDeleteValidator _tagsDeleteValidator;
    private readonly IAdminUserService _adminUserService;
    private readonly ILogger<TagsAdminService> _logger;
    private readonly IdsDtoValidator _idsDtoValidator;
    private SqlContext _context { get; }

    public TagsAdminService(
        IRepository<Models.Tags> tagsRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        TagsCreateValidator tagsCreateValidator,
        TagsEditValidator tagsEditValidator,
        TagsDeleteValidator tagsDeleteValidator,
        IAdminUserService adminUserService,
        SqlContext context,
        ILogger<TagsAdminService> logger,
        IdsDtoValidator idsDtoValidator)
    {
        _tagsRepository = tagsRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _tagsCreateValidator = tagsCreateValidator;
        _tagsEditValidator = tagsEditValidator;
        _tagsDeleteValidator = tagsDeleteValidator;
        _adminUserService = adminUserService;
        _context = context;
        _logger = logger;
        _idsDtoValidator = idsDtoValidator;
    }

    /// <summary>
    /// List of tags
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(TagsFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new TagsFilterDto();

        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _tagsRepository
            .AsNoTracking()
            .Where(w => isAdministrator || w.CreatedById == loggedInUserId)
            .Select(t => new TagsListDto
            {
                Id = t.Id,
                TagsName = t.TagsName,
                CreatedById = t.CreatedById,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
            });

        query = new TagsFilter(query, filter).FilteredQuery();
        query = new TagsListOrder(query, filter).OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size)
            .ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Get tags key value
    /// </summary>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> GetTagsKeyValue(IHeaderDictionary header)
    {
        var result = _tagsRepository
            .AsNoTracking()
            .Select(t => new TagsListDto
            {
                Id = t.Id,
                TagsName = t.TagsName,
            });

        return await new Result()
            .SetDataAsync(result);
    }

    /// <summary>
    /// Create tags
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(TagsCreateDto dto, IHeaderDictionary header)
    {
        var result = await _tagsCreateValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            _logger.LogWarning("Validation failed for creating Tag with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);

            return result;
        }

        var entity = _mapper.Map<Models.Tags>(dto);
        entity.IsActive = true;
        entity.Id = Guid.NewGuid();
        entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);

        await _tagsRepository.AddAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.Tags_Create_Success);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Edit tags
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(TagsEditDto dto)
    {
        dto ??= new TagsEditDto();

        var result = await _tagsEditValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            _logger.LogWarning("Validation failed for editing Tag with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);

            return result;
        }

        var entity = await _tagsRepository
            .AsNoTracking()
            .FirstAsync(s => s.Id == dto.Id);

        _mapper.Map(dto, entity);
        entity.IsActive = true;

        await _tagsRepository.UpdateAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.Tags_Edit_Success);

        return result;
    }

    /// <summary>
    /// Delete tags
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
                "Validation failed for deleting Tags with Ids: {Ids}, Message: {Message}, Errors: {Errors}",
                dto.Ids, result.Message, result.Errors);

            return result;
        }

        foreach (var id in dto.Ids)
        {
            await _tagsRepository.DeleteAsync(id);
        }

        await _unitOfWork.CommitAsync();

        ClearCache();

        var successMessage = string.Format(Messages.Common_Delete_Success, dto.Ids.Count);

        return await new Result()
            .SetData(true)
            .SetSuccessAsync(successMessage);
    }

    /// <summary>
    /// Get tags by id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        var entity = await _tagsRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (entity is null)
        {
            _logger.LogWarning("Tag with ID {Id} not found", id);

            return await new Result()
                .SetErrorAsync(Messages.Tags_Get_NotFound);
        }

        var tagsEditDto = _mapper.Map<TagsEditDto>(entity);

        return await new Result()
            .SetDataAsync(tagsEditDto);
    }

    /// <summary>
    /// Clear cache
    /// </summary>
    private static void ClearCache()
    {
        TagsCacheManager.ClearCache();
    }

    /// <summary>
    /// Search tags
    /// </summary>
    /// <param name="search"></param>
    /// <returns></returns>
    public async Task<Result> SearchAsync(string search)
    {
        if (!string.IsNullOrEmpty(search) && search.Length >= 2)
        {
            _logger.LogInformation("Searching Tags with term: {Search}", search);
            var tags = _tagsRepository
                .AsNoTracking()
                .Where(w => w.TagsName.Contains(search))
                .Select(t => new { Id = t.Id, TagsName = t.TagsName }).Take(5);

            return await new Result()
                .SetDataAsync(tags);
        }
        else
        {
            _logger.LogWarning("Invalid search term provided. Term: {Search}", search);
            return new Result();
        }
    }
}
