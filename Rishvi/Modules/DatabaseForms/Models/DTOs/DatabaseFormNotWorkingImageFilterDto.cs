namespace Rishvi.Modules.DatabaseForms.Models.DTOs;

public class DatabaseFormNotWorkingImageFilterDto : BaseFilterDto
{
    public DatabaseFormNotWorkingImageFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }
}
