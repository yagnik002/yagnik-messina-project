namespace Rishvi.Modules.BrandLookupPercentages.Models.DTOs;

public class PriceSuggestorLogFilterDto : BaseFilterDto
{
	public PriceSuggestorLogFilterDto()
	{
		SortColumn = "CreatedAt";
		SortType = "DESC";
	}

	public string Name { get; set; }
	public string Status { get; set; }
}
