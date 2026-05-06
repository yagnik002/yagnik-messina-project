using Rishvi.Modules.LookUps.Models;

namespace Rishvi.Modules.EbayCategories.Models;

public class EbayCategory : IModificationHistory
{
    public Guid Id { get; set; }

    public Guid CategoryId { get; set; }
    public LookUp Category { get; set; }
    public Guid GenderId { get; set; }
    public LookUp Gender { get; set; }

    public string EbayCategoryName { get; set; }
    public string EbayCategoryCode { get; set; }

    public bool IsActive { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
