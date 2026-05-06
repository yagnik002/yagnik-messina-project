using System.ComponentModel.DataAnnotations;

namespace Rishvi.Modules.Core.Settings;

public class ShopifySettings
{
    // Section
    public const string Key = "Shopify";

    public const string DomainKey = "Shopify/Domain";

    [Required]
    public string Domain { get; set; }

    public const string AdminTokenKey = "Shopify/AdminToken";
    [Required]
    public string AdminToken { get; set; }
}
