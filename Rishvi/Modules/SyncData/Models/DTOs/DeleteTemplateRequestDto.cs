namespace Rishvi.Modules.SyncData.Models.DTOs;


public class DeleteTemplateRequestDto : BaseFilterDto
{
    public DeleteTemplateRequestDto()
    {
        SortColumn = "DeletedAt";
        SortType = "DESC";
    }

    public string SKU { get; set; }
    public string Title { get; set; }
    public string ErrorMsg { get; set; }
    public DateTime? DeletedAt { get; set; }
}
