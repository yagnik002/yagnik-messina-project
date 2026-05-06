using Rishvi.Modules.EmailTemplates.Models;

namespace Rishvi.Modules.EmailTemplates.Admin.Models.DTOs;

public class EmailTemplateEditDto
{
    public EmailTemplateEditDto()
    {
        ToEmails = new List<EmailClass>();
        BccEmails = new List<EmailClass>();
        CcEmails = new List<EmailClass>();
        TemplateType = new TemplateType();
    }
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Subject { get; set; }
    public string Content { get; set; }
    public string FromName { get; set; }
    public string FromEmail { get; set; }
    public string ToEmail { get; set; }
    public string CcEmail { get; set; }
    public string BccEmail { get; set; }
    public List<EmailClass> ToEmails { get; set; }
    public List<EmailClass> BccEmails { get; set; }
    public List<EmailClass> CcEmails { get; set; }
    public TemplateType TemplateType { get; set; }
    public bool? IsActive { get; set; }
}
