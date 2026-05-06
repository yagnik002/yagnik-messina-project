namespace Rishvi.Modules.DatabaseForms.Models.DTOs;

public class DatabaseFormFilterDto : BaseFilterDto
{
    public DatabaseFormFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "ASC";
    }

    public Guid? StudioId { get; set; }
    public Guid? UserId { get; set; }
    public DateTime? Date { get; set; }
    public string DatabaseFormTitle { get; set; }
    public string SKU { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? ConditionId { get; set; }
    public Guid? GenderId { get; set; }
    public bool? IsImportToLinnworks { get; set; }
    public int? Quantity { get; set; }
    public Guid? CreatedById { get; set; }
    public bool IsArchive { get; set; }
    public decimal? Price { get; set; }
}
