using Rishvi.Modules.AdminUsers.Services;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.ReleaseNotes.CacheManagers;
using Rishvi.Modules.ReleaseNotes.Filters;
using Rishvi.Modules.ReleaseNotes.ListOrders;
using Rishvi.Modules.ReleaseNotes.Models;
using Rishvi.Modules.ReleaseNotes.Models.DTOs;
using Rishvi.Modules.ReleaseNotes.Validators;

namespace Rishvi.Modules.ReleaseNotes.Services;

/// <summary>
/// Represents a service for ReleaseNotes entities.
/// </summary>
public class ReleaseNotesService : IReleaseNotesService
{
    private readonly IRepository<ReleaseNote> _repository;
    private readonly IUnitOfWork _unitOfWork;

    private readonly IMapper _mapper;

    private readonly ReleaseNoteCreateValidator _releaseNoteCreateValidator;
    private readonly ReleaseNoteEditValidator _releaseNoteEditValidator;
    private readonly ReleaseNoteDeleteValidator _releaseNoteDeleteValidator;
    private readonly IdsDtoValidator _idsDtoValidator;
    private readonly ILogger<ReleaseNotesService> _logger;

    public ReleaseNotesService(
        IRepository<ReleaseNote> repository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ReleaseNoteCreateValidator releaseNoteCreateValidator,
        ReleaseNoteEditValidator releaseNoteEditValidator,
        ReleaseNoteDeleteValidator releaseNoteDeleteValidator,
        ILogger<ReleaseNotesService> logger,
        IdsDtoValidator idsDtoValidator)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;

        _mapper = mapper;

        _releaseNoteCreateValidator = releaseNoteCreateValidator;
        _releaseNoteEditValidator = releaseNoteEditValidator;
        _releaseNoteDeleteValidator = releaseNoteDeleteValidator;
        _logger = logger;
        _idsDtoValidator = idsDtoValidator;
    }

    /// <summary>
    /// Lists all ReleaseNotes
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(
        ReleaseNoteFilterDto dto,
        IHeaderDictionary header)
    {
        var filter = dto ?? new ReleaseNoteFilterDto();

        var query = _repository
            .AsNoTracking()
            .Select(t => new ReleaseNoteListDto()
            {
                Id = t.Id,
                Title = t.Title,
                ReleaseDate = t.ReleaseDate,
                Note = t.Note,
                CreatedById = t.CreatedById,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
            });

        query = new ReleaseNoteFilter(query, filter)
            .FilteredQuery();

        query = new ReleaseNoteListOrder(query, filter)
            .OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size)
            .ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Get ReleaseNotes by id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        var entity = await _repository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (entity is null)
        {
            _logger.LogWarning("ReleaseNotes with ID {Id} not found", id);

            return await new Result()
                .SetErrorAsync(Messages.ReleaseNotes_Get_NotFound);
        }

        var reasonDto = _mapper.Map<ReleaseNoteGetById>(entity);

        return await new Result()
            .SetDataAsync(reasonDto);
    }

    /// <summary>
    /// Get all ReleaseNotes
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetAllReleaseNotesAsync()
    {
        var reasons = await _repository
            .AsNoTracking()
            .Select(t => new ReleaseNoteListDto()
            {
                Id = t.Id,
                Title = t.Title,
                ReleaseDate = t.ReleaseDate,
                Note = t.Note,
                CreatedById = t.CreatedById,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
            })
            .ToListAsync();

        var result = await new Result()
            .SetDataAsync(reasons);

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Creates a new ReleaseNote
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(
        ReleaseNoteCreateDto dto,
        IHeaderDictionary header)
    {
        var result = await _releaseNoteCreateValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            _logger.LogWarning("Validation failed for creating ReleaseNote with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);
            
            return result;
        }

        var entity = _mapper.Map<ReleaseNote>(dto);
        entity.CreatedAt = DateTime.Now;
        entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);

        await _repository
            .AddAsync(entity);

        await _unitOfWork
            .CommitAsync();

        await result
            .SetIdAsync(entity.Id);

        await result
            .SetSuccessAsync(Messages.ReleaseNotes_Create_Success);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Edits an existing ReleaseNote
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(ReleaseNoteEditDto dto)
    {
        var result = await _releaseNoteEditValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            _logger.LogWarning("Validation failed for editing ReleaseNote with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);
            
            return result;
        }

        var entity = await _repository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == dto.Id);

        if (entity is null)
        {
            _logger.LogWarning("Entity not found or provided Id '{DeviceId}' is invalid.", dto.Id);
            
            return await new Result()
                .SetErrorAsync(Messages.Common_IdRequired);
        }

        _mapper.Map(dto, entity);
        entity.UpdatedAt = DateTime.Now;

        await _repository
            .UpdateAsync(entity);

        await _unitOfWork
            .CommitAsync();

        await result
            .SetIdAsync(entity.Id);

        await result
            .SetSuccessAsync(Messages.ReleaseNotes_Edit_Success);

        return result;
    }

    /// <summary>
    /// Deletes ReleaseNotes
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
                "Validation failed for deleting ReleaseNotes with Ids: {Ids}, Message: {Message}, Errors: {Errors}",
                dto.Ids, result.Message, result.Errors);

            return result;
        }

        foreach (var id in dto.Ids)
        {
            await _repository
                .DeleteAsync(id);
        }

        await _unitOfWork
            .CommitAsync();

        ClearCache();

        var successMessage = string.Format(Messages.Common_Delete_Success, dto.Ids.Count);

        return await new Result()
            .SetData(true)
            .SetSuccessAsync(successMessage);
    }

    /// <summary>
    /// Clear cache
    /// </summary>
    private static void ClearCache()
    {
        ReleaseNotesCacheManager.ClearCache();
    }
}
