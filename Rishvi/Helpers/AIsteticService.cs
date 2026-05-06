namespace Rishvi.Helpers;

/// <summary>
/// Service for interacting with the AIstetic API.
/// </summary>
public class AIsteticService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly TeamsWebhookService _teamsWebhookService;
    public AIsteticService(IHttpClientFactory httpClientFactory, TeamsWebhookService teamsWebhookService)
    {
        _httpClientFactory = httpClientFactory;
        _teamsWebhookService = teamsWebhookService;
    }

    /// <summary>
    /// Uploads an image to the AIstetic API.
    /// </summary>
    /// <param name="aIsteticUploadRequest"></param>
    /// <param name="userInternalTaggingApi"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public async Task<(AIsteticUploadResponse, string)> UploadImage(
        AIsteticUploadRequest aIsteticUploadRequest, bool userInternalTaggingApi)
    {
        string stringResponse = string.Empty;

        try
        {
            HttpClient client = _httpClientFactory
                .CreateClient(userInternalTaggingApi ? "InternalTaggingApiClient" : "AIsteticClient");

            var json = JsonConvert.SerializeObject(
                aIsteticUploadRequest,
                new JsonSerializerSettings
                {
                    ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver()
                }
            );

            string url = "garment-tagging/upload";
            var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

            var response = await client
                .PostAsync(url, content);

            if (response.IsSuccessStatusCode)
            {
                stringResponse = await response.Content
                   .ReadAsStringAsync();

                return (JsonConvert
                    .DeserializeObject<AIsteticUploadResponse>(stringResponse), stringResponse);
            }
            else
            {
                string errorMessage = $"API call failed with status code:{response.StatusCode}, reason: {response.ReasonPhrase}";
                await this._teamsWebhookService
                    .SendAisteticApiErrorAsync(aIsteticUploadRequest.Uuid, errorMessage, client.BaseAddress?.ToString(), url);
                return (null, stringResponse);
            }
        }
        catch (Exception ex)
        {
            return (null, stringResponse);
        }

    }

    /// <summary>
    /// Retrieves the status of an uploaded image using its ID on priority.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="userInternalTaggingApi"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public async Task<(AIsteticGetResponse, string)> PriorityQueue(string id, bool userInternalTaggingApi)
    {
        string stringResponse = string.Empty;
        try
        {
            HttpClient client = _httpClientFactory
            .CreateClient(userInternalTaggingApi ? "InternalTaggingApiClient" : "AIsteticClient");

            string url = "garment-tagging/priority?uuid=" + id;
            var response = await client
                .GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                stringResponse = await response.Content
                   .ReadAsStringAsync();

                return (JsonConvert
                    .DeserializeObject<AIsteticGetResponse>(stringResponse), stringResponse);
            }
            else
            {
                string errorMessage = $"API call failed with status code:{response.StatusCode}, reason: {response.ReasonPhrase}";
                await this._teamsWebhookService
                    .SendAisteticApiErrorAsync(id, errorMessage, client.BaseAddress?.ToString(), url);
                return (null, stringResponse);
            }
        }
        catch (Exception)
        {
            return (null, stringResponse);
        }

    }

    /// <summary>
    /// Retrieves the result of a previously uploaded image.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="userInternalTaggingApi"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public async Task<(AIsteticGetResponse, string)> Get(string id, bool userInternalTaggingApi)
    {
        string stringResponse = string.Empty;
        try
        {
            HttpClient client = _httpClientFactory
             .CreateClient(userInternalTaggingApi ? "InternalTaggingApiClient" : "AIsteticClient");

            string url = "garment-tagging/query?uuid=" + id;
            var response = await client
                .GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                stringResponse = await response.Content
                    .ReadAsStringAsync();

                return (JsonConvert
                    .DeserializeObject<AIsteticGetResponse>(stringResponse), stringResponse);
            }
            else
            {
                if (response.StatusCode != HttpStatusCode.BadRequest)
                {
                    string errorMessage = $"API call failed with status code:{response.StatusCode}, reason: {response.ReasonPhrase}";
                    await this._teamsWebhookService
                      .SendAisteticApiErrorAsync(id, errorMessage, client.BaseAddress?.ToString(), url);
                    return (null, stringResponse);

                }
                else
                {
                    return (null, stringResponse);
                }
            }
        }
        catch (Exception ex)
        {
            return (null, stringResponse);
        }
    }
}
