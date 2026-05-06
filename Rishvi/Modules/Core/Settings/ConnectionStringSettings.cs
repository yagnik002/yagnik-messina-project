using System.ComponentModel.DataAnnotations;

namespace Rishvi.Modules.Core.Settings;

/// <summary>
/// Represents the Connection strings.
/// </summary>
public class ConnectionStringSettings
{
    // Section
    public const string Key = "ConnectionStrings";
    
    // Connection
    public const string ConnectionKey = "ConnectionStrings/Connection";
    
    [Required]
    public string Connection { get; set; }

    // EbayDataConnection
    public const string EbayDataConnectionKey = "ConnectionStrings/EbayDataConnection";
    
    [Required]
    public string EbayDataConnection { get; set; }
}
