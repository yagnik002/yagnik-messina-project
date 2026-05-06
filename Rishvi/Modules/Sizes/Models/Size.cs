using Rishvi.Modules.LookUps.Models;

namespace Rishvi.Modules.Sizes.Models;

public class Size : IModificationHistory
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }
    public LookUp Category { get; set; }

    public Guid GenderId { get; set; }
    public LookUp Gender { get; set; }
    public string SizeName { get; set; }
    public string SizeTitle { get; set; }

    public bool IsActive { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public enum Gender
{
    Mens = 1,
    Boys = 2,
    Babyboys = 3,
    Womens = 4,
    Girls = 5,
    BabyGirls = 6
}
