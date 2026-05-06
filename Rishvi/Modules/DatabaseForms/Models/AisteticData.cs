namespace Rishvi.Modules.DatabaseForms.Models;

public class AisteticData
{
    public Guid Id { get; set; }

    public Guid DatabaseFormId { get; set; }

    public DatabaseForm DatabaseForm { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool IsSuccess { get; set; }

    public string Message { get; set; }

    public string AisteticId { get; set; }

    public string AnnotatedImg { get; set; }

    public string Accents { get; set; }
    public string AccentsConfidence { get; set; }

    public string Brand { get; set; }
    public string BrandConfidence { get; set; }

    public string Category { get; set; }
    public string CategoryConfidence { get; set; }

    public string Closure { get; set; }
    public string ClosureConfidence { get; set; }
    public string ClosureAlternatives { get; set; }

    public string Colour { get; set; }
    public string ColourConfidence { get; set; }
    public string ColourAlternatives { get; set; }

    public string EbayCategory { get; set; }
    public string EbayCategoryConfidence { get; set; }

    public string FabricType { get; set; }
    public string FabricTypeConfidence { get; set; }
    public string FabricTypeAlternatives { get; set; }

    public string Features { get; set; }
    public string FeaturesConfidence { get; set; }

    public string Fit { get; set; }
    public string FitConfidence { get; set; }
    public string FitAlternatives { get; set; }

    public string Gender { get; set; }
    public string GenderConfidence { get; set; }

    public string ItemType { get; set; }
    public string ItemTypeConfidence { get; set; }
    public string ItemTypeAlternatives { get; set; }

    public string Material { get; set; }
    public string MaterialConfidence { get; set; }

    public string Model { get; set; }
    public string ModelConfidence { get; set; }

    public string Neckline { get; set; }
    public string NecklineConfidence { get; set; }

    public string Pattern { get; set; }
    public string PatternConfidence { get; set; }

    public string SleeveLength { get; set; }
    public string SleeveLengthConfidence { get; set; }
        
    public string ShoeShaftStyle { get; set; }
    public string ShoeShaftStyleConfidence { get; set; }
        
    public string ToeShape { get; set; }
    public string ToeShapeConfidence { get; set; }

    public string Style { get; set; }
    public string StyleConfidence { get; set; }

    public string Measurements { get; set; }
    public string Description { get; set; }
        
    public string WashingInstructions { get; set; }
    public string CountryOfManufacture { get; set; }
    public string Condition { get; set; }
    public string ExactMaterialComposition { get; set; }
        
    public string FabricFitType { get; set; }
        
    public string FabricFitAlternatives { get; set; }
        
    public string FabricFitConfidence { get; set; }
        
    public string Accent { get; set; }
        
    public string Defects { get; set; }
        
    public string FeatureType { get; set; }
        
    public string FeatureTypeAlternatives { get; set; }
        
    public string FeatureTypeConfidence { get; set; }
        
    public string LabelSize { get; set; }

    public string ListingTitle { get; set; }
        
    public string RecommendPrice { get; set; }
        
    public int RetryCount { get; set; }
    public bool Complete { get; set; }

    public string Request { get; set; }

    public string Response { get; set; }

    public string ProcessedResponse { get; set; }

    public string PriortyQueue { get; set; }
}
