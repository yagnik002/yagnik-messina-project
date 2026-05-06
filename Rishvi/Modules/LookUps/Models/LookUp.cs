namespace Rishvi.Modules.LookUps.Models;

public class LookUp : IModificationHistory
{
    public Guid Id { get; set; }
    public int LookUpMasterId { get; set; }
    public LookUpMaster LookUpMaster { get; set; }
    public string BrandName { get; set; }
    public bool IsActive { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

}
