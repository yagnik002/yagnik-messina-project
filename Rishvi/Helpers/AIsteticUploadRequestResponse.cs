namespace Rishvi.Helpers;

public class AIsteticUploadRequest
{
    public string Uuid { get; set; }

    [JsonProperty("image_url")]
    public List<string> ImageUrl { get; set; }

    public AttributeDetails Attribute { get; set; }

    public AIsteticUploadRequest()
    {
        Attribute = new AttributeDetails();
    }
}

public class AttributeDetails
{
    public string Brand { get; set; }
    public string Category { get; set; }
    public string Gender { get; set; }
    public string Material { get; set; }
    public string Studio { get; set; }
}

public class AIsteticUploadResponse
{
    public bool Status { get; set; }
    public object Data { get; set; }
    public string Message { get; set; }

    public AIsteticUploadResponse()
    {
        Data = new object();
    }
}
