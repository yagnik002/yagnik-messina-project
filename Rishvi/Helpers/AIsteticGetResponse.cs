using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rishvi.Helpers;

public class EmptyStringToListConverter : JsonConverter<List<string>>
{
    public override List<string> ReadJson(JsonReader reader, Type objectType, List<string> existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Null || reader.TokenType == JsonToken.String)
        {
            var value = reader.Value?.ToString();
            if (string.IsNullOrEmpty(value))
            {
                return null;
            }
            return new List<string> { value };
        }
        
        if (reader.TokenType == JsonToken.StartArray)
        {
            var array = JArray.Load(reader);
            return array.Select(x => x.ToString()).ToList();
        }

        return null;
    }

    public override void WriteJson(JsonWriter writer, List<string> value, JsonSerializer serializer)
    {
        if (value == null || value.Count == 0)
        {
            writer.WriteNull();
            return;
        }

        writer.WriteStartArray();
        foreach (var item in value)
        {
            writer.WriteValue(item);
        }
        writer.WriteEndArray();
    }
}

public class AIsteticGetResponse
{
    public bool Status { get; set; }
    public DataDetails Data { get; set; }
    public string Message { get; set; }
    
    public AIsteticGetResponse()
    {
    }
}

public class DataDetails
{
    public string Uuid { get; set; }
        
    [JsonProperty("annotated_img")]
    public string AnnotatedImg { get; set; }
    
    public TagDetails Tag { get; set; }
    public JObject Measurements { get; set; }
    public string Description { get; set; }
    public string Status { get; set; }
}

public class TagDetails
{
    [JsonConverter(typeof(EmptyStringToListConverter))]
    public List<string> Accents { get; set; }
    
    [JsonProperty("accent confidence")]
    public string AccentsConfidence { get; set; }
        
    public string Brand { get; set; }
    
    [JsonProperty("brand confidence")]
    public string BrandConfidence { get; set; }
        
    public string Category { get; set; }
    
    [JsonProperty("category confidence")]
    public string CategoryConfidence { get; set; }
        
    public string Closure { get; set; }
    
    [JsonProperty("closure confidence")]
    public string ClosureConfidence { get; set; }
    
    [JsonProperty("closure alternatives")]
    [JsonConverter(typeof(EmptyStringToListConverter))]
    public List<string> ClosureAlternatives { get; set; }
        
    public string Colour { get; set; }
    
    [JsonProperty("colour confidence")]
    public string ColourConfidence { get; set; }
    
    [JsonProperty("colour alternatives")]
    [JsonConverter(typeof(EmptyStringToListConverter))]
    public List<string> ColourAlternatives { get; set; }

    [JsonProperty("ebay Category")]
    public string EbayCategory { get; set; }
    
    [JsonProperty("ebay Category confidence")]
    public string EbayCategoryConfidence { get; set; }

    [JsonProperty("fabric Type")]
    public string FabricType { get; set; }
    
    [JsonProperty("fabric Type confidence")]
    public string FabricTypeConfidence { get; set; }
    
    [JsonProperty("fabric Type alternatives")]
    [JsonConverter(typeof(EmptyStringToListConverter))]
    public List<string> FabricTypeAlternatives { get; set; }
        
    [JsonConverter(typeof(EmptyStringToListConverter))]
    public List<string> Features { get; set; }
    
    [JsonProperty("Feature confidence")]
    public string FeaturesConfidence { get; set; }
        
    public string Fit { get; set; }
    
    [JsonProperty("fit confidence")]
    public string FitConfidence { get; set; }
    
    [JsonProperty("fit alternatives")]
    [JsonConverter(typeof(EmptyStringToListConverter))]
    public List<string> FitAlternatives { get; set; }
        
    public string Gender { get; set; }
    
    [JsonProperty("Gender confidence")]
    public string GenderConfidence { get; set; }

    [JsonProperty("item Type")]
    public string ItemType { get; set; }
    
    [JsonProperty("item Type confidence")]
    public string ItemTypeConfidence { get; set; }
    
    [JsonProperty("item Type alternatives")]
    [JsonConverter(typeof(EmptyStringToListConverter))]
    public List<string> ItemTypeAlternatives { get; set; }
        
    public string Material { get; set; }
    
    [JsonProperty("Material confidence")]
    public string MaterialConfidence { get; set; }

    public string Model { get; set; }
    
    [JsonProperty("Model confidence")]
    public string ModelConfidence { get; set; }

    public string Neckline { get; set; }
    
    [JsonProperty("Neckline confidence")]
    public string NecklineConfidence { get; set; }

    public string Pattern { get; set; }
    
    [JsonProperty("Pattern confidence")]
    public string PatternConfidence { get; set; }

    [JsonProperty("sleeve Length")]
    public string SleeveLength { get; set; }
    
    [JsonProperty("sleeve Length confidence")]
    public string SleeveLengthConfidence { get; set; }
        
    [JsonProperty("shoe shaft style")]
    public string ShoeShaftStyle { get; set; }
    
    [JsonProperty("shoe shaft style confidence")]
    public string ShoeShaftStyleConfidence { get; set; }
        
    [JsonProperty("toe shape")]
    public string ToeShape { get; set; }
    
    [JsonProperty("toe shape confidence")]
    public string ToeShapeConfidence { get; set; }

    public string Style { get; set; }
    
    [JsonProperty("Style confidence")]
    public string StyleConfidence { get; set; }
        
    [JsonProperty("washing Instructions")]
    public string WashingInstructions { get; set; }
    
    [JsonProperty("exact Material Composition")]
    public string ExactMaterialComposition { get; set; }
        
    [JsonProperty("country")]
    public string CountryOfManufacture { get; set; }
        
    [JsonProperty("condition")]
    public string Condition { get; set; }
        
    [JsonProperty("fabric Fit")]
    public string FabricFitType { get; set; }
        
    [JsonProperty("fabric Fit alternatives")]
    [JsonConverter(typeof(EmptyStringToListConverter))]
    public List<string> FabricFitAlternatives { get; set; }
        
    [JsonProperty("fabric Fit confidence")]
    public string FabricFitConfidence { get; set; }
        
    [JsonProperty("accent")]
    public string Accent { get; set; }
        
    [JsonProperty("defects")]
    public JArray Defects { get; set; }
        
    [JsonProperty("feature Type")]
    public string FeatureType { get; set; }
        
    [JsonProperty("feature Type alternatives")]
    [JsonConverter(typeof(EmptyStringToListConverter))]
    public List<string> FeatureTypeAlternatives { get; set; }
        
    [JsonProperty("feature Type confidence")]
    public string FeatureTypeConfidence { get; set; }
        
    [JsonProperty("label Size")]
    public string LabelSize { get; set; }

    [JsonProperty("listing Title")]
    public string ListingTitle { get; set; }
        
    [JsonProperty("recommend Price")]
    public string RecommendPrice { get; set; }
    
    public string Description { get; set; }

    public TagDetails()
    {
        Accents = new List<string>();
        Features = new List<string>();
    }
}
