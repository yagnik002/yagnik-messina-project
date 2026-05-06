namespace Rishvi.Modules.ImageProcessingSettings.Models.DTOs;

public class FilterImageProcessingSettingsRequest : BaseFilterDto
{
    public FilterImageProcessingSettingsRequest()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }
    
    public Guid? CreatedById { get; set; }
}
