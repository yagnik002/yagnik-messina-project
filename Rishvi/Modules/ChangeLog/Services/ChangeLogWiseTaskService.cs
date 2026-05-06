using Rishvi.Modules.ChangeLog.Models.DTO;
using Rishvi.Modules.ChangeLog.Models;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.ChangeLog.Filters;
using Rishvi.Modules.ChangeLog.ListOrders;
using Task = Rishvi.Modules.Tasks.Models.Task;
using Rishvi.Modules.AdminUsers.Services;
namespace Rishvi.Modules.ChangeLog.Services;


/// <summary>
/// Service for handling change log.
/// </summary>
public class ChangeLogWiseTaskService : IChangeLogWiseTaskService
{
    private readonly IRepository<ChangeLogWiseTask> _changeLogWiseTaskRepository;
    private readonly IRepository<Task> _taskRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IAdminUserService _adminUserService;


    public ChangeLogWiseTaskService(
       IRepository<ChangeLogWiseTask> changeLogWiseTaskRepository,
       IMapper mapper,
       IUnitOfWork unitOfWork,
        IAdminUserService adminUserService,
        IRepository<Task> taskRepository)
    {
        _changeLogWiseTaskRepository = changeLogWiseTaskRepository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
        _adminUserService = adminUserService;
        _taskRepository = taskRepository;
    }

    /// <summary>
    /// Delete Change Log Wise Task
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
            var modules = _changeLogWiseTaskRepository
                .AsNoTracking()
                .Where(w => w.Id == item)
                .ToList();

            foreach (var childItem in modules)
            {
                _changeLogWiseTaskRepository.Delete(childItem.Id);
            }
            _changeLogWiseTaskRepository.Delete(item);
            deleteCount += 1;
            _unitOfWork.Commit();
        }

        var result = new Result()
            .SetSuccess(Messages.RecordDelete, deleteCount);

        return await System.Threading.Tasks.Task.FromResult(result);
    }

    /// <summary>
    /// Create Change Log Wise Task
    /// </summary>
    /// <param name="changeLogWiseTasks"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(List<ChangeLogWiseTask> dto, IHeaderDictionary header)
    {
        foreach (var changeLogWiseTask in dto)
        {
            changeLogWiseTask.CreatedById = DeserializeToken.GetLoggedInUserId(header);
            changeLogWiseTask.UpdatedById = DeserializeToken.GetLoggedInUserId(header);

            changeLogWiseTask.ChangeLogWiseTaskDescription = _taskRepository
                .Get()
                .Where(x => x.Id == changeLogWiseTask.TaskId)
                .FirstOrDefault()?.TaskTitle;

            await _changeLogWiseTaskRepository.AddAsync(changeLogWiseTask);
            await _unitOfWork.CommitAsync();
        }

        var result = new Result();
        return result.SetSuccess(Messages.RecordSaved);
    }

    /// <summary>
    /// Get Change Log Wise Task By Id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
        {
            return await new Result()
                .SetDataAsync(new ChangeLogWiseTask());
        }

        var entity = await _changeLogWiseTaskRepository
            .GetByIdAsync(id);

        return await new Result()
            .SetDataAsync(_mapper.Map<ChangeLogWiseTask>(entity));
    }

    /// <summary>
    /// Edit Change Log Wise Task
    /// </summary>
    /// <param name="entity"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(ChangeLogWiseTask changeLogWiseTasks, IHeaderDictionary header)
    {
        changeLogWiseTasks.CreatedById = DeserializeToken.GetLoggedInUserId(header);
        changeLogWiseTasks.UpdatedById = DeserializeToken.GetLoggedInUserId(header);

        await _changeLogWiseTaskRepository.UpdateAsync(changeLogWiseTasks);
        await _unitOfWork.CommitAsync();

        var result = new Result();

        await result.SetIdAsync(changeLogWiseTasks.Id);
        return result.SetSuccess(Messages.RecordSaved);
    }



    /// <summary>
    /// Get Change Log Wise Task
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> GetChangeLogWiseTaskAsync(ChangeLogWiseTaskFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new ChangeLogWiseTaskFilterDto();

        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _changeLogWiseTaskRepository
            .AsNoTracking()
            .Where(w => isAdministrator || w.CreatedById == loggedInUserId);

        query = new ChangeLogWiseTaskFilter(query, filter)
            .FilteredQuery();
        query = new ChangeLogWiseTaskListOrder(query, filter)
            .OrderByQuery();

        var data = query.Select(s => new ChangeLogWiseTaskDto
        {
            Id = s.Id,
            TaskId = s.TaskId,
            TaskTitle = s.Task.TaskTitle,
            ChangeLogWiseTaskDescription = s.ChangeLogWiseTaskDescription,
            ChangeLogId = s.ChangeLogId,
            ChangeLogDescription = s.ChangeLog.ChangeLogDescription,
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

        return await System.Threading.Tasks.Task.FromResult(result);
    }
}
