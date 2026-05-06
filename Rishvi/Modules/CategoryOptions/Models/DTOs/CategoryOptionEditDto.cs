namespace Rishvi.Modules.CategoryOptions.Models.DTOs;

public class CategoryOptionEditDto
{
    public Guid Id { get; set; }
    public int ShortOrder { get; set; }
    public string CategoryOptionName { get; set; }
    public List<Guid> CategoryId { get; set; }
}
