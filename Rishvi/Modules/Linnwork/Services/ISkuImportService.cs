namespace Rishvi.Modules.Linnwork.Services;

/// <summary>
/// Service for importing all scheduled sku to linnwork
/// </summary>
public interface ISkuImportService
{
    Task<bool> ImportAllScheduledSku();
}
