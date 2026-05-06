using System.ComponentModel.DataAnnotations;

namespace Rishvi.Modules.Core.Settings;

/// <summary>
/// Represents the FTP configuration details.
/// </summary>
public class FtpSettings
{
    // Section
    public const string Key = "FtpSetting";

    // FtpUser
    public const string FtpUserKey = "FtpSetting/FtpUser";
    
    [Required]
    public string FtpUser { get; set; }
    
    // FtpPassword
    public const string FtpPasswordKey = "FtpSetting/FtpPassword";
    
    [Required]
    public string FtpPassword { get; set; }
    
    // FtpServer
    public const string FtpServerKey = "FtpSetting/FtpServer";
    
    [Required]
    public string FtpServer { get; set; }
    
    // FtpSSL
    [Required]
    public bool FtpSsl { get; set; }
    
    // FtpPort
    [Required]
    public int FtpPort { get; set; }
}
