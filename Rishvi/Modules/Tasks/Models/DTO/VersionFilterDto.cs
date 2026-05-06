namespace Rishvi.Modules.Tasks.Models.DTOs;

public class VersionFilterDto : BaseFilterDto
{
    public VersionFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }

    public Guid? Id { get; set; }
    public string VersionNumber { get; set; }

    public Guid? CreatedById { get; set; }
}
