namespace Rishvi.Modules.CategoryOptions.Models.DTOs;

public class CategoryOptionListDto
{
    public Guid Id { get; set; }
    public int ShortOrder { get; set; }
    public string CategoryOptionName { get; set; }
    public Guid CreatedById { get; set; }

    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<Guid> MasterCategoryIds { get; set; }
    public List<string> MasterCategory { get; set; }
    public string MasterCategoryText => string.Join(',', MasterCategory);
}
