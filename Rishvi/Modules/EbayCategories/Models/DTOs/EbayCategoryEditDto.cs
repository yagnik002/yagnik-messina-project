namespace Rishvi.Modules.EbayCategories.Models.DTOs;

public class EbayCategoryEditDto
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }
    public Guid GenderId { get; set; }
    public string EbayCategoryName { get; set; }
    public string EbayCategoryCode { get; set; }
    public bool IsActive { get; set; }
}
