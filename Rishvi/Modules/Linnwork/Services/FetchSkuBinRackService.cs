using LinnworksAPI;

using LinnworksMacroHelpers;

using Rishvi.Modules.Core.Constants;
using Rishvi.Modules.ErrorLogs.Models;
using Rishvi.Modules.ErrorLogs.Services;
using Rishvi.Modules.GeneralSetting.Models;
using Rishvi.Modules.StudioForms.Models;

namespace Rishvi.Modules.Linnwork.Services;

public class FetchSkuBinRackService(
    IRepository<StudioForm> studioFormRepository,
    IOptions<LinnworkAppCredentialSettings> linnworkAppCredential,
    ISystemLogService systemLogService,
    ILogger<FetchSkuBinRackService> logger,
    IRepository<GeneralSettings> generalSettingsRepository,
    IUnitOfWork unitOfWork)
    : IFetchSkuBinRackService
{
    private readonly LinnworkAppCredentialSettings _linnworkAppCredentialSettings = linnworkAppCredential.Value;
    private const string ModuleName = "FetchSkuBinRackService";

    public async Task<bool> FetchSkuBinRacks()
    {
        var correlationId = Guid.NewGuid().ToString();

        logger.LogInformation(
            "{ModuleName}: {CorrelationId} - Method started at {DateTime}", 
            ModuleName, 
            correlationId,
            DateTime.UtcNow);
        
        var isSuccess = true;

        try
        {
            var systemLog = new SystemLog()
            {
                ModuleName = $"{ModuleName} - Start",
                RequestHeader = correlationId,
                RequestJson = "",
                ResponseJson = $"{ModuleName} - Method started at {DateTime.UtcNow}",
                Status = "Start",
                IsError = false
            };

            await systemLogService.CreateAsync(systemLog);

            LinnworksMacroBaseStatic
                .AuthorizeByApplication(
                    Guid.Parse(_linnworkAppCredentialSettings.Token),
                    Guid.Parse(_linnworkAppCredentialSettings.ApplicationId),
                    Guid.Parse(_linnworkAppCredentialSettings.ApplicationSecret));

            logger.LogInformation(
                "{ModuleName}: {CorrelationId} - Linnworks API authorized successfully at {DateTime}",
                ModuleName, 
                correlationId,
                DateTime.UtcNow);
            
            int days = 3;
            
            var setting = await generalSettingsRepository
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Key == HangfireJobConstants.FETCH_SKU_BINRACK_RECURRING_JOB_LAST_X_DAYS_TO_FETCH && x.IsActive);
            
            if (setting is not null && int.TryParse(setting.Value, out var parsedDays) && parsedDays is > 0 and <= 30)
            {
                days = parsedDays;
            }

            var script = new ExecuteCustomScriptQueryRequest
            {
                Script = $"""
                      DECLARE @Days INT = {days};

                      SELECT 
                          si.ItemNumber AS ItemNumber,
                          il.BinRackNumber AS BinRackNumber
                      FROM 
                          StockItem si
                      INNER JOIN 
                          ItemLocation il ON il.fkStockItemId = si.pkStockItemId
                      WHERE 
                          si.CreationDate >= DATEADD(DAY, -@Days, GETDATE())
                          AND si.bLogicalDelete = 0
                      ORDER BY 
                          si.CreationDate DESC
                """
            };

            var result = LinnworksMacroBaseStatic
                .Api
                .Dashboards
                .ExecuteCustomScriptQuery(script);
            
            if (result is null || result.IsError || result.Results is null  || result.Results.Count == 0)
            {
                logger.LogInformation(
                    "{ModuleName}: {CorrelationId} - No SKUs found to update at {DateTime}.", 
                    ModuleName,
                    correlationId,
                    DateTime.UtcNow);
                
                return true;
            }
            
            logger.LogInformation(
                "{ModuleName}: {CorrelationId} - Retrieved {Count} SKUs from Linnworks at {DateTime}", 
                ModuleName, 
                correlationId,
                result.Results.Count,
                DateTime.UtcNow);
            
            var parsedResults = result.Results
                .Select(r => new BinRackResult
                {
                    ItemNumber = r.TryGetValue("ItemNumber", out object itemNumber) ? itemNumber?.ToString() : null,
                    BinRackNumber = r.TryGetValue("BinRackNumber", out object binRackValue) ? binRackValue?.ToString() : null,
                })
                .Where(x => !string.IsNullOrWhiteSpace(x.ItemNumber))
                .ToList();
            
            var itemNumbers = parsedResults
                .Select(x => x.ItemNumber)
                .Distinct()
                .ToList();
            
            var matchingForms = studioFormRepository
                .AsNoTracking()
                .Where(x => itemNumbers.Contains(x.SKU) && x.SkuBinRackUpdatedAtUtc == null)
                .ToList();
            
            // 6. Update local database
            foreach (var form in matchingForms)
            {
                var match = parsedResults.FirstOrDefault(x => x.ItemNumber == form.SKU);
                if (match is not null)
                {
                    form.SkuBinRack = match.BinRackNumber;
                    form.SkuBinRackUpdatedAtUtc = DateTime.UtcNow;
                }
            }
            
            await studioFormRepository.UpdateListAsync(matchingForms);
            await unitOfWork.CommitAsync();
            
            var successSystemLog = new SystemLog()
            {
                ModuleName = $"{ModuleName} - Completed",
                RequestHeader = correlationId,
                RequestJson = "",
                ResponseJson = $"{ModuleName} Method completed with count of {matchingForms.Count} SKUs at {DateTime.UtcNow}",
                Status = "Completed",
                IsError = false
            };

            await systemLogService.CreateAsync(successSystemLog);
            
            logger.LogInformation(
                "{ModuleName}: {CorrelationId} - Successfully updated {Count} records", 
                ModuleName, 
                correlationId,
                matchingForms.Count);
        }
        catch (Exception ex)
        {
            isSuccess = false;

            logger.LogError(
                ex, 
                "{ModuleName}: {CorrelationId} - An error occurred while fetching SKU Binrack at {DateTime} with Message: {Message}", 
                ModuleName,
                correlationId,
                DateTime.UtcNow,
                ex.Message);
            
            var systemErrorLog = new SystemLog()
            {
                ModuleName = $"{ModuleName} - Error",
                RequestHeader = correlationId,
                RequestJson = "",
                ResponseJson = $"{ModuleName} failed at {DateTime.UtcNow} with error: {ex.Message}, {ex.InnerException?.Message}",
                Status = "Error",
                IsError = true
            };

            await systemLogService.CreateAsync(systemErrorLog);
        }
        
        logger.LogInformation(
            "{ModuleName}: {CorrelationId} - Method completed at {DateTime} with success status: {IsSuccess}",
            ModuleName,
            correlationId,
            DateTime.UtcNow,
            isSuccess);
        
        return isSuccess;
    }
}

public class BinRackResult
{
    public string ItemNumber { get; set; }
    public string BinRackNumber { get; set; }
}
