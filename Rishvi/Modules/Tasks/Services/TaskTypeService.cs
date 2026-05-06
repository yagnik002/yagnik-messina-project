using Rishvi.Modules.Tasks.Models.DTO;
using Rishvi.Modules.Tasks.Models;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.Tasks.Filters;
using Rishvi.Modules.Tasks.ListOrders;
using Rishvi.Modules.AdminUsers.Services;

namespace Rishvi.Modules.Tasks.Services;

/// <summary>
/// Service responsible for managing Task Type.
/// </summary>
public class TaskTypeService : ITaskTypeService
{
    private readonly IRepository<TaskType> _taskTypeRepository;
    private readonly IUnitOfWork _unitOfWork;
    private SqlContext _context { get; }
    private readonly IAdminUserService _adminUserService;


    public TaskTypeService(
       IRepository<TaskType> taskTypeRepository,
       SqlContext context,
       IUnitOfWork unitOfWork,
       IAdminUserService adminUserService)
    {
        _taskTypeRepository = taskTypeRepository;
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
            var modules = _taskTypeRepository
                .AsNoTracking()
                .Where(w => w.Id == item)
                .ToList();

            foreach (var childItem in modules)
            {
                _taskTypeRepository.Delete(childItem.Id);
            }
            _taskTypeRepository.Delete(item);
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
    public async Task<Result> CreateAsync(TaskType dto, IHeaderDictionary header)
    {
        dto.CreatedById = DeserializeToken.GetLoggedInUserId(header);
        dto.UpdatedById = DeserializeToken.GetLoggedInUserId(header);

        dto.CreatedAt = DateTime.Now;
        await _taskTypeRepository.AddAsync(dto);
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
                .SetDataAsync(new TaskType());
        }

        var entity = await _taskTypeRepository
            .GetByIdAsync(id);

        return await new Result()
            .SetDataAsync(entity);
    }

    /// <summary>
    /// Edit Task Type
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(TaskType dto, IHeaderDictionary header)
    {
        dto.CreatedById = DeserializeToken.GetLoggedInUserId(header);
        dto.UpdatedById = DeserializeToken.GetLoggedInUserId(header);

        await _taskTypeRepository.UpdateAsync(dto);
        await _unitOfWork.CommitAsync();

        var result = new Result();

        await result.SetIdAsync(dto.Id);
        return result.SetSuccess(Messages.RecordSaved);
    }

    /// <summary>
    /// Get Task Type
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> GetTaskTypeAsync(TaskTypeFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new TaskTypeFilterDto();

        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _taskTypeRepository
            .AsNoTracking()
            .Where(w => isAdministrator || w.CreatedById == loggedInUserId);

        query = new TaskTypeFilter(query, filter).FilteredQuery();
        query = new TaskTypeListOrder(query, filter).OrderByQuery();

        var data = query.Select(s => new TaskTypeDto()
        {
            Id = s.Id,
            IsDeployed = s.IsDeployed,
            IsCompleted = s.IsCompleted,
            IsPending = s.IsPending,
            TaskTypeCssClass = s.TaskTypeCssClass,
            TaskTypeIcon = s.TaskTypeIcon,
            TaskTypeName = s.TaskTypeName,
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
