using Rishvi.Modules.ErrorLogs.Models;

namespace Rishvi.Modules.ErrorLogs.Services;

/// <summary>
/// Service for managing error logs
/// </summary>
public interface IErrorLogService
{
    bool Create(
        ErrorLog dto);
    
    void CreateBySP(
        ErrorLog dto);
    
}
