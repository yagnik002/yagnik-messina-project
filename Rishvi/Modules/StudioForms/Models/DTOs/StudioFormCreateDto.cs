namespace Rishvi.Modules.StudioForms.Models.DTOs;

public class StudioFormCreateDto
{
    public Guid StudioId { get; set; }

    public Guid UserId { get; set; }

    public string SKU { get; set; }
    public string ConsignmentId { get; set; }
    public string UPC { get; set; }
    public int Quantity { get; set; }
    public decimal? RRP { get; set; }

    public Guid ConditionId { get; set; }
    public Guid? BrandId { get; set; }

    public string DescriptionLabel { get; set; }
    public Guid? MaterialId { get; set; }
    public string OtherMaterial { get; set; }
    public string ConditionComment { get; set; }
    public string conditionComments { get; set; }

    public Guid GenderId { get; set; }

    public Guid CategoryId { get; set; }
    public string Notes { get; set; }
    public string Tag { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string ConditionCommentIds { get; set; }
    public string DescriptionLabelIds { get; set; }
    public string NotesIds { get; set; }
    public string TagsIds { get; set; }
    public List<StudioFormCategoryOptionCreateDto> CategoryOptions { get; set; }

}

public class StudioFormCategoryOptionCreateDto
{
    public Guid CategoryOptionId { get; set; }
    public string CategoryOptionValue { get; set; }
}

public class StudioFormImportCreateDto
{
    public string StudioName { get; set; }
    public string SKU { get; set; }
    public string ConsignmentId { get; set; }
    public string UPC { get; set; }
    public int Quantity { get; set; }
    public string Gender { get; set; }
    public string CategoryName { get; set; }
    public string ConditionName { get; set; }
    public string ConditionComment { get; set; }
    public Guid CreatedById { get; set; }
}
