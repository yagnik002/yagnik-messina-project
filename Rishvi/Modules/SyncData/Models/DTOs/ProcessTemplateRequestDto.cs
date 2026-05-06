namespace Rishvi.Modules.SyncData.Models.DTOs;

public class RequestTemmpleteProcess
{
    public string ChannelType { get; set; }
    public string ChannelName { get; set; }
    public List<TemplateRequest> TemplateRequests { get; set; }
}

public class ProcessTemplateRequestDto
{
    public RequestTemmpleteProcess request { get; set; }
}

public class TemplateRequest
{
    public int TemplateId { get; set; }
    public string Action { get; set; }
}
