namespace Rishvi.Modules.StudioForms.Models.DTOs;

public class StudioInUseFilterDto : BaseFilterDto
{
    public StudioInUseFilterDto()
    {
        SortColumn = "UserName";
        SortType = "DESC";
    }
}
