using System.ComponentModel.DataAnnotations;

namespace Rishvi.Modules.Core.Settings;

public class ElasticsearchSettings
{
    public const string Key = "ElasticsearchSettings";

    // Url
    public const string UriKey = "ElasticsearchSettings/Uri";
    
    [Required]
    public string Uri { get; set; }
    
    // Url
    public const string ApplicationNameKey = "ElasticsearchSettings/ApplicationName";
    
    [Required]
    public string ApplicationName { get; set; }
}
