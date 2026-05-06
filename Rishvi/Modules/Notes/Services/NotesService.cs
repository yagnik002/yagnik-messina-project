using Rishvi.Modules.AdminUsers.Services;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.Notes.CacheManagers;
using Rishvi.Modules.Notes.Filters;
using Rishvi.Modules.Notes.ListOrders;
using Rishvi.Modules.Notes.Models.DTOs;
using Rishvi.Modules.Notes.Validators;

namespace Rishvi.Modules.Notes.Services;


/// <summary>
/// Service for managing notes
/// </summary>
public class NotesAdminService : INotesAdminService
{
    private readonly IRepository<Models.Notes> _notesRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly NotesCreateValidator _notesCreateValidator;
    private readonly NotesEditValidator _notesEditValidator;
    private readonly NotesDeleteValidator _notesDeleteValidator;
    private readonly IAdminUserService _adminUserService;
    private readonly ILogger<NotesAdminService> _logger;

    public NotesAdminService(
        IRepository<Models.Notes> notesRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        NotesCreateValidator notesCreateValidator,
        NotesEditValidator notesEditValidator,
        NotesDeleteValidator notesDeleteValidator,
        IAdminUserService adminUserService,
        ILogger<NotesAdminService> logger)
    {
        _notesRepository = notesRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _notesCreateValidator = notesCreateValidator;
        _notesEditValidator = notesEditValidator;
        _notesDeleteValidator = notesDeleteValidator;
        _adminUserService = adminUserService;
        _logger = logger;
    }

    /// <summary>
    /// Lists all notes
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(NotesFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new NotesFilterDto();

        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _notesRepository
            .AsNoTracking()
            .Where(w => isAdministrator ||w.CreatedById == loggedInUserId)
            .Select(t => new NotesListDto
            {
                Id = t.Id,
                NoteName = t.NoteName,
                CreatedById = t.CreatedById,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
            });

        query = new NotesFilter(query, filter)
            .FilteredQuery();
        query = new NotesListOrder(query, filter)
            .OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size)
            .ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Creates a new note
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(NotesCreateDto dto, IHeaderDictionary header)
    {
        var result = await _notesCreateValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            _logger.LogWarning("Validation failed for creating Note with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);
            
            return result;
        }
            

        var entity = _mapper.Map<Models.Notes>(dto);
        entity.IsActive = true;
        entity.Id = Guid.NewGuid();
        entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);

        await _notesRepository.AddAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.Notes_Create_Success);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Edits an existing note
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(NotesEditDto dto)
    {
        dto ??= new NotesEditDto();

        var result = await _notesEditValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            _logger.LogWarning("Validation failed for editing Note with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);
            
            return result;
        }

        var entity = await _notesRepository
            .AsNoTracking()
            .FirstAsync(s => s.Id == dto.Id);

        _mapper.Map(dto, entity);
        entity.IsActive = true;

        await _notesRepository.UpdateAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.Notes_Edit_Success);

        return result;
    }

    /// <summary>
    /// Deletes notes
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> DeleteAsync(IdsDto dto)
    {
        if (dto == null || dto.Ids.Count == 0)
        {
            return await new Result()
                .SetErrorAsync(Messages.Common_Delete_IdNotProvided);
        }

        var result = await _notesDeleteValidator
            .ValidateResultAsync(dto?.Ids);

        if (!result.Success)
        {
            _logger.LogWarning(
                "Validation failed for deleting Notes with Ids: {Ids}, Message: {Message}, Errors: {Errors}",
                dto.Ids, result.Message, result.Errors);
            
            return result;
        }
            

        foreach (var id in dto.Ids)
        {
            await _notesRepository.DeleteAsync(id);
        }

        await _unitOfWork.CommitAsync();

        ClearCache();
        
        var successMessage = string.Format(Messages.Common_Delete_Success, dto.Ids.Count);

        return await new Result()
            .SetData(true)
            .SetSuccessAsync(successMessage);
    }

    /// <summary>
    /// Get note by id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        var entity = await _notesRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (entity == null)
        {
            _logger.LogWarning("Note with ID {Id} not found", id);

            return await new Result()
                .SetErrorAsync(Messages.Notes_Get_NotFound);
        }

        var notesEditDto = _mapper.Map<NotesEditDto>(entity);

        return await new Result()
            .SetDataAsync(notesEditDto);
    }

    /// <summary>
    /// Clear cache
    /// </summary>
    private static void ClearCache()
    {
        NotesCacheManager.ClearCache();
    }

    /// <summary>
    /// Search notes
    /// </summary>
    /// <param name="search"></param>
    /// <returns></returns>
    public async Task<Result> SearchAsync(string search)
    {
        if (!string.IsNullOrEmpty(search) && search.Length >= 2)
        {
            _logger.LogInformation("Searching Notes with term: {Search}", search);
            var Notes = _notesRepository
                .AsNoTracking()
                .Where(w => w.NoteName.Contains(search))
                .Select(t => new
                {
                    Id = t.Id, 
                    NoteName = t.NoteName
                }).Take(5);

            return await new Result()
                .SetDataAsync(Notes);
        }
        else
        {
            _logger.LogWarning("Invalid search term provided. Term: {Search}", search);
            return new Result();
        }
    }
}
