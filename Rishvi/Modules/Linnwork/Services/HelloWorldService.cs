using Rishvi.Modules.ErrorLogs.Models;
using Rishvi.Modules.ErrorLogs.Services;

namespace Rishvi.Modules.Linnwork.Services;

/// <summary>
/// Service responsible for executing Hello world operation.
/// </summary>
/// <param name="systemLogService"></param>
/// <param name="logger"></param>
public class HelloWorldService(
    ISystemLogService systemLogService,
    ILogger<HelloWorldService> logger) : IHelloWorldService
{
    private const string ModuleName = "HelloWorldService";
    
    /// <summary>
    /// Method to execute Hello world operation.
    /// </summary>
    /// <returns></returns>
    public async Task<bool> RunHelloWorld()
    {
        logger.LogInformation(
            "{ModuleName} - Method started at {DateTime}", 
            ModuleName, 
            DateTime.UtcNow);
        
        var isSuccess = true;

        try
        {
            var systemErrorLog = new SystemLog()
            {
                ModuleName = $"{ModuleName} - Start",
                RequestHeader = "",
                RequestJson = "",
                ResponseJson = $"{ModuleName} Method started at {DateTime.UtcNow}",
                Status = "Start",
                IsError = false
            };

            await systemLogService.CreateAsync(systemErrorLog);

            logger.LogInformation(
                "{ModuleName} - Method executed successfully at {DateTime}",
                ModuleName, 
                DateTime.UtcNow);
        }
        catch (Exception ex)
        {
            isSuccess = false;
            
            logger.LogError(
                ex, 
                "{ModuleName} - An error occurred: {Message}", 
                ModuleName, 
                ex.Message);
            
            var systemErrorLog = new SystemLog()
            {
                ModuleName = $"{ModuleName} - Error",
                RequestHeader = "",
                RequestJson = "",
                ResponseJson = $"{ModuleName} failed at {DateTime.UtcNow} with error: {ex.Message}, {ex.InnerException?.Message}",
                Status = "Error",
                IsError = false
            };

            await systemLogService.CreateAsync(systemErrorLog);
        }
        
        logger.LogInformation(
            "{ModuleName} - Method completed at {DateTime} with success status: {IsImportSuccess}",
            ModuleName,
            DateTime.UtcNow,
            isSuccess);
        
        return isSuccess;
    }
}
