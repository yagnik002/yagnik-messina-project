using System.Net.Mail;

using Rishvi.Modules.Configurations.Models.Configs;

namespace Rishvi.Modules.Core.Helpers;

/// <summary>
/// This class is used to provide helper methods for mail.
/// </summary>
public class MailHelper
{
    private readonly MailSetting _mailSetting;
    private readonly List<MailAddress> _toAddresses;
    private readonly List<MailAddress> _ccAddresses;
    private readonly List<MailAddress> _bccAddresses;
    private string _subject;
    private string _body;

    private IDictionary<string, object> _variables;
    private MailAddress _from;

    public IList<Attachment> Attachments { get; set; }
    public IList<AttachmentFile> AttachmentFiles { get; set; }

    public MailHelper(MailSetting mailSetting)
    {
        _mailSetting = mailSetting;
        _toAddresses = new List<MailAddress>();
        _ccAddresses = new List<MailAddress>();
        _bccAddresses = new List<MailAddress>();
        _variables = new Dictionary<string, object>();
        AttachmentFiles = new List<AttachmentFile>();
    }

    /// <summary>
    /// Sends the mail.
    /// </summary>
    /// <returns></returns>
    public Result Send()
    {
        try
        {
            var message = PrepareMailMessage();

            GetSmtpClient().Send(message);

            return new Result().SetSuccess();
        }
        catch (Exception ex)
        {
            return new Result().SetError(ex.Message);
        }
    }

    /// <summary>
    /// To the specified email.
    /// </summary>
    /// <param name="email"></param>
    /// <returns></returns>
    public MailHelper To(string email)
    {
        _toAddresses.Add(new MailAddress(email));

        return this;
    }

    /// <summary>
    /// To the specified name and email.
    /// </summary>
    /// <param name="name"></param>
    /// <param name="email"></param>
    /// <returns></returns>
    public MailHelper To(string name, string email)
    {
        _toAddresses.Add(new MailAddress(email, name));

        return this;
    }

    /// <summary>
    /// Ccs the specified email.
    /// </summary>
    /// <param name="email"></param>
    /// <returns></returns>
    public MailHelper Cc(string email)
    {
        _ccAddresses.Add(new MailAddress(email));

        return this;
    }

    /// <summary>
    /// Ccs the specified name and email.
    /// </summary>
    /// <param name="name"></param>
    /// <param name="email"></param>
    /// <returns></returns>
    public MailHelper Cc(string name, string email)
    {
        _ccAddresses.Add(new MailAddress(email, name));

        return this;
    }

    /// <summary>
    /// Bccs the specified email.
    /// </summary>
    /// <param name="email"></param>
    /// <returns></returns>
    public MailHelper Bcc(string email)
    {
        _bccAddresses.Add(new MailAddress(email));

        return this;
    }

    /// <summary>
    /// Bccs the specified name and email.
    /// </summary>
    /// <param name="name"></param>
    /// <param name="email"></param>
    /// <returns></returns>
    public MailHelper Bcc(string name, string email)
    {
        _bccAddresses.Add(new MailAddress(email, name));

        return this;
    }

    /// <summary>
    /// Sets the subject.
    /// </summary>
    /// <param name="subject"></param>
    /// <returns></returns>
    public MailHelper Subject(string subject)
    {
        _subject = subject;

        return this;
    }

    /// <summary>
    /// Sets the body.
    /// </summary>
    /// <param name="body"></param>
    /// <returns></returns>
    public MailHelper Body(string body)
    {
        _body = body;

        return this;
    }

    /// <summary>
    /// Sets the variables.
    /// </summary>
    /// <param name="bodyValues"></param>
    /// <returns></returns>
    public MailHelper Variables(IDictionary<string, object> bodyValues)
    {
        _variables = bodyValues;

        return this;
    }

    /// <summary>
    /// Adds the variables.
    /// </summary>
    /// <param name="key"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public MailHelper AddVariables(string key, object value)
    {
        _variables.Add(key, value);

        return this;
    }

    /// <summary>
    /// Sets the from.
    /// </summary>
    /// <param name="email"></param>
    /// <returns></returns>
    public MailHelper From(string email)
    {
        _from = new MailAddress(email);

        return this;
    }

    /// <summary>
    /// Sets the from.
    /// </summary>
    /// <param name="name"></param>
    /// <param name="email"></param>
    /// <returns></returns>
    public MailHelper From(string name, string email)
    {
        _from = new MailAddress(email, name);

        return this;
    }

    /// <summary>
    /// Sends the mail asynchronous.
    /// </summary>
    /// <returns></returns>
    public async Task<Result> SendAsync()
    {
        try
        {
            var message = PrepareMailMessage();

            await GetSmtpClient()
                .SendMailAsync(message);

            return new Result().SetSuccess();
        }
        catch (Exception ex)
        {
            return new Result().SetError(ex.Message);
        }
    }

    /// <summary>
    /// Prepares the mail message.
    /// </summary>
    /// <returns></returns>
    private MailMessage PrepareMailMessage()
    {
        var message = new MailMessage();

        foreach (var toAddress in _toAddresses)
        {
            message.To.Add(toAddress);
        }

        foreach (var ccAddress in _ccAddresses)
        {
            message.CC.Add(ccAddress);
        }

        foreach (var bccAddress in _bccAddresses)
        {
            message.Bcc.Add(bccAddress);
        }

        message.Subject = PrepareSubjectWithVariables();
        message.From = PrepareFrom();
        message.Body = PrepareBodyWithVariables();
        message.IsBodyHtml = true;

        if (Attachments == null || Attachments.Count == 0)
        {
            return message;
        }

        foreach (var attachment in Attachments)
        {
            message.Attachments.Add(attachment);
        }

        return message;
    }

    /// <summary>
    /// Gets the SMTP client.
    /// </summary>
    /// <returns></returns>
    private SmtpClient GetSmtpClient()
    {
        var smtpClient = new SmtpClient(_mailSetting.Host, _mailSetting.Port)
        {
            EnableSsl = _mailSetting.EnableSsl
        };

        if (_mailSetting.IsAuthentication)
        {
            smtpClient.UseDefaultCredentials = false;
            smtpClient.Credentials = new NetworkCredential(_mailSetting.Username, _mailSetting.Password);
        }

        return smtpClient;
    }

    /// <summary>
    /// Prepares the from.
    /// </summary>
    /// <returns></returns>
    public MailAddress PrepareFrom()
    {
        if (_from != null)
        {
            return _from;
        }
        else
        {
            return !string.IsNullOrEmpty(_mailSetting.FromName)
                ? new MailAddress(_mailSetting.FromEmail, _mailSetting.FromName)
                : new MailAddress(_mailSetting.FromEmail);
        }
    }

    /// <summary>
    /// Prepares the subject with variables.
    /// </summary>
    /// <returns></returns>
    public string PrepareSubjectWithVariables()
    {
        return !_variables.Any() ? _subject : ReplaceWithVariable(_subject);
    }

    /// <summary>
    /// Prepares the body with variables.
    /// </summary>
    /// <returns></returns>
    public string PrepareBodyWithVariables()
    {
        return !_variables.Any() ? _body : ReplaceWithVariable(_body);
    }

    /// <summary>
    /// Replaces the with variable.
    /// </summary>
    /// <param name="str"></param>
    /// <returns></returns>
    private string ReplaceWithVariable(string str)
    {
        return _variables.Aggregate(str,
            (current, value) => current.Replace("{%" + value.Key + "%}", Convert.ToString(value.Value)));
    }

    public List<ToAddress> ToAddresses => _toAddresses.Select(a => new ToAddress { Email = a.Address, Name = a.DisplayName }).ToList();
    public List<ToAddress> CcAddresses => _ccAddresses.Select(a => new ToAddress { Email = a.Address, Name = a.DisplayName }).ToList();
    public List<ToAddress> BccAddresses => _bccAddresses.Select(a => new ToAddress { Email = a.Address, Name = a.DisplayName }).ToList();

    /// <summary>
    /// Gets the from address.
    /// </summary>
    /// <returns></returns>
    public FromAddress GetFromAddress()
    {
        var from = new FromAddress();
        if (_from != null)
        {
            from.Email = _from.Address;
            from.Name = _from.DisplayName;
        }
        else
        {
            from.Email = _mailSetting.FromEmail;
            from.Name = _mailSetting.FromName;
        }

        return from;
    }

    public IList<AttachmentFile> GetAttachments() => AttachmentFiles;
}

/// <summary>
/// To address.
/// </summary>
public class ToAddress
{
    public string Name { get; set; }
    public string Email { get; set; }
}

/// <summary>
/// From address.
/// </summary>
public class FromAddress
{
    public string Name { get; set; }
    public string Email { get; set; }
}

/// <summary>
/// Attachment file.
/// </summary>
public class AttachmentFile
{
    public byte[] File { get; set; }
    public string FileName { get; set; }
}

/// <summary>
/// Mail message model.
/// </summary>
public class MailMessageModel
{
    public MailMessageModel()
    {
        Attachments = new List<AttachmentFile>();
    }

    public FromAddress FromEmail { get; set; }
    public IList<ToAddress> ToEmails { get; set; }
    public IList<ToAddress> CcEmails { get; set; }
    public IList<ToAddress> BccEmails { get; set; }
    public string Subject { get; set; }
    public string Body { get; set; }
    public IList<AttachmentFile> Attachments { get; set; }
    public string Host { get; set; }
    public int Port { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
}
