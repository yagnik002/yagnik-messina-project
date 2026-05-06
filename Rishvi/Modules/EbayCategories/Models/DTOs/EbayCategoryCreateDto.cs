namespace Rishvi.Modules.EbayCategories.Models.DTOs;

public class EbayCategoryCreateDto
{
    public Guid CategoryId { get; set; }
    public string EbayCategoryName { get; set; }
    public string EbayCategoryCode { get; set; }
    public Guid GenderId { get; set; }
}

public class EbayCategoryImportCreateDto
{
    public string Gender { get; set; }
    public string Category { get; set; }
    public string EbayCategoryName { get; set; }
    public string EbayCategoryCode { get; set; }
    public Guid CreatedById { get; set; }
}
