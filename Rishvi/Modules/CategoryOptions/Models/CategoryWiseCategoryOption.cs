using Rishvi.Modules.LookUps.Models;

namespace Rishvi.Modules.CategoryOptions.Models;

public class CategoryWiseCategoryOption
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }
    public LookUp Category { get; set; }
    public Guid CategoryOptionId { get; set; }
    public CategoryOption CategoryOption { get; set; }
}
