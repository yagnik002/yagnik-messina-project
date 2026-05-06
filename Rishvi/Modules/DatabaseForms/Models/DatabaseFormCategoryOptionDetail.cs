using Rishvi.Modules.CategoryOptions.Models;

namespace Rishvi.Modules.DatabaseForms.Models;

public class DatabaseFormCategoryOptionDetail : IModificationHistory
{
    public Guid Id { get; set; }

    public Guid DatabaseFormId { get; set; }
    public DatabaseForm DatabaseForm { get; set; }

    public Guid CategoryOptionId { get; set; }
    public CategoryOption CategoryOption { get; set; }

    public string CategoryOptionValue { get; set; }

    public bool IsAIData { get; set; }

    public string StandardDeviations { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
