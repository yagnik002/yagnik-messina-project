namespace Rishvi.Modules.EmailTemplates.Models;

public class EmailTemplate : IModificationHistory
{
    public Guid Id { get; set; }

    public string EmailTemplateType { get; set; }

    public string Name { get; set; }

    public string FromName { get; set; }
    public string FromEmail { get; set; }

    public bool HideEmailSection { get; set; }
    internal string _toEmails { get; set; }

    public List<EmailClass> ToEmails
    {
        get => String.IsNullOrEmpty(_toEmails) ? null : JsonConvert.DeserializeObject<List<EmailClass>>(_toEmails);
        set => _toEmails = JsonConvert.SerializeObject(value);
    }

    internal string _bccEmails { get; set; }

    public List<EmailClass> BccEmails
    {
        get => String.IsNullOrEmpty(_bccEmails) ? null : JsonConvert.DeserializeObject<List<EmailClass>>(_bccEmails);
        set => _bccEmails = JsonConvert.SerializeObject(value);
    }

    internal string _ccEmails { get; set; }

    public List<EmailClass> CcEmails
    {
        get => String.IsNullOrEmpty(_ccEmails) ? null : JsonConvert.DeserializeObject<List<EmailClass>>(_ccEmails);
        set => _ccEmails = JsonConvert.SerializeObject(value);
    }

    public string Subject { get; set; }
    public string Content { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public TemplateType? TemplateType { get; set; }
    public bool IsActive { get; set; }
}

public class EmailClass
{
    public string Email { get; set; }
}
public enum TemplateType
{
    Admin = 1,
    User = 2
}
