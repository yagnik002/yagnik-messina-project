using System.Net.Mail;

using Rishvi.Modules.Configurations.Models;
using Rishvi.Modules.Configurations.Models.Configs;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.EmailTemplates.Data.Emails;
using Rishvi.Modules.EmailTemplates.Models;
using Rishvi.Modules.EmailTemplates.Services;

namespace Rishvi.Modules.Core.Notifications;

/// <summary>
/// Represents a notification.
/// </summary>
public class Notification
{
    private readonly INotificationService _notificationService;
    protected MailHelper MailHelper;
    protected Dictionary<string, object> Variables = new Dictionary<string, object>();
    protected EmailTemplate EmailTemplate;
    private readonly SiteSetting _siteSetting;
    private readonly MailSetting _mailSetting;

    public Notification(
        INotificationService notificationService)
    {
        _notificationService = notificationService;

        var mailSettings = _notificationService.ByConfiguration<MailSetting>(ConfigurationType.MailSetting);
        MailHelper = new MailHelper(mailSettings);

        _siteSetting = _notificationService.ByConfiguration<SiteSetting>(ConfigurationType.SiteSetting);
        _mailSetting = _notificationService.ByConfiguration<MailSetting>(ConfigurationType.MailSetting);
    }

    /// <summary>
    /// Sends the notification.
    /// </summary>
    /// <param name="isFront"></param>
    /// <returns></returns>
    public Result Send(bool isFront = true)
    {
        PrepareMailHelperForSend(isFront);

        var mailModel = MailMessageModel;
        BackgroundJob.Enqueue(() => SendMail(mailModel));
        return new Result();
    }

    /// <summary>
    /// Sends the notification asynchronously.
    /// </summary>
    /// <param name="isFront"></param>
    /// <returns></returns>
    public async Task SendAsync(bool isFront = true)
    {
        await PrepareMailHelperForSendAsync(isFront);

        var mailModel = MailMessageModel;
        SendMail(mailModel);
    }

    /// <summary>
    /// Sends the notification and waits for a response.
    /// </summary>
    /// <param name="isFront"></param>
    public void SendAndForgetResponse(bool isFront = true)
    {
        PrepareMailHelperForSend(isFront);
        Task.Run(() => MailHelper.Send()); // Do not call async method in Task.Run
    }

    /// <summary>
    /// Sends the notification asynchronously and waits for a response.
    /// </summary>
    /// <param name="isFront"></param>
    /// <returns></returns>
    public async Task SendAndForgetResponseAsync(bool isFront = true)
    {
        await PrepareMailHelperForSendAsync(isFront);

        var mailModel = MailMessageModel;
        SendMail(mailModel);
    }

    /// <summary>
    /// Sends the mail.
    /// </summary>
    /// <param name="model"></param>
    public void SendMail(MailMessageModel model)
    {
        try
        {
            MailMessage message = new();

            var fromAddress = string.IsNullOrEmpty(model.FromEmail.Name)
                ? new MailAddress(model.FromEmail.Email)
                : new MailAddress(model.FromEmail.Email, model.FromEmail.Name);

            message.From = fromAddress;
            model.ToEmails.ForEach(a => message.To.Add(new MailAddress(a.Email, a.Name)));
            model.CcEmails.ForEach(a => message.CC.Add(new MailAddress(a.Email, a.Name)));
            model.BccEmails.ForEach(a => message.Bcc.Add(new MailAddress(a.Email, a.Name)));

            foreach (var item in model.Attachments)
            {
                var att = new Attachment(new MemoryStream(item.File), item.FileName);
                message.Attachments.Add(att);
            }

            message.Subject = model.Subject;
            message.Body = model.Body;
            message.IsBodyHtml = true;

            var smtpClient = new SmtpClient(_mailSetting.Host, _mailSetting.Port)
            {
                EnableSsl = _mailSetting.EnableSsl
            };

            if (_mailSetting.IsAuthentication)
            {
                smtpClient.UseDefaultCredentials = false;
                smtpClient.Credentials = new NetworkCredential(_mailSetting.Username, _mailSetting.Password);
            }

            smtpClient.Send(message);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    /// <summary>
    /// Gets the mail message model.
    /// </summary>
    private MailMessageModel MailMessageModel
    {
        get
        {
            MailMessageModel model = new()
            {
                Subject = MailHelper.PrepareSubjectWithVariables(),
                Body = MailHelper.PrepareBodyWithVariables(),
                ToEmails = MailHelper.ToAddresses,
                FromEmail = MailHelper.GetFromAddress(),
                CcEmails = MailHelper.CcAddresses,
                BccEmails = MailHelper.BccAddresses,
                Attachments = MailHelper.GetAttachments(),
                Host = _mailSetting.Host,
                Port = _mailSetting.Port,
                Username = _mailSetting.Username,
                Password = _mailSetting.Password
            };

            return model;
        }
    }

    /// <summary>
    /// Prepares the mail helper for send.
    /// </summary>
    /// <param name="isFront"></param>
    private void PrepareMailHelperForSend(bool isFront = true)
    {
        var layout = isFront
            ? _notificationService.ByEmailTemplateType(EmailTemplateEmail.Layout).Content
            : _notificationService.ByEmailTemplateType(EmailTemplateEmail.AdminLayout).Content;

        MailHelper.Subject(EmailTemplate.Subject);
        MailHelper.Body(layout.Replace("{%Body%}", EmailTemplate.Content));

        AddVariables();
        MailHelper.Variables(Variables);
    }

    /// <summary>
    /// Prepares the mail helper for send asynchronously.
    /// </summary>
    /// <param name="isFront"></param>
    /// <returns></returns>
    private async Task PrepareMailHelperForSendAsync(bool isFront = true)
    {
        var template = isFront
            ? await _notificationService.ByEmailTemplateTypeAsync(EmailTemplateEmail.Layout)
            : await _notificationService.ByEmailTemplateTypeAsync(EmailTemplateEmail.AdminLayout);

        string layout = template.Content;

        MailHelper.Subject(EmailTemplate.Subject);
        MailHelper.Body(layout.Replace("{%Body%}", EmailTemplate.Content));

        AddVariables();
        MailHelper.Variables(Variables);
    }

    /// <summary>
    /// Adds the variables.
    /// </summary>
    private void AddVariables()
    {
        Variables.AddOrUpdate("WebsiteUrl", _siteSetting.WebsiteUrl);
        Variables.AddOrUpdate("WebsiteName", _siteSetting.SiteTitle);
        Variables.AddOrUpdate("ContactEmail", _mailSetting.ContactEmail);
        Variables.AddOrUpdate("Year", DateTime.Today.Year);
    }
}
