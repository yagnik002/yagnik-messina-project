namespace Rishvi.Modules.Core.DTOs;

/// <summary>
/// Represents the response from a stored procedure execution.
/// </summary>
public class SPResponseDto
{
    public int? ErrorNumber { get; set; }
    public int? ErrorSeverity { get; set; }
    public int? ErrorState { get; set; }
    public string ErrorProcedure { get; set; }
    public int? ErrorLine { get; set; }
    public string ErrorMessage { get; set; }
}
