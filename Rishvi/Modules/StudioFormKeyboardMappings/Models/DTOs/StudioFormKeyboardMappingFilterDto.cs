namespace Rishvi.Modules.StudioFormKeyboardMappings.Models.DTOs;

public class StudioFormKeyboardMappingFilterDto : BaseFilterDto
{
    public StudioFormKeyboardMappingFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }

    public string KeyCombination { get; set; }
    public Guid? CreatedById { get; set; }
    public Guid? StudioFormComponentId { get; set; }
}
