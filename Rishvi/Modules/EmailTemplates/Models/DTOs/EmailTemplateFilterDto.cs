namespace Rishvi.Modules.EmailTemplates.Admin.Models.DTOs;

public class EmailTemplateFilterDto : BaseFilterDto
{
    public EmailTemplateFilterDto()
    {
        SortColumn = "Name";
        SortType = "ASC";
    }

    public Guid? Id { get; set; }
    public string Name { get; set; }
    public string Subject { get; set; }
    public bool? IsActive { get; set; }
}
