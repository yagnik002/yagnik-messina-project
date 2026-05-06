namespace Rishvi.Modules.StudioForms.Models.DTOs;

public class StudioFormGroupByFilterDto : BaseFilterDto
{
	public StudioFormGroupByFilterDto()
	{
		SortColumn = "Date";
		SortType = "DESC";
	}

	public Guid? StudioId { get; set; }
	public Guid? UserId { get; set; }
	public Guid? TagsId { get; set; }
	public bool IsArchive { get; set; }
}
