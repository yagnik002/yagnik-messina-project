namespace Rishvi.Modules.StudioForms.Models.DTOs;

public class StudioFormListDto
{
    public Guid Id { get; set; }
    public string StudioName { get; set; }

    public string UserName { get; set; }

    public string SKU { get; set; }
    public string ConsignmentId { get; set; }
    public string UPC { get; set; }
    public int Quantity { get; set; }

    public string ConditionName { get; set; }

    public Guid GenderId { get; set; }
    public string GenderText { get; set; }
    public string TagsIds { get; set; }

    public string CategoryName { get; set; }
    public DateTime CreatedAt { get; set; }
    
    public bool IsSkuImportedToLinnworks { get; set; }
    public string SkuBinRack { get; set; }
}
