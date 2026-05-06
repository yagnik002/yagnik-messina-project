namespace Rishvi.Modules.LookUps.Models;

public class LookUpMaster : IModificationHistory
{
    public int Id { get; set; }
    public string Name { get; set; }
    public bool IsActive { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public List<LookUp> LookUp { get; set; }
}
