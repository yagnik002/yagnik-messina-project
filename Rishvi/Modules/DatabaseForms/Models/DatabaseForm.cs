using Rishvi.Modules.EbayCategories.Models;
using Rishvi.Modules.LookUps.Models;
using Rishvi.Modules.Sizes.Models;
using Rishvi.Modules.StudioForms.Models;
using Rishvi.Modules.Types.Models;

namespace Rishvi.Modules.DatabaseForms.Models;

public class DatabaseForm : IModificationHistory
{
    public Guid Id { get; set; }

    public Guid StudioFormId { get; set; }
    public StudioForm StudioForm { get; set; }
    
    public Guid? UserId { get; set; }
    public AdminUser User { get; set; }

    public string DatabaseFormTitle { get; set; }
    public string SKU { get; set; }

    public Guid? BrandId { get; set; }
    public bool IsBrandIdAIData { get; set; }
    public LookUp Brand { get; set; }

    public Guid? GenderId { get; set; }
    public bool IsGenderIdAIData { get; set; }
    public LookUp Gender { get; set; }
        
    public Guid? CategoryId { get; set; }
    public bool IsCategoryIdAIData { get; set; }
    public LookUp Category { get; set; }

    public Guid? EbayCategoryId { get; set; }
    public bool IsEbayCategoryIdAIData { get; set; }
    public EbayCategory EbayCategory { get; set; }

    public Guid? SizeId { get; set; }
    public Size Size { get; set; }
    public string SizeStandardDeviations { get; set; }
    public string SizeTitle { get; set; }
    public string DescriptionLabel { get; set; }
    public bool LabelSizeDifferFromMeasurmentAndFit { get; set; }

    public Guid? ConditionId { get; set; }
    public LookUp Condition { get; set; }

    public string AdditionalConditionRemark { get; set; }
    public decimal? Price { get; set; }

    public Guid? FeaturesTypeId { get; set; }
    public bool IsFeaturesTypeIdAIData { get; set; }
    public FeaturesType FeaturesType { get; set; }

    public Guid? FabricsFitsTypeId { get; set; }
    public bool IsFabricsFitsTypeIdAIData { get; set; }
    public FabricsFitsType FabricsFitsType { get; set; }

    public Guid? ItemTypeId { get; set; }
    public bool IsItemTypeIdAIData { get; set; }
    public ItemType ItemType { get; set; }

    public Guid? StyleId { get; set; }
    public bool IsStyleIdAIData { get; set; }
    public LookUp Style { get; set; }

    public string FeaturesIds { get; set; }
    public bool IsFeaturesIdsAIData { get; set; }

    public string AccentsIds { get; set; }
    public bool IsAccentsIdsAIData { get; set; }

    public Guid? ColourId { get; set; }
    public bool IsColourIdAIData { get; set; }
    public LookUp Colour { get; set; }

    public Guid? ModelId { get; set; }
    public bool IsModelIdAIData { get; set; }
    public LookUp Model { get; set; }

    public Guid? PatternId { get; set; }
    public bool IsPatternIdAIData { get; set; }
    public LookUp Pattern { get; set; }

    public Guid? MaterialId { get; set; }
    public bool IsMaterialIdAIData { get; set; }
    public LookUp Material { get; set; }

    public Guid? ClouserId { get; set; }
    public bool IsClourserIdAIData { get; set; }
    public LookUp Clouser { get; set; }

    public Guid? FitId { get; set; }
    public bool IsFitIdAIData { get; set; }
    public LookUp Fit { get; set; }

    public string OtherMaterial { get; set; }

    public Guid? FabricTypeId { get; set; }
    public bool IsFabricTypeIdAIData { get; set; }
    public LookUp FabricType { get; set; }

    public Guid? NecklineId { get; set; }
    public bool IsNecklineIdAIData { get; set; }
    public LookUp Neckline { get; set; }

    public Guid? SleeveLengthId { get; set; }
    public bool IsSleeveLengthIdAIData { get; set; }
    public LookUp SleeveLength { get; set; }
        
    public Guid? ShoeShaftStyleId { get; set; }
    public bool IsShoeShaftStyleIdAIData { get; set; }
    public LookUp ShoeShaftStyle { get; set; }

    public Guid? ToeShapeId { get; set; }
    public bool IsToeShapeIdAIData { get; set; }
    public LookUp ToeShape { get; set; }
        
    public string ConsignmentId { get; set; }
    public string UPC { get; set; }
    public int Quantity { get; set; }
    public decimal? RRP { get; set; }
    public bool Vintage { get; set; }
    public string Notes { get; set; }
    public bool IsImportToLinnworks { get; set; }
    public DatabaseFormStatus DatabaseFormStatus { get; set; }
    public bool IsReview { get; set; }
    public Guid? ReviewById { get; set; }
    public AdminUser ReviewBy { get; set; }
    public DateTime? ReviewTime { get; set; }

    public bool IsActive { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public DateTime? ExportTime { get; set; }
    public bool IsDelete { get; set; }
    public Guid? CompletedById { get; set; }
    public AdminUser CompletedBy { get; set; }
    public DateTime? CompletedTime { get; set; }
    public Guid? ExportedById { get; set; }
    public AdminUser ExportedBy { get; set; }

    public bool IsArchive { get; set; }
    public DateTime? ArchiveDate { get; set; }

    public List<DatabaseFormImages> DatabaseFormImages { get; set; }
    public bool IsAutoAssignedImages { get; set; }
    public string ConditionCommentIds { get; set; }
    public string DescriptionLabelIds { get; set; }
    public bool IsDescriptionLabelIdsAIData { get; set; }
    public string NotesIds { get; set; }
    public string Tag { get; set; }
    public string TagsIds { get; set; }
    public int? NoOfImaginaryImageSent { get; set; }
    public int? NoOfImaginaryImageGenerated { get; set; }
    public bool ImageReviewError { get; set; }
    public bool BrandReviewError { get; set; }
    public bool SizeReviewError { get; set; }
    public bool GenderReviewError { get; set; }
    public bool TypeReviewError { get; set; }
    public bool ModelReviewError { get; set; }
    public bool FabricTypeReviewError { get; set; }
    public bool OtherReviewError { get; set; }
        
    public bool IsMovedToCollectItems { get; set; }
        
    // Supplementary AI Data
    public string AiDescription { get; set; }
    public string AiCondition { get; set; }
    public string AiCountryOfManufacture { get; set; }
    public string AiWashingInstructions { get; set; }
    public string AiExactMaterialComposition { get; set; }
    public string AiDefects {get; set; }
    
    // AI Export Control Flags
    public bool IncludeAiDescriptionInExport { get; set; }
    public bool IncludeAiConditionInExport { get; set; }
    public bool IncludeAiCountryOfManufactureInExport { get; set; }
    public bool IncludeAiWashingInstructionsInExport { get; set; }
    public bool IncludeAiExactMaterialCompositionInExport { get; set; }
    public bool IncludeAiDefectsInExport { get; set; }
    
    // Used to check if the SKU is ready to list on Linnworks, and to track the readiness date
    public bool IsSkuReadyToList { get; set; }
    public DateTime? SkuReadyToListAtUtc { get; set; }
}

public enum DatabaseFormStatus
{
    NotStarted = 0,
    Completed = 1
}
