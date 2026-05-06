namespace Rishvi.Modules.BrandLookupPercentages.Models.DTOs;

public class BrandLookupPercentageFilterDto : BaseFilterDto
{
	public BrandLookupPercentageFilterDto()
	{
		SortColumn = "CreatedAt";
		SortType = "DESC";
	}

	public string BrandName { get; set; }
	public Guid? BrandId { get; set; }
	public decimal? Percentage { get; set; }
	public Guid? CreatedById { get; set; }
}
