using LinnworksAPI;

using LinnworksMacroHelpers;

using Rishvi.Modules.Core.Constants;
using Rishvi.Modules.ErrorLogs.Models;
using Rishvi.Modules.ErrorLogs.Services;
using Rishvi.Modules.GeneralSetting.Models;
using Rishvi.Modules.StudioForms.Models;

namespace Rishvi.Modules.Linnwork.Services;

/// <summary>
/// Service for importing all scheduled sku to linnwork
/// </summary>
public class SkuImportService(
    IRepository<StudioForm> studioFormRepository,
    IOptions<LinnworkAppCredentialSettings> linnworkAppCredential,
    ISystemLogService systemLogService,
    ILogger<SkuImportService> logger,
    IRepository<GeneralSettings> generalSettingsRepository,
    IUnitOfWork unitOfWork)
    : ISkuImportService
{
    private readonly LinnworkAppCredentialSettings _linnworkAppCredentialSettings = linnworkAppCredential.Value;
    
    private const string ModuleName = "SkuImportService";

    /// <summary>
    /// Import all scheduled sku to linnwork
    /// </summary>
    /// <returns></returns>
    public async Task<bool> ImportAllScheduledSku()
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
                ResponseJson = $"{ModuleName} Method started at {DateTime.UtcNow}",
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
            
            var forms = await GetScheduledStudioForms();
            
            logger.LogInformation(
                "{ModuleName}: {CorrelationId} - Found {FormsCount} studio forms to process at {DateTime}", 
                ModuleName,
                correlationId,
                forms.Count,
                DateTime.UtcNow);
            
            if (forms.Count != 0)
            {
                foreach (var form in forms)
                {
                    try
                    {
                        var title = GetItemTitle(form);
                        
                        logger.LogInformation(
                            "{ModuleName}: {CorrelationId} - Adding inventory item: {ItemNumber} - {ItemTitle} at {DateTime}",
                            ModuleName,
                            correlationId,
                            form.SKU, 
                            title,
                            DateTime.UtcNow);
                        
                        StockItem item = new()
                        {
                            StockItemId = Guid.NewGuid(), 
                            ItemNumber = form.SKU, 
                            ItemTitle = title,
                            BarcodeNumber = ""
                        };
                    
                        LinnworksMacroBaseStatic
                            .Api
                            .Inventory
                            .AddInventoryItem(item);
                        
                        logger.LogInformation(
                            "{ModuleName}: {CorrelationId} - Added inventory item: {ItemNumber} - {ItemTitle} at {DateTime}",
                            ModuleName,
                            correlationId,
                            item.ItemNumber, 
                            item.ItemTitle,
                            DateTime.UtcNow);
                    
                    // Add extended properties
                    LinnworksMacroBaseStatic
                        .Api
                        .Inventory
                        .CreateInventoryItemExtendedProperties(
                            [
                                new StockItemExtendedPropertyUpsertItem
                                {
                                    PropertyType = "Attribute",
                                    PropertyValue = item.ItemTitle,
                                    ProperyName = "Title",
                                    SKU = item.ItemNumber
                                }
                            ]);
                    
                        logger.LogInformation(
                            "{ModuleName}: {CorrelationId} - Extended properties added for item: {ItemNumber} at {DateTime}", 
                            ModuleName,
                            correlationId,
                            item.ItemNumber,
                            DateTime.UtcNow);
                        
                        form.IsSkuImportedToLinnworks = true;
                        form.SkuImportedToLinnworksAtUtc = DateTime.UtcNow;
                        
                        await studioFormRepository.UpdateAsync(form);
                        await unitOfWork.CommitAsync();
                        
                        logger.LogInformation(
                            "{ModuleName}: {CorrelationId} - Updated studio form after SKU import: {ItemNumber} at {DateTime}",
                            ModuleName,
                            correlationId,
                            form.SKU,
                            DateTime.UtcNow);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(
                            ex, 
                            "{ModuleName}: {CorrelationId} - An error occurred while importing SKU: {SKU} at {DateTime} with Message: {Message}",
                            ModuleName,
                            correlationId,
                            form.SKU,
                            DateTime.UtcNow,
                            ex.Message);
                        
                        var errorSystemLog = new SystemLog()
                        {
                            ModuleName = $"{ModuleName} - Error",
                            RequestHeader = correlationId,
                            RequestJson = form.SKU,
                            ResponseJson = $"{ModuleName} failed at {DateTime.UtcNow} with error: {ex.Message}, {ex.InnerException?.Message}",
                            Status = "Error",
                            IsError = true
                        };

                        await systemLogService.CreateAsync(errorSystemLog);
                    }
                }
            }
            
            var successSystemLog = new SystemLog()
            {
                ModuleName = $"{ModuleName} - Completed",
                RequestHeader = correlationId,
                RequestJson = "",
                ResponseJson = $"{ModuleName} Method completed with count of {forms.Count} SKUs at {DateTime.UtcNow}",
                Status = "Completed",
                IsError = false
            };

            await systemLogService.CreateAsync(successSystemLog);
        }
        catch (Exception ex)
        {
            isSuccess = false;

            logger.LogError(
                ex, 
                "{ModuleName}: {CorrelationId} - An error occurred while importing scheduled SKUs at {DateTime} with Message: {Message}", 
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
            "{ModuleName}: {CorrelationId} - Method completed at {DateTime} with success status: {IsImportSuccess}",
            ModuleName,
            correlationId,
            DateTime.UtcNow,
            isSuccess);
        
        return isSuccess;
    }

    /// <summary>
    /// Get all scheduled studio forms
    /// </summary>
    /// <returns></returns>
    private async Task<List<StudioForm>> GetScheduledStudioForms()
    {
        var daysToFetch = 1;
        
        var generalSetting = await generalSettingsRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(x => 
                x.Key == HangfireJobConstants.IMPORT_SKU_TO_LINNWORK_LAST_X_DAYS_TO_FETCH_KEY);

        if (generalSetting != null && 
            int.TryParse(generalSetting.Value, out var parsedDays) &&
            parsedDays is > 0 and <= 30)
        {
            daysToFetch = parsedDays;
        }
        
        var fromDate = DateTime.Now.Date.AddDays(-daysToFetch);
        
        var studioForms = await studioFormRepository
            .Get()
            .Include(x => x.Brand)
            .Include(x => x.Gender)
            .Include(x => x.Material)
            .Where(x => x.CreatedAt.Date >= fromDate 
                        && !x.IsDelete 
                        && !x.IsSkuImportedToLinnworks)
            .ToListAsync();

        return studioForms;
    }
    
    private static string GetItemTitle(StudioForm form)
    {
        string title = string.Empty;

        if (!string.IsNullOrWhiteSpace(form.Brand?.BrandName))
            title += form.Brand.BrandName.ToUpper();

        if (!string.IsNullOrWhiteSpace(form.Gender?.BrandName))
            title += (title == string.Empty ? "" : " ") + form.Gender.BrandName;

        if (!string.IsNullOrWhiteSpace(form.Material?.BrandName))
            title += (title == string.Empty ? "" : " ") + form.Material.BrandName;

        return title;
    }
}
