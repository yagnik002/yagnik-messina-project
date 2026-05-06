using System.ComponentModel.DataAnnotations;

namespace Rishvi.Modules.Core.Settings;

public class LinnworkAppCredentialSettings
{
    // Section
    public const string Key = "LinnworkAppCredential";

    // ApplicationId
    public const string ApplicationIdKey = "LinnworkAppCredential/ApplicationId";
    
    [Required]
    public string ApplicationId { get; set; }
    
    // ApplicationSecret
    public const string ApplicationSecretKey = "LinnworkAppCredential/ApplicationSecret";
    
    [Required]
    public string ApplicationSecret { get; set; }
    
    // Token
    public const string TokenKey = "LinnworkAppCredential/Token";
    
    [Required]
    public string Token { get; set; }
}
