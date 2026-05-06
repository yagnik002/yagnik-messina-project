namespace Rishvi.Modules.CategoryOptions.Models;

public class CategoryOption : IModificationHistory
{
    public Guid Id { get; set; }
    public int ShortOrder { get; set; }
    public string CategoryOptionName { get; set; }
    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<CategoryWiseCategoryOption> CategoryWiseCategoryOption { get; set; }
}
