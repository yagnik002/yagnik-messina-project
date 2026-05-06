namespace Rishvi.Modules.DatabaseForms.Models.DTOs;

public class DatabaseFormGroupByFilterDto : BaseFilterDto
{
	public DatabaseFormGroupByFilterDto()
	{
		SortColumn = "CreatedAt";
		SortType = "DESC";
	}

	public Guid? StudioId { get; set; }
	public Guid? UserId { get; set; }
	public Guid? TagsId { get; set; }
	public string AssignedUserId { get; set; }
	public bool IsArchive { get; set; }
}
