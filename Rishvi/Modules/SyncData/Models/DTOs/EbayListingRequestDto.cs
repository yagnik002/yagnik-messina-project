namespace Rishvi.Modules.SyncData.Models.DTOs;

public class EbayListingTemplateRequestDto
{
    public List<string> TemplateIds { get; set; }
}

public class EbayListingTemplateRequestRoot
{
    public EbayListingTemplateRequestDto parameters { get; set; }
}

public class EbayListingRequestRoot
{
    public EbayListingRequestDto parameters { get; set; }
}

public class EbayListingRequestDto
{
    public int PageNumber { get; set; }
    public int EntriesPerPage { get; set; }
    public string ConfigId { get; set; }
    public string TemplatesType { get; set; }
    public string Source { get; set; }
    public string SubSource { get; set; }
}
