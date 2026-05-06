namespace Rishvi.Modules.Core.DTOs;

/// <summary>
/// Represents the DTO for Linnwork authentication filter.
/// </summary>
public class LinnworkAuthFilterDto
{
    public string ApplicationId { get; set; }
    public string ApplicationSecret { get; set; }
    public string Token { get; set; }
}
