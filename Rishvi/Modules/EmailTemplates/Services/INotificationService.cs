using Rishvi.Modules.Configurations.Models;
using Rishvi.Modules.EmailTemplates.Models;

namespace Rishvi.Modules.EmailTemplates.Services;

/// <summary>
/// Service responsible for managing notifications.
/// </summary>
public interface INotificationService
{
    T ByConfiguration<T>(
        ConfigurationType configurationType);
    
    EmailTemplate ByEmailTemplateType(
        string emailTemplateType);
    
    Task<EmailTemplate> ByEmailTemplateTypeAsync(
        string emailTemplateType);
}
