using Rishvi.Modules.DatabaseForms.Models;
using Rishvi.Modules.DatabaseForms.Models.DTOs;
using Rishvi.Modules.ImageProcessingSettings.Models;

namespace Rishvi.Modules.Linnwork.Services;

public interface IImageEnhancementService
{
    Task<Result> StartImageEnhancementProcess(DatabaseFormFilterDto? dto = null);
    Task<bool> SendImageEnhancementRequestToQueue(
        string imageLink,
        List<ImageProcessingSetting> imageProcessingSettings,
        int imageCount,
        DatabaseForm databaseForm,
        Guid createdBy,
        int priority);
    
}

