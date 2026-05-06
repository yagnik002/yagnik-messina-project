using Rishvi.Modules.ChangeLog.Models;
using Rishvi.Modules.ErrorLogs.Services;
using Rishvi.Modules.Tasks.Models;

using Task = Rishvi.Modules.Tasks.Models.Task;
using Version = Rishvi.Modules.Tasks.Models.Version;

namespace Rishvi.Modules.ReleaseLog.Services;

/// <summary>
/// Service responsible for managing release logs.
/// </summary>
public class ReleaseLogService : IReleaseLogService
{
    private readonly IRepository<Version> _versionRepository;
    private readonly IRepository<Task> _taskRepository;
    private readonly IRepository<TaskType> _taskTypeRepository;
    private readonly IRepository<ChangeLogs> _changeLogRepository;
    private readonly IRepository<ChangeLogWiseTask> _changeLogWiseTaskRepository;

    public readonly ISystemLogService _systemLogService;
    private SqlContext _context { get; }

    public ReleaseLogService(
        IRepository<Version> versionRepository,
        IRepository<Task> taskRepository,
        IRepository<TaskType> taskTypeRepository,
        IRepository<ChangeLogs> changeLogRepository,
        IRepository<ChangeLogWiseTask> changeLogWiseTaskRepository,
        ISystemLogService systemLogService,
        SqlContext context)
    {
        _versionRepository = versionRepository;
        _taskRepository = taskRepository;
        _taskTypeRepository = taskTypeRepository;
        _changeLogRepository = changeLogRepository;
        _changeLogWiseTaskRepository = changeLogWiseTaskRepository;
        _systemLogService = systemLogService;
        _context = context;
    }

    /// <summary>
    /// Get tasks based on version id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> GetTasksBasedOnVersionId(Guid id)
    {
        var versions = _versionRepository
            .AsNoTracking()
            .ToList();

        var tasks = _taskRepository
            .AsNoTracking().
            ToList();

        var changeLogWiseTasks = _changeLogWiseTaskRepository
            .AsNoTracking()
            .ToList();

        var changeLogs = _changeLogRepository.
            AsNoTracking()
            .ToList();


        var releaseLogTasks = (
            from task in tasks
            join changeLogWiseTask in changeLogWiseTasks on task.Id equals changeLogWiseTask.TaskId
            join changeLog in changeLogs on changeLogWiseTask.ChangeLogId equals changeLog.Id
            join version in versions on changeLog.VersionId equals id
            select task
        ).Distinct();

        return await new Result()
            .SetDataAsync(releaseLogTasks);

    }

    /// <summary>
    /// Get task types based on version id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> GetTaskTypesBasedOnVersionId(Guid id)
    {
        var versions = _versionRepository
            .AsNoTracking()
            .ToList();

        var tasks = _taskRepository
            .AsNoTracking()
            .ToList();

        var changeLogWiseTasks = _changeLogWiseTaskRepository
            .AsNoTracking()
            .ToList();

        var changeLogs = _changeLogRepository
            .AsNoTracking()
            .ToList();

        var taskTypes = _taskTypeRepository
            .AsNoTracking()
            .ToList();

        var releaseLogTaskTypes = (
            from task in tasks
            join changeLogWiseTask in changeLogWiseTasks on task.Id equals changeLogWiseTask.TaskId
            join changeLog in changeLogs on changeLogWiseTask.ChangeLogId equals changeLog.Id
            join version in versions on changeLog.VersionId equals id // Assuming version.Id exists
            join taskType in taskTypes on task.TaskTypeId equals taskType.Id
            group task by taskType into taskGroup
            select new { TaskType = taskGroup.Key, Tasks = taskGroup.Distinct().ToList() }
        ).Distinct();

        return await new Result()
            .SetDataAsync(releaseLogTaskTypes);
    }
}
