namespace Rishvi.Modules.EmailTemplates.Models.DTOs;

public class EmailTemplateListtDto
{
    public Guid Id { get; set; }
    public string EmailTemplateType { get; set; }
    public string Name { get; set; }
    public string Subject { get; set; }
    public string TemplateType { get; set; }
    public bool IsActive { get; set; }
    public string IsActiveText { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
