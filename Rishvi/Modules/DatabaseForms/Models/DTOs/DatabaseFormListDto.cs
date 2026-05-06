namespace Rishvi.Modules.DatabaseForms.Models.DTOs;

public class DatabaseFormListDto
{
    public Guid Id { get; set; }
    public string StudioName { get; set; }
    public Guid UserId { get; set; }
    public string UserName { get; set; }
    public string DatabaseFormTitle { get; set; }
    public string PrimaryImage { get; set; }
    public string SKU { get; set; }
    public string CategoryName { get; set; }
    public string ConditionName { get; set; }
    public Guid? GenderId { get; set; }
    public string GenderText { get; set; }
    public bool IsImportToLinnworks { get; set; }
    public int Quantity { get; set; }
    public string DatabaseFormStatus { get; set; }
    public string ReviewedStatus { get; set; }
    public string ReviewedBy { get; set; }
    public DateTime? ReviewTime { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CompletedBy { get; set; }
    public string Tags { get; set; }
    public string BrandName { get; set; }
    public DateTime? CompletedTime { get; set; }
    public decimal? Price { get; set; }
    public string SizeStandardDeviations { get; set; }

    public string BrandTags { get; set; }

    public bool IsSkuImportedToLinnworks { get; set; }
    public string SkuBinRack { get; set; }
    public bool IsSkuReadyToList { get; set; }
}
