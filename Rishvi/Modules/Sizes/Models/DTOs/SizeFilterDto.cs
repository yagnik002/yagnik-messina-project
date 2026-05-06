namespace Rishvi.Modules.Sizes.Models.DTOs;

public class SizeFilterDto : BaseFilterDto
{
	public SizeFilterDto()
	{
		SortColumn = "CreatedAt";
		SortType = "DESC";
	}
	public Guid? Id { get; set; }
	public string SizeName { get; set; }
	public string SizeTitle { get; set; }

	public Guid? GenderId { get; set; }
	public string CategoryName { get; set; }
	public Guid? CategoryId { get; set; }
	public Guid? CreatedById { get; set; }

	// Filter Properties
}
