using System.ComponentModel.DataAnnotations;

namespace Rishvi.Modules.Core.Settings;

/// <summary>
/// Represents the Remove Background configuration details.
/// </summary>
public class RemoveBackgroundSettings
{
    // Section
    public const string Key = "RemoveBackground";
    
    // EndPointBaseAddress1
    public const string EndPointBaseAddress1Key = "RemoveBackground/EndPointBaseAddress1";
    
    [Required]
    public string EndPointBaseAddress1 { get; set; }
    
    // EndPointBaseAddress2
    public const string EndPointBaseAddress2Key = "RemoveBackground/EndPointBaseAddress2";
    
    [Required]
    public string EndPointBaseAddress2 { get; set; }

    // EndPointBaseAddress1
    public const string EnhanceImageAddressKey = "RemoveBackground/EnhanceImageAddressKey";

    [Required]
    public string EnhanceImageAddress { get; set; }

    // ImageryAdditionEndPointBaseAddress
    public const string ImageryAdditionEndPointBaseAddressKey = "RemoveBackground/ImageryAdditionEndPointBaseAddress";
    
    [Required]
    public string ImageryAdditionEndPointBaseAddress { get; set; }

    // EndPoint
    public const string EndPointKey = "RemoveBackground/EndPoint";
    
    [Required]
    public string EndPoint { get; set; }
    
    // ResizeEndpoint
    public const string ResizeEndpointKey = "RemoveBackground/ResizeEndpoint";
    
    [Required]
    public string ResizeEndpoint { get; set; }

    // CropEndpoint
    public const string CropEndpointKey = "RemoveBackground/CropEndpoint";
    
    [Required]
    public string CropEndpoint { get; set; }

    // ImageryAdditionEndpoint
    public const string ImageryAdditionEndpointKey = "RemoveBackground/ImageryAdditionEndpoint";
    
    [Required]
    public string ImageryAdditionEndpoint { get; set; }
    
    [Required]
    public int Width { get; set; }
    
    [Required]
    public int Height { get; set; }
    
    [Required]
    public string Extension { get; set; }
    
    [Required]
    public int Maxsize { get; set; }
}
