namespace Rishvi.Modules.EbayCategories.Models.DTOs;

public class EbayCategoryFilterDto : BaseFilterDto
{
    public EbayCategoryFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }
    public string EbayCategoryName { get; set; }
    public string EbayCategoryCode { get; set; }
    public Guid? GenderId { get; set; }
    public string CategoryName { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? CreatedById { get; set; }
}
