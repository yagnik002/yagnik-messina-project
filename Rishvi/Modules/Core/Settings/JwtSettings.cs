using System.ComponentModel.DataAnnotations;

namespace Rishvi.Modules.Core.Settings;

public class JwtSettings
{
    // Section
    public const string Key = "JwtSetting";
    
    // SecretKey
    public const string SecretKeyKey = "JwtSetting/SecretKey";
    
    [Required]
    public string SecretKey { get; set; }
    
    // TokenLifeTime
    [Required]
    public TimeSpan TokenLifeTime { get; set; }
    
    // Issuer
    public const string IssuerKey = "JwtSetting/Issuer";
    
    [Required]
    public string Issuer { get; set; }
}
