namespace Rishvi.Modules.CollectItems.Models.DTOs;

public class MoveToCollectItemDto
{
    public Guid DatabaseFormId { get; set; }
    
    public string Reason { get; set; }
}