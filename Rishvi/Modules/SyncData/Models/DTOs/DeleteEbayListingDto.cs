namespace Rishvi.Modules.SyncData.Models.DTOs;


public class DeleteEbayListingDto
{
    public Guid Id { get; set; }
    public string SKU { get; set; }
    public string Title { get; set; }
    public string ErrorMsg { get; set; }
    public DateTime? DeletedAt { get; set; }

}
