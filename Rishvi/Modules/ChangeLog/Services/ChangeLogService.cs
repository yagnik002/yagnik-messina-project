using Rishvi.Modules.ChangeLog.Models.DTO;
using Rishvi.Modules.ChangeLog.Models;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.ChangeLog.Filters;
using Rishvi.Modules.ChangeLog.ListOrders;
using Rishvi.Modules.AdminUsers.Services;

namespace Rishvi.Modules.ChangeLog.Services;

/// <summary>
/// Service for handling change log.
/// </summary>
public class ChangeLogService : IChangeLogService
{
    private readonly IRepository<ChangeLogs> _changeLogRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IAdminUserService _adminUserService;

    private SqlContext _context { get; }

    public ChangeLogService(
       IRepository<ChangeLogs> changeLogRepository,
       IMapper mapper,
       SqlContext context,
       IUnitOfWork unitOfWork,
        IAdminUserService adminUserService)
    {
        _changeLogRepository = changeLogRepository;
        _mapper = mapper;
        _context = context;
        _unitOfWork = unitOfWork;
        _adminUserService = adminUserService;
    }

    /// <summary>
    /// Delete Change Log
    /// </summary>
    /// <param name="ids"></param>
    /// <returns></returns>
    public async Task<Result> DeleteAsync(IList<Guid> ids)
    {
        if (ids == null || ids.Count == 0)
        {
            return new Result()
                .SetError(Messages.SelectAtLeastOneItemFromList);
        }


        int deleteCount = 0;

        foreach (var item in ids)
        {
            var modules = _changeLogRepository
                .AsNoTracking()
                .Where(w => w.Id == item)
                .ToList();

            foreach (var childItem in modules)
            {
                _changeLogRepository.Delete(childItem.Id);
            }
            _changeLogRepository.Delete(item);

            deleteCount += 1;

            _unitOfWork.Commit();
        }

        var result = new Result()
            .SetSuccess(Messages.RecordDelete, deleteCount);

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Create Change Log
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(ChangeLogs dto, IHeaderDictionary header)
    {
        dto.CreatedById = DeserializeToken.GetLoggedInUserId(header);
        dto.PublishedById = DeserializeToken.GetLoggedInUserId(header);
        dto.UpdatedById = DeserializeToken.GetLoggedInUserId(header);

        await _changeLogRepository.AddAsync(dto);
        await _unitOfWork.CommitAsync();

        var result = new Result();

        return result.SetSuccess(Messages.RecordSaved);
    }

    /// <summary>
    /// Get Change Log By Id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
        {
            return await new Result()
                .SetDataAsync(new ChangeLogs());
        }

        var entity = await _changeLogRepository.GetByIdAsync(id);

        return await new Result()
            .SetDataAsync(_mapper.Map<ChangeLogs>(entity));
    }

    /// <summary>
    /// Edit Change Log
    /// </summary>
    /// <param name="entity"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(ChangeLogs dto, IHeaderDictionary header)
    {
        dto.CreatedById = DeserializeToken.GetLoggedInUserId(header);
        dto.UpdatedById = DeserializeToken.GetLoggedInUserId(header);
        dto.PublishedById = DeserializeToken.GetLoggedInUserId(header);

        await _changeLogRepository.UpdateAsync(dto);
        await _unitOfWork.CommitAsync();
        var result = new Result();

        await result.SetIdAsync(dto.Id);
        return result.SetSuccess(Messages.RecordSaved);
    }

    /// <summary>
    /// Get Change Logs
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> GetChangeLogsAsync(ChangeLogFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new ChangeLogFilterDto();

        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _changeLogRepository
            .AsNoTracking()
            .Where(w => isAdministrator || w.CreatedById == loggedInUserId);

        query = new ChangeLogFilter(query, filter)
            .FilteredQuery();
        query = new ChangeLogListOrder(query, filter)
            .OrderByQuery();

        var data = query.Select(s => new ChangeLogDto()
        {
            Id = s.Id,
            ChangeLogDescription = s.ChangeLogDescription,
            VersionId = s.VersionId,
            VersionNumber = s.Version.VersionNumber,
            CreatedAt = s.CreatedAt,
            CreatedBy = s.CreatedBy.Name,
            CreatedById = s.CreatedById,
            UpdatedAt = s.UpdatedAt,
            UpdatedById = s.UpdatedById,
            PublishedById = s.PublishedById,
            PublishedAt = s.PublishedAt
        });

        var result = await new Result()
            .SetPagingAsync(filter, data.Count());

        result.Data = data
            .ToPaged(result.Paging.Page, result.Paging.Size)
            .ToList();

        return await Task.FromResult(result);
    }
}
