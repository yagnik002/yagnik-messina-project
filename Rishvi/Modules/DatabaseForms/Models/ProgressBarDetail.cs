namespace Rishvi.Modules.DatabaseForms.Models;

public class ProgressBarDetail
{
    public Guid Id { get; set; }

    public string FolderName { get; set; }
    public int CompletedPercentage { get; set; }
    public double CompletedCount { get; set; }
    public int TotalCount { get; set; }
}
