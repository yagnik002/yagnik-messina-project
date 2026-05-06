using Rishvi.Modules.Configurations.CacheManagers;
using Rishvi.Modules.Configurations.Models;
using Rishvi.Modules.EmailTemplates.Models;

namespace Rishvi.Modules.EmailTemplates.Services;

/// <summary>
/// Service responsible for managing notifications.
/// </summary>
public class NotificationService : INotificationService
{
    private readonly IRepository<Configuration> _configurationRepository;
    private readonly IRepository<EmailTemplate> _emailTemplateRepository;

    public NotificationService(
        IRepository<Configuration> configurationRepository,
        IRepository<EmailTemplate> emailTemplateRepository)
    {
        _configurationRepository = configurationRepository;
        _emailTemplateRepository = emailTemplateRepository;
    }

    /// <summary>
    /// Get configuration by configuration type
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="configurationType"></param>
    /// <returns></returns>
    public T ByConfiguration<T>(ConfigurationType configurationType)
    {
        return ByConfigurationType<T>(configurationType);
    }

    /// <summary>
    /// Get configuration by configuration type
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="configurationType"></param>
    /// <returns></returns>
    public T ByConfigurationType<T>(ConfigurationType configurationType)
    {
        var value = _configurationRepository
            .AsNoTracking()
            .FromCache(ConfigurationCacheManager.Name)
            .FirstOrDefault(t => t.ConfigurationType == configurationType)
            ?.Value;

        return JsonConvert.DeserializeObject<T>(value);
    }

    /// <summary>
    /// Get email template by email template type
    /// </summary>
    /// <param name="emailTemplateType"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public EmailTemplate ByEmailTemplateType(string emailTemplateType)
    {
        var emailTemplate = _emailTemplateRepository
            .AsNoTracking()
            .FromCache("EmailTemplates")
            .FirstOrDefault(w => w.EmailTemplateType == emailTemplateType);

        if (emailTemplate == null)
        {
            throw new InvalidOperationException($"Email template not found for type: {emailTemplateType}");
        }

        return emailTemplate;
    }

    /// <summary>
    /// Get email template by email template type
    /// </summary>
    /// <param name="emailTemplateType"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public async Task<EmailTemplate> ByEmailTemplateTypeAsync(string emailTemplateType)
    {
        var query = await _emailTemplateRepository
            .AsNoTracking()
            .FromCacheAsync("EmailTemplates");

        var emailTemplate = query
            .FirstOrDefault(w => w.EmailTemplateType == emailTemplateType);

        if (emailTemplate == null)
        {
            throw new InvalidOperationException($"Email template not found for type: {emailTemplateType}");
        }

        return emailTemplate;
    }
}
