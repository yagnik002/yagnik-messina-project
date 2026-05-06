namespace Rishvi.Modules.StudioForms.Models.DTOs;

public class StudioFormGroupByListDto
{
    public Guid StudioId { get; set; }
    public string StudioName { get; set; }
    public Guid UserId { get; set; }
    public string UserName { get; set; }
    public DateTime CreatedAt { get; set; }
    public int NoOfItems { get; set; }
    public int NoOfItemsImportedToLinnworks { get; set; }
    public int NoOfItemsWithBinRackAssigned { get; set; }
    public string Tags { get; set; }
}
