using Rishvi.Modules.EmailTemplates.Admin.Models.DTOs;

namespace Rishvi.Modules.EmailTemplates.Services;

/// <summary>
/// Service for managing email templates
/// </summary>
public interface IEmailTemplateService
{
    bool IsEmailTemplateActive(
        string emailTemplateType);
    
    Task<Result> ListAsync();
    
    Task<Result> ByIdAsync(
        Guid id);
    
    Task<Result> EditAsync(
        EmailTemplateEditDto dto);
    
    Task<bool> IsEmailTemplateActiveAsync(
        string emailTemplateType);
}
