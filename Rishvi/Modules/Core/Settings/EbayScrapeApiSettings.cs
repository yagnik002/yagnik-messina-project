using System.ComponentModel.DataAnnotations;

namespace Rishvi.Modules.Core.Settings;

public class EbayScrapeApiSettings
{
    public const string Key = "EbayScrapeAPIUrl";
    
    [Required]
    public string EbayScrapeApiUrl { get; set; }
}
