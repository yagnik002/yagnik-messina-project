using Rishvi.Modules.Tasks.Models.DTO;
using Rishvi.Modules.Tasks.Models;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.Tasks.Filters;
using Rishvi.Modules.Tasks.ListOrders;
using Rishvi.Modules.AdminUsers.Services;

namespace Rishvi.Modules.Tasks.Services;

/// <summary>
/// Service responsible for managing TaskPriority entities.
/// </summary>
public class TaskPriorityService : ITaskPriorityService
{
    private readonly IRepository<TaskPriority> _taskPriorityRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private SqlContext _context { get; }
    private readonly IAdminUserService _adminUserService;


    public TaskPriorityService(
       IRepository<TaskPriority> TaskPriorityRepository,
       IMapper mapper,
       SqlContext context,
       IUnitOfWork unitOfWork,
       IAdminUserService adminUserService)
    {
        _taskPriorityRepository = TaskPriorityRepository;
        _mapper = mapper;
        _context = context;
        _unitOfWork = unitOfWork;
        _adminUserService = adminUserService;
    }


    /// <summary>
    /// Delete Task Type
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
            var modules = _taskPriorityRepository
                .AsNoTracking()
                .Where(w => w.Id == item)
                .ToList();

            foreach (var childItem in modules)
            {
                _taskPriorityRepository.Delete(childItem.Id);
            }

            _taskPriorityRepository.Delete(item);
            deleteCount += 1;

            _unitOfWork.Commit();
        }

        var result = new Result()
            .SetSuccess(Messages.RecordDelete, deleteCount);

        return await System.Threading.Tasks.Task.FromResult(result);
    }

    /// <summary>
    /// Create Task Type
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(TaskPriority dto, IHeaderDictionary header)
    {
        dto.CreatedById = DeserializeToken.GetLoggedInUserId(header);
        dto.UpdatedById = DeserializeToken.GetLoggedInUserId(header);

        await _taskPriorityRepository.AddAsync(dto);
        await _unitOfWork.CommitAsync();

        var result = new Result();

        return result.SetSuccess(Messages.RecordSaved);
    }

    /// <summary>
    /// Get Task Type by Id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
        {
            return await new Result()
                .SetDataAsync(new TaskPriority());
        }

        var entity = await _taskPriorityRepository
            .GetByIdAsync(id);

        return await new Result()
            .SetDataAsync(_mapper.Map<TaskPriority>(entity));
    }

    /// <summary>
    /// Edit Task Type
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(TaskPriority dto, IHeaderDictionary header)
    {
        dto.CreatedById = DeserializeToken.GetLoggedInUserId(header);
        dto.UpdatedById = DeserializeToken.GetLoggedInUserId(header);

        await _taskPriorityRepository.UpdateAsync(dto);
        await _unitOfWork.CommitAsync();

        var result = new Result();

        await result.SetIdAsync(dto.Id);
        return result.SetSuccess(Messages.RecordSaved);
    }

    /// <summary>
    /// Get task priority list
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> GetTaskPriorityAsync(TaskPriorityFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new TaskPriorityFilterDto();

        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _taskPriorityRepository
            .AsNoTracking()
           .Where(w => isAdministrator || w.CreatedById == loggedInUserId);

        query = new TaskPriorityFilter(query, filter).FilteredQuery();
        query = new TaskPriorityListOrder(query, filter).OrderByQuery();

        var data = query.Select(s => new TaskPriorityDto()
        {
            Id = s.Id,
            IsDeployed = s.IsDeployed,
            IsCompleted = s.IsCompleted,
            IsPending = s.IsPending,
            TaskPriorityCssClass = s.TaskPriorityCssClass,
            TaskPriorityIcon = s.TaskPriorityIcon,
            TaskPriorityName = s.TaskPriorityName,
            CreatedAt = s.CreatedAt,
            CreatedById = s.CreatedById,
            UpdatedAt = s.UpdatedAt,
            UpdatedById = s.UpdatedById,
            CreatedBy = s.CreatedBy.Name,
        });

        var result = await new Result()
            .SetPagingAsync(filter, data.Count());

        result.Data = data
            .ToPaged(result.Paging.Page, result.Paging.Size).ToList();

        return await System.Threading.Tasks.Task.FromResult(result);
    }
}
