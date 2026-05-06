namespace Rishvi.Modules.DatabaseForms.Models.DTOs;

public class DatabaseFormReviewDto
{
    public Guid Id { get; set; }
    public string DatabaseFormTitle { get; set; }
    public string SKU { get; set; }
    public decimal? Price { get; set; }
    public string ConsignmentId { get; set; }
    public string UPC { get; set; }
    public int Quantity { get; set; }
    public decimal? RRP { get; set; }
    public Guid? BrandId { get; set; }

    public bool IsBrandIdAIData { get; set; }
    public string Brand { get; set; }
    public Guid? GenderId { get; set; }
    public bool IsGenderIdAIData { get; set; }

    public string Gender { get; set; }

    public Guid? CategoryId { get; set; }
    public bool IsCategoryIdAIData { get; set; }

    public string Category { get; set; }
    public Guid? EbayCategoryId { get; set; }
    public bool IsEbayCategoryIdAIData { get; set; }

    public string EbayCategory { get; set; }

    public Guid? SizeId { get; set; }
    public string SizeTitle { get; set; }
    public string DescriptionLabel { get; set; }
       
    public string ItemType { get; set; }
    public bool IsItemTypeIdAIData { get; set; }
    public string FabricsFitsType { get; set; }
    public string FeaturesType { get; set; }
    public string Colour { get; set; }

    public bool IsCompleted { get; set; }
    public bool IsReviewed { get; set; }
    public List<DatabaseFormCategoryOptionReviewDto> CategoryOptions { get; set; }
    public List<DatabaseFormImagesReviewDto> Images { get; set; }
    
    public Guid? FeaturesTypeId { get; set; }
    public bool IsFeaturesTypeIdAIData { get; set; }

    public Guid? FabricsFitsTypeId { get; set; }
    public bool IsFabricsFitsTypeIdAIData { get; set; }

    public Guid? ItemTypeId { get; set; }
    public Guid? FabricTypeId { get; set; }
    public bool IsFabricTypeIdAIData { get; set; }
    public Guid? ConditionId { get; set; }
    public Guid? ColourId { get; set; }
    public bool IsColourIdAIData { get; set; }
    public Guid? PatternId { get; set; }
    public bool IsPatternIdAIData { get; set; }
    public Guid? MaterialId { get; set; }
    public bool IsMaterialIdAIData { get; set; }
    public Guid? ClouserId { get; set; }
    public bool IsClourserIdAIData { get; set; }
    public Guid? ModelId { get; set; }
    public bool IsModelIdAIData { get; set; }
    public Guid? StyleId { get; set; }
    public bool IsStyleIdAIData { get; set; }
    
    public Guid? ShoeShaftStyleId { get; set; }
    public bool IsShoeShaftStyleIdAIData { get; set; }
    
    public Guid? ToeShapeId { get; set; }
    public bool IsToeShapeIdAIData { get; set; }
    
    public string AdditionalConditionRemark { get; set; }
    public bool LabelSizeDifferFromMeasurmentAndFit { get; set; }
    public string Notes { get; internal set; }
    public string OtherMaterial { get; internal set; }
    public string FeaturesIds { get; internal set; }
    public List<Guid> FeaturesIdsList => !string.IsNullOrEmpty(FeaturesIds) ? FeaturesIds.Split(',').Select(s => Guid.Parse(s)).ToList() : null;
    public string AccentsIds { get; internal set; }
    public List<Guid> AccentsIdsList => !string.IsNullOrEmpty(AccentsIds) ? AccentsIds.Split(',').Select(s => Guid.Parse(s)).ToList() : null;
    public Guid? FitId { get; internal set; }
    public bool IsFitIdAIData { get; set; }
    public Guid? NecklineId { get; internal set; }
    public bool IsNecklineIdAIData { get; set; }
    public Guid? SleeveLengthId { get; internal set; }
    public bool IsSleeveLengthIdAIData { get; set; }
    public string ConditionCommentIds { get; set; }
    public string DescriptionLabelIds { get; set; }
    public bool IsDescriptionLabelIdsAIData { get; set; }
    public string NotesIds { get; set; }
    public List<KeyValueDto> KeyValueForConditionComment { get; set; }
    public List<KeyValueDto> KeyValueForDescription { get; set; }
    public List<KeyValueDto> KeyValueForNotes { get; set; }

    public List<string> BrandTags { get; set; }
    public bool IsMovedToCollectItems { get; set; }

    public EbayPricingDto EbayPricing { get; set; }
    public AisteticData AisteticData { get; set; }
    
    public Guid? UserId { get; set; }
    public DateTime? CreatedAt { get; set; }
    public Guid? StudioId { get; set; }
    
    public bool IncludeAiDescriptionInExport { get; set; }
    public bool IncludeAiConditionInExport { get; set; }
    public bool IncludeAiCountryOfManufactureInExport { get; set; }
    public bool IncludeAiWashingInstructionsInExport { get; set; }
    public bool IncludeAiExactMaterialCompositionInExport { get; set; }
    public bool IncludeAiDefectsInExport { get; set; }
}

public class DatabaseFormCategoryOptionReviewDto
{
    public Guid Id { get; set; }
    public string CategoryOptionName { get; set; }
    public Guid CategoryOptionId { get; set; }
    public string CategoryOptionValue { get; set; }
    public bool IsAiData { get; set; }
}

public class DatabaseFormImagesReviewDto
{
    public string ImageLink { get; set; }
    public bool IsSKUReference { get; set; }
}
