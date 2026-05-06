namespace Rishvi.Modules.DatabaseForms.Models.DTOs;

public class ReviewDateDto
{
    public Guid Id { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string SKU { get; set; }
    public decimal? Price { get; set; }
    public string ConsignmentId { get; set; }
    public string UPC { get; set; }
    public Guid? SizeId { get; set; }
    public string SizeTitle { get; set; }
    public string DescriptionLabel { get; set; }
    public bool IsCompleted { get; set; }
    public bool IsReviewed { get; set; }
    public List<DatabaseFormCategoryOptionReviewDto> CategoryOptions { get; set; }
    public List<DatabaseFormImagesReviewDto> Images { get; set; }
    public Guid? ConditionId { get; set; }
    public Guid? ColourId { get; set; }
    public Guid? PatternId { get; set; }
    public Guid? MaterialId { get; set; }
    public Guid? ClouserId { get; set; }
    public Guid? FitId { get; set; }
    public string OtherMaterial { get; set; }
    public Guid? FabricTypeId { get; set; }
    public Guid? FeaturesTypeId { get; set; }
    public Guid? FabricsFitsTypeId { get; set; }
    public Guid? ItemTypeId { get; set; }
    public Guid? StyleId { get; set; }
    public string FeaturesIds { get; set; }
    public List<Guid> FeaturesIdsList => !string.IsNullOrEmpty(FeaturesIds) ? FeaturesIds.Split(',').Select(s => Guid.Parse(s)).ToList() : null;
    public string AccentsIds { get; set; }
    public List<Guid> AccentsIdsList => !string.IsNullOrEmpty(AccentsIds) ? AccentsIds.Split(',').Select(s => Guid.Parse(s)).ToList() : null;
    public string AdditionalConditionRemark { get; set; }
    public Guid? ModelId { get; set; }
    public string DatabaseFormTitle { get; set; }
    public Guid? BrandId { get; set; }
    public int Quantity { get; set; }
    public decimal? RRP { get; set; }
    public Guid? GenderId { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? EbayCategoryId { get; set; }
    public bool LabelSizeDifferFromMeasurmentAndFit { get; set; }
    public Guid? NecklineId { get; set; }
    public Guid? SleeveLengthId { get; set; }
    public Guid? ShoeShaftStyleId { get; set; }
    public Guid? ToeShapeId { get; set; }

    public bool Vintage { get; set; }
    public string Notes { get; set; }

    public string ConditionCommentIds { get; set; }
    public string DescriptionLabelIds { get; set; }
    public string NotesIds { get; set; }
}
