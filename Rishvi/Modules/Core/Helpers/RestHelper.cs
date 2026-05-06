using RestSharp;

namespace Rishvi.Modules.Core.Helpers;

/// <summary>
/// This class is used to provide helper methods for rest.
/// </summary>
public static class RestHelper
{

    /// <summary>
    /// Sends the specified base URL.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="baseUrl"></param>
    /// <param name="url"></param>
    /// <param name="filterJson"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static T SendSerialize<T>(
        string baseUrl,
        string url,
        string filterJson,
        string token)
    {
        var client = new RestClient(baseUrl + url);

        RestRequest request = new RestRequest();

        request.Method = Method.Post;
        request.AddHeader("Authorization", token);
        request.AddHeader("Content-Type", "application/json");
        request.AddParameter("application/json", filterJson, ParameterType.RequestBody);

        RestResponse response = client.Execute(request);
        return JsonConvert.DeserializeObject<T>(response.Content);
    }

    /// <summary>
    /// Sends the specified filter json.
    /// </summary>
    /// <param name="filterJson"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static RestResponse Send(
        string filterJson,
        string token)
    {
        var client = new RestClient("https://eu-ext.linnworks.net//api/Dashboards/ExecuteCustomScriptQuery");

        RestRequest request = new RestRequest();
        request.Method = Method.Post;
        request.AddHeader("Authorization", token);
        request.AddHeader("Content-Type", "application/json");
        request.AddParameter("application/json", filterJson, ParameterType.RequestBody);

        RestResponse response = client.Execute(request);
        return response;
    }

    /// <summary>
    /// Sends the shopify listing.
    /// </summary>
    /// <param name="url"></param>
    /// <param name="filterJson"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static RestResponse SendShopifylisting(
        string url,
        string filterJson,
        string token)
    {
        var client = new RestClient(url);

        RestRequest request = new RestRequest();
        request.Method = Method.Post;
        request.AddHeader("Authorization", token);
        request.AddHeader("Content-Type", "application/json");
        request.AddParameter("application/json", filterJson, ParameterType.RequestBody);

        RestResponse response = client.Execute(request);
        return response;
    }

    /// <summary>
    /// Sends the with URL.
    /// </summary>
    /// <param name="baseUrl"></param>
    /// <param name="url"></param>
    /// <param name="filterJson"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static RestResponse SendWithURL(
        string baseUrl,
        string url,
        string filterJson,
        string token)
    {
        var client = new RestClient(baseUrl + url);

        RestRequest request = new RestRequest();
        request.Method = Method.Post;
        request.AddHeader("Authorization", token);
        request.AddHeader("Content-Type", "application/json");
        request.AddParameter("application/json", filterJson, ParameterType.RequestBody);

        RestResponse response = client.Execute(request);
        return response;
    }

    /// <summary>
    /// Sends the with URL get.
    /// </summary>
    /// <param name="baseUrl"></param>
    /// <param name="url"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static RestResponse SendWithURLGet(string baseUrl, string url, string token)
    {
        var client = new RestClient(baseUrl + url);

        RestRequest request = new RestRequest();
        request.Method = Method.Get;
        request.AddHeader("Authorization", token);
        request.AddHeader("Content-Type", "application/json");

        RestResponse response = client.Execute(request);
        return response;
    }
}

/// <summary>
/// Rest response content.
/// </summary>
public class RestResponseContent
{
    public string Code { get; set; }
    public string Message { get; set; }
}
