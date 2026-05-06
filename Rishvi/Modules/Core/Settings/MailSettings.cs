using System.ComponentModel.DataAnnotations;

namespace Rishvi.Modules.Core.Settings;

public class MailSettings
{
    // Section
    public const string Key = "MailSetting";
    
    // Enabled
    [Required]
    public bool Enabled { get; set; }

    // FromName
    public const string FormNameKey = "MailSetting/FromName";
    
    [Required]
    public string FromName { get; set; }
    
    // FromEmail
    public const string FormEmailKey = "MailSetting/FromEmail";
    
    [Required]
    public string FromEmail { get; set; }

    // ContactEmail
    public const string ContactEmailKey = "MailSetting/ContactEmail";
    
    [Required]
    public string ContactEmail { get; set; }
    
    // Host
    public const string HostKey = "MailSetting/Host";
    
    [Required]
    public string Host { get; set; }
    
    // Port
    [Required]
    public int Port { get; set; }
    
    // EnableSSL
    [Required]
    public bool EnableSsl { get; set; }
    
    // IsAuthentication
    [Required]
    public bool IsAuthentication { get; set; }
    
    // Username
    public const string UsernameKey = "MailSetting/Username";
    
    [Required]
    public string Username { get; set; }
    
    // Password
    public const string PasswordKey = "MailSetting/Password";
    
    [Required]
    public string Password { get; set; }
}
