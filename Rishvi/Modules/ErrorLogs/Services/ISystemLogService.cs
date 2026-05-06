using Rishvi.Modules.ErrorLogs.Models;
using Rishvi.Modules.ErrorLogs.Models.DTOs;

namespace Rishvi.Modules.ErrorLogs.Services;

/// <summary>
/// Service for managing system logs
/// </summary>
public interface ISystemLogService
{
    bool Create(
        SystemLog dto);
    
    Task<bool> CreateAsync(
        SystemLog dto);
    
    Task<Result> ListAsync(
        SystemLogFilterDto dto);
    
    Task<Result> ByIdAsync(
        Guid id);
    
    Task<Result> DeleteAsync(
        IdsDto dto);
    
    Task<Result> GetStatus();
    
}
