using Rishvi.Modules.Tasks.Models.DTO;
using Task = Rishvi.Modules.Tasks.Models.Task;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.Tasks.Filters;
using Rishvi.Modules.Tasks.ListOrders;
using Rishvi.Modules.AdminUsers.Services;

namespace Rishvi.Modules.Tasks.Services;


/// <summary>
/// Service responsible for managing tasks.
/// </summary>
public class TaskService : ITaskService
{
    private readonly IRepository<Task> _taskRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAdminUserService _adminUserService;

    private SqlContext _context { get; }


    public TaskService(
        IRepository<Task> taskRepository,
        SqlContext context,
        IUnitOfWork unitOfWork,
        IAdminUserService adminUserService)
    {
        _taskRepository = taskRepository;
        _context = context;
        _unitOfWork = unitOfWork;
        _adminUserService = adminUserService;

    }

    /// <summary>
    /// Delete Task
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
            var modules = _taskRepository
                .AsNoTracking()
                .Where(w => w.Id == item)
                .ToList();

            foreach (var childItem in modules)
            {
                _taskRepository.Delete(childItem.Id);
            }
            _taskRepository.Delete(item);
            deleteCount += 1;

            _unitOfWork.Commit();
        }

        var result = new Result()
            .SetSuccess(Messages.RecordDelete, deleteCount);

        return await System.Threading.Tasks.Task.FromResult(result);
    }

    /// <summary>
    /// Create Task
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(Task dto, IHeaderDictionary header)
    {
        dto.CreatedById = DeserializeToken.GetLoggedInUserId(header);
        dto.UpdatedById = DeserializeToken.GetLoggedInUserId(header);

        await _taskRepository.AddAsync(dto);
        await _unitOfWork.CommitAsync();

        var result = new Result();

        return result.SetSuccess(Messages.RecordSaved);
    }

    /// <summary>
    /// Get Task by Id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
        {
            return await new Result()
                .SetDataAsync(new Task());
        }

        var entity = await _taskRepository.GetByIdAsync(id);

        return await new Result()
            .SetDataAsync(entity);
    }

    /// <summary>
    /// Edit Task
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(Task dto, IHeaderDictionary header)
    {
        dto.CreatedById = DeserializeToken.GetLoggedInUserId(header);
        dto.UpdatedById = DeserializeToken.GetLoggedInUserId(header);

        await _taskRepository.UpdateAsync(dto);
        await _unitOfWork.CommitAsync();

        var result = new Result();

        await result.SetIdAsync(dto.Id);
        return result.SetSuccess(Messages.RecordSaved);
    }

    /// <summary>
    /// Get Tasks
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> GetTasksAsync(TaskFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new TaskFilterDto();

        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _taskRepository
            .AsNoTracking()
           .Where(w => isAdministrator || w.CreatedById == loggedInUserId);

        query = new TaskFilter(query, filter).FilteredQuery();
        query = new TasksListOrder(query, filter).OrderByQuery();

        var data = query.Select(s => new TaskDto()
        {
            Id = s.Id,
            TaskDescription = s.TaskDescription,
            TaskTitle = s.TaskTitle,
            CurrentTaskStatusId = s.CurrentTaskStatusId,
            ParentTaskId = s.ParentTaskId,
            Sequence = s.Sequence,
            TaskPriorityId = s.TaskPriorityId,
            TaskTypeId = s.TaskTypeId,
            CreatedAt = s.CreatedAt,
            CreatedById = s.CreatedById,
            UpdatedAt = s.UpdatedAt,
            UpdatedById = s.UpdatedById,
            TaskTypeName = s.TaskType.TaskTypeName,
            TaskStatusName = s.CurrentTaskStatus.TaskStatusName,
            TaskPriorityName = s.TaskPriority.TaskPriorityName,
            CreatedBy = s.CreatedBy.Name,
        });

        var result = await new Result()
            .SetPagingAsync(filter, data.Count());

        result.Data = data
            .ToPaged(result.Paging.Page, result.Paging.Size).ToList();

        return await System.Threading.Tasks.Task.FromResult(result);
    }
}
