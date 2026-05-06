using Rishvi.Modules.Tasks.Models.DTO;
using TaskStatus = Rishvi.Modules.Tasks.Models.TaskStatus;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.Tasks.Filters;
using Rishvi.Modules.Tasks.ListOrders;
using Rishvi.Modules.AdminUsers.Services;

namespace Rishvi.Modules.Tasks.Services;


/// <summary>
/// Service responsible for managing Task Status.
/// </summary>
public class TaskStatusService : ITaskStatusService
{
    private readonly IRepository<TaskStatus> _taskStatusRepository;
    private readonly IUnitOfWork _unitOfWork;
    private SqlContext _context { get; }
    private readonly IAdminUserService _adminUserService;


    public TaskStatusService(
       IRepository<TaskStatus> TaskStatusRepository,
       SqlContext context,
       IUnitOfWork unitOfWork,
       IAdminUserService adminUserService)
    {
        _taskStatusRepository = TaskStatusRepository;
        _context = context;
        _unitOfWork = unitOfWork;
        _adminUserService = adminUserService;
    }

    /// <summary>
    /// Delete Task Status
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
            var modules = _taskStatusRepository
                .AsNoTracking()
                .Where(w => w.Id == item)
                .ToList();

            foreach (var childItem in modules)
            {
                _taskStatusRepository.Delete(childItem.Id);
            }
            _taskStatusRepository.Delete(item);
            deleteCount += 1;

            _unitOfWork.Commit();
        }

        var result = new Result()
            .SetSuccess(Messages.RecordDelete, deleteCount);

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Create Task Status
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(TaskStatus dto, IHeaderDictionary header)
    {
        dto.CreatedById = DeserializeToken.GetLoggedInUserId(header);
        dto.UpdatedById = DeserializeToken.GetLoggedInUserId(header);

        await _taskStatusRepository.AddAsync(dto);
        await _unitOfWork.CommitAsync();

        var result = new Result();

        return result.SetSuccess(Messages.RecordSaved);
    }

    /// <summary>
    /// Get Task Status by Id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
        {
            return await new Result()
                .SetDataAsync(new TaskStatus());
        }

        var entity = await _taskStatusRepository
            .GetByIdAsync(id);

        return await new Result()
            .SetDataAsync(entity);
    }

    /// <summary>
    /// Edit Task Status
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(TaskStatus dto, IHeaderDictionary header)
    {
        dto.CreatedById = DeserializeToken.GetLoggedInUserId(header);
        dto.UpdatedById = DeserializeToken.GetLoggedInUserId(header);

        await _taskStatusRepository.UpdateAsync(dto);
        await _unitOfWork.CommitAsync();

        var result = new Result();

        await result.SetIdAsync(dto.Id);
        return result.SetSuccess(Messages.RecordSaved);
    }

    /// <summary>
    /// Get Task Status
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> GetTaskStatusAsync(TaskStatusFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new TaskStatusFilterDto();

        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _taskStatusRepository
            .AsNoTracking()
            .Where(w => isAdministrator || w.CreatedById == loggedInUserId);

        query = new TaskStatusFilter(query, filter).FilteredQuery();
        query = new TaskStatusListOrder(query, filter).OrderByQuery();

        var data = query.Select(s => new TaskStatusDto()
        {
            Id = s.Id,
            IsDeployed = s.IsDeployed,
            IsCompleted = s.IsCompleted,
            IsPending = s.IsPending,
            TaskStatusCssClass = s.TaskStatusCssClass,
            TaskStatusIcon = s.TaskStatusIcon,
            TaskStatusName = s.TaskStatusName,
            CreatedAt = s.CreatedAt,
            CreatedById = s.CreatedById,
            UpdatedAt = s.UpdatedAt,
            UpdatedById = s.UpdatedById,
            CreatedBy = s.CreatedBy.Name,
        });

        var result = await new Result()
            .SetPagingAsync(filter, data.Count());

        result.Data = data
            .ToPaged(result.Paging.Page, result.Paging.Size)
            .ToList();

        return await Task.FromResult(result);
    }
}
