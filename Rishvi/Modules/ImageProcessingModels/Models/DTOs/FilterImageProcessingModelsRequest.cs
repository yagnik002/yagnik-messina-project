namespace Rishvi.Modules.ImageProcessingModels.Models.DTOs;

public class FilterImageProcessingModelsRequest : BaseFilterDto
{
    public FilterImageProcessingModelsRequest()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }
    
    public string Name { get; set; }
    public Guid? CreatedById { get; set; }
}
