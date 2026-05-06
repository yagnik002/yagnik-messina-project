namespace Rishvi.Modules.DatabaseForms.Models.DTOs;

public class DatabaseFormEditDto
{
    public Guid Id { get; set; }
    public string DatabaseFormTitle { get; set; }
    public string SKU { get; set; }

    public Guid? BrandId { get; set; }
    public bool IsBrandIdAIData { get; set; }

    public Guid? GenderId { get; set; }
    public bool IsGenderIdAIData { get; set; }

    public Guid? CategoryId { get; set; }
    public bool IsCategoryIdAIData { get; set; }

    public Guid? EbayCategoryId { get; set; }
    public bool IsEbayCategoryIdAIData { get; set; }

    public Guid? SizeId { get; set; }
    public Guid? StudioFormId { get; set; }
    public Guid? UserId { get; set; }
    public DateTime? CreatedAt { get; set; }
    public Guid? StudioId { get; set; }

    public string SizeTitle { get; set; }
    public string DescriptionLabel { get; set; }
    public bool LabelSizeDifferFromMeasurmentAndFit { get; set; }

    public Guid? ConditionId { get; set; }
    public string SizeStandardDeviations { get; set; }
    public string AdditionalConditionRemark { get; set; }
    public decimal? Price { get; set; }

    public string ConsignmentId { get; set; }
    public string UPC { get; set; }
    public int Quantity { get; set; }
    public decimal? RRP { get; set; }

    public Guid? FeaturesTypeId { get; set; }
    public bool IsFeaturesTypeIdAIData { get; set; }

    public Guid? FabricsFitsTypeId { get; set; }
    public bool IsFabricsFitsTypeIdAIData { get; set; }

    public Guid? ItemTypeId { get; set; }
    public bool IsItemTypeIdAIData { get; set; }

    public Guid? StyleId { get; set; }
    public bool IsStyleIdAIData { get; set; }

    public string FeaturesIds { get; set; }
    public List<Guid> FeaturesIdsList => !string.IsNullOrEmpty(FeaturesIds) ? FeaturesIds.Split(',').Select(s => Guid.Parse(s)).ToList() : null;

    public string AccentsIds { get; set; }

    public List<Guid> AccentsIdsList => !string.IsNullOrEmpty(AccentsIds) ? AccentsIds.Split(',').Select(s => Guid.Parse(s)).ToList() : null;

    public Guid? ColourId { get; set; }
    public bool IsColourIdAIData { get; set; }

    public Guid? ModelId { get; set; }
    public bool IsModelIdAIData { get; set; }

    public Guid? PatternId { get; set; }
    public bool IsPatternIdAIData { get; set; }

    public Guid? MaterialId { get; set; }
    public bool IsMaterialIdAIData { get; set; }

    public Guid? ClouserId { get; set; }
    public bool IsClourserIdAIData { get; set; }

    public Guid? FitId { get; set; }
    public bool IsFitIdAIData { get; set; }

    public string OtherMaterial { get; set; }

    public Guid? FabricTypeId { get; set; }
    public bool IsFabricTypeIdAIData { get; set; }

    public Guid? NecklineId { get; set; }
    public bool IsNecklineIdAIData { get; set; }

    public Guid? SleeveLengthId { get; set; }
    public bool IsSleeveLengthIdAIData { get; set; }
        
    public Guid? ShoeShaftStyleId { get; set; }
    public bool IsShoeShaftStyleIdAIData { get; set; }

    public Guid? ToeShapeId { get; set; }
    public bool IsToeShapeIdAIData { get; set; }
        
    public bool Vintage { get; set; }
    public string Notes { get; set; }
    public List<DatabaseFormCategoryOptionEditDto> CategoryOptions { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public bool IsReview { get; set; }
    public string ConditionCommentIds { get; set; }
    public string DescriptionLabelIds { get; set; }
    public bool IsDescriptionLabelIdsAIData { get; set; }
    public string NotesIds { get; set; }
    public List<KeyValueDto> KeyValueForConditionComment { get; set; }
    public List<KeyValueDto> KeyValueForDescription { get; set; }
    public List<KeyValueDto> KeyValueForNotes { get; set; }

    public List<string> BrandTags { get; set; }

    public EbayPricingDto EbayPricing { get; set; }

    public AisteticData AisteticData { get; set; }
    
    public bool IsSkuImportedToLinnworks { get; set; }
    public string SkuBinRack { get; set; }
    public bool IsSkuReadyToList { get; set; }
    
    public bool IncludeAiDescriptionInExport { get; set; }
    public bool IncludeAiConditionInExport { get; set; }
    public bool IncludeAiCountryOfManufactureInExport { get; set; }
    public bool IncludeAiWashingInstructionsInExport { get; set; }
    public bool IncludeAiExactMaterialCompositionInExport { get; set; }
    public bool IncludeAiDefectsInExport { get; set; }
}

public class DatabaseFormCategoryOptionEditDto
{
    public Guid Id { get; set; }
    public string CategoryOptionName { get; set; }
    public Guid CategoryOptionId { get; set; }
    public string CategoryOptionValue { get; set; }

    public string StandardDeviations { get; set; }

    public bool IsAiData { get; set; }
}

public class DatabaseFormTagsDto
{
    public Guid StudioId { get; set; }
    public DateTime CreateedAtDate { get; set; }
    public string TagsIdsForUpdate { get; set; }
}
