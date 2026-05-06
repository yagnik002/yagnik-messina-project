using System.ComponentModel.DataAnnotations;

namespace Rishvi.Modules.Core.Settings;

/// <summary>
/// Represents the Aistetic configuration details.
/// </summary>
public class AisteticSettings
{
    // Section
    public const string Key = "AIstetic";
    
    // Url
    public const string UrlKey = "AIstetic/Url";
    
    [Required]
    public string Url { get; set; }
    
    // Domain
    public const string DomainKey = "AIstetic/Domain";
    
    [Required]
    public string Domain { get; set; }
    
    // ApiKey
    public const string ApiKeyKey = "AIstetic/ApiKey";
    
    [Required]
    public string ApiKey { get; set; }

    public const string InternalTaggingApiUrlKey  = "AIstetic/InternalTaggingApiUrlKey";

    [Required]
    public string InternalTaggingApiUrl { get; set; }
}
