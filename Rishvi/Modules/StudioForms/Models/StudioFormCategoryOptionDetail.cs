using Rishvi.Modules.CategoryOptions.Models;

namespace Rishvi.Modules.StudioForms.Models;

public class StudioFormCategoryOptionDetail : IModificationHistory
{
    public Guid Id { get; set; }

    public Guid StudioFormId { get; set; }
    public StudioForm StudioForm { get; set; }

    public Guid CategoryOptionId { get; set; }
    public CategoryOption CategoryOption { get; set; }

    public string CategoryOptionValue { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
