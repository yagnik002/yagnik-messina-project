namespace Rishvi.Modules.ReleaseNotes.Models;

public class ReleaseNote : IModificationHistory
{
    public Guid Id { get; set; }

    public string Title { get; set; }
    public DateTime ReleaseDate { get; set; }
    public string Note { get; set; }

    public bool IsActive { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
