namespace Rishvi.Modules.PricingDiscounters.Models.DTOs;

public class PricingDiscounterDownloadFilesDto
{
    public List<FileInformation> LinnworkFiles { get; set; }
    public List<FileInformation> EbayFiles { get; set; }
}
public class FileInformation
{
    public string FileName { get; set; }
    public string FilePath { get; set; }
    public string DownloadLink { get; set; }
}
