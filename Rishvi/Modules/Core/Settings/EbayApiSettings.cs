using System.ComponentModel.DataAnnotations;

namespace Rishvi.Modules.Core.Settings;

/// <summary>
/// Represents the eBay API configuration details.
/// </summary>
public class EbayApiSettings
{
    // Section
    public const string Key = "EbayApi";
    
    // TokenUrl
    public const string TokenUrlKey = "EbayApi/TokenUrl";
    
    [Required]
    public string TokenUrl { get; set; }
    
    // ApiUrl
    public const string ApiUrlKey = "EbayApi/ApiUrl";
    
    [Required]
    public string ApiUrl { get; set; }
    
    // ClientId
    public const string ClientIdKey = "EbayApi/ClientId";
    
    [Required]
    public string ClientId { get; set; }
    
    // ClientSecret
    public const string ClientSecretKey = "EbayApi/ClientSecret";
    
    [Required]
    public string ClientSecret { get; set; }
} 