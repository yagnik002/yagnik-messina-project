namespace Rishvi.Modules.CollectItems.Models.DTOs;

public class CollectItemListDto
{
    public Guid Id { get; set; }
    
    public string StudioName { get; set; }
    
    public string SKU { get; set; }
    
    public string ImageUrl { get; set; }
    
    public string Reason { get; set; }
    
    public string BinRack { get; set; }
    
    public Guid CreatedById { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    
    public bool IsCollected { get; set; }
    
    public Guid? CollectedById { get; set; }
    public string? CollectedBy { get; set; }
    public DateTime? CollectedAt { get; set; }
}