namespace Rishvi.Modules.Core.DTOs;

/// <summary>
/// Represents the Google Recaptch configuration details.
/// </summary>
public class GoogleRecaptchaDto
{
    public string secret { get; set; }
    public string response { get; set; }
    public string remoteip { get; set; }
}
