namespace Rishvi.Modules.DatabaseForms.Models.DTOs;

public class DatabaseFormGroupByListDto
{
    public Guid StudioId { get; set; }
    public string StudioName { get; set; }
    public Guid? UserId { get; set; }
    public string UserName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ExportTime { get; set; }
    public int NoOfItems { get; set; }
    public int CompletedItems { get; set; }
    public decimal CompletedPercentage => Math.Round((decimal)(100 * CompletedItems) / NoOfItems, 2);
    public int ReviewedItems { get; set; }
    public decimal ReviewedPercentage => Math.Round((decimal)(100 * ReviewedItems) / NoOfItems, 2);

    public string CompletedBy { get; set; }
    public string ReviewedBy { get; set; }
    public string ExportBy { get; set; }
    public bool IsImportToLinnworks { get; set; }
    public int CompletedPercentageForImage { get; set; }
}
