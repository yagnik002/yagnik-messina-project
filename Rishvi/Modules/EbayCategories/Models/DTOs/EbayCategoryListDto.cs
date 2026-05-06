namespace Rishvi.Modules.EbayCategories.Models.DTOs;

public class EbayCategoryListDto
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; }
    public Guid GenderId { get; set; }
    public string GenderText { get; set; }
    public string EbayCategoryName { get; set; }
    public string EbayCategoryCode { get; set; }
    public Guid CreatedById { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}
