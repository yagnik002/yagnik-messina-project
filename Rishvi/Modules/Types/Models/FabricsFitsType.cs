using Rishvi.Modules.EbayCategories.Models;
using Rishvi.Modules.LookUps.Models;

namespace Rishvi.Modules.Types.Models;

public class FabricsFitsType : IModificationHistory
{
    public Guid Id { get; set; }
    public Guid GenderId { get; set; }
    public LookUp Gender { get; set; }
    public Guid CategoryId { get; set; }
    public LookUp Category { get; set; }

    public Guid EbayCategoryId { get; set; }
    public EbayCategory EbayCategory { get; set; }

    public string FabricsFitsName { get; set; }

    public bool IsActive { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
