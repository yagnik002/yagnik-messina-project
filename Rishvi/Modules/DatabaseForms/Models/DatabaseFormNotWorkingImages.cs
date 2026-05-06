namespace Rishvi.Modules.DatabaseForms.Models;


public class DatabaseFormNotWorkingImages : IModificationHistory
{
    public Guid Id { get; set; }
    public string ImageLink { get; set; }
    public string EditedImageLink { get; set; }
    public bool IsWorking { get; set; }
    public string Notes { get; set; }
    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
