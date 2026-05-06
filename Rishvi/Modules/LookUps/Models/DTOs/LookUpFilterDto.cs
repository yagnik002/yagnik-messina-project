namespace Rishvi.Modules.LookUps.Models.DTOs;

public class LookUpFilterDto : BaseFilterDto
{
	public LookUpFilterDto()
	{
		SortColumn = "CreatedAt";
		SortType = "DESC";
	}

	public int? LookUpMasterId { get; set; }
	public string Name { get; set; }
	public Guid? CreatedById { get; set; }
}
