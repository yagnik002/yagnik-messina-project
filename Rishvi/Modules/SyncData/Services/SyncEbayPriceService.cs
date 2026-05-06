using Hangfire.Server;
using RestSharp;
using Rishvi.Modules.PricingDiscounters.Models.DTOs;
using Rishvi.Modules.SyncData.Models;
using Rishvi.Modules.Core.Data;
using Rishvi.Modules.Core.Settings;
using System.Text;
using Newtonsoft.Json.Linq;

namespace Rishvi.Modules.SyncData.Services;

public class SyncEbayPriceService : ISyncEbayPriceService
{
    private readonly IRepository<EbayPriceUpdate> _ebayPriceUpdateRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly EbayApiSettings _ebayApiSettings;

    public SyncEbayPriceService(
        IRepository<EbayPriceUpdate> ebayPriceUpdateRepository, 
        IUnitOfWork unitOfWork,
        IOptions<EbayApiSettings> ebayApiSettings)
    {
        _ebayPriceUpdateRepository = ebayPriceUpdateRepository;
        _unitOfWork = unitOfWork;
        _ebayApiSettings = ebayApiSettings.Value;
    }

    public async Task SyncEbayPrice(List<EbayFile> eBayPriceUpdates, PerformContext performContext)
    {
        string token = await GenerateToken(performContext);
        const int batchSize = 100;
        const int delayMs = 1000; // 1 second delay
        
        int totalRecords = eBayPriceUpdates.Count;
        int processedRecords = 0;
        
        performContext?.WriteLine($"Starting eBay price sync for {totalRecords} records in batches of {batchSize}");
        
        for (int i = 0; i < totalRecords; i += batchSize)
        {
            var batch = eBayPriceUpdates.Skip(i).Take(batchSize).ToList();
            int batchNumber = (i / batchSize) + 1;
            int totalBatches = (int)Math.Ceiling((double)totalRecords / batchSize);
            
            performContext?.WriteLine($"Processing batch {batchNumber}/{totalBatches} with {batch.Count} records");
            
            try
            {
                await ProcessBatch(batch, token, performContext);
                processedRecords += batch.Count;
                
                performContext?.WriteLine($"Successfully processed batch {batchNumber}. Total processed: {processedRecords}/{totalRecords}");
                
                // Add delay between batches (except for the last batch)
                if (i + batchSize < totalRecords)
                {
                    performContext?.WriteLine($"Waiting {delayMs}ms before next batch...");
                    await Task.Delay(delayMs);
                }
            }
            catch (Exception ex)
            {
                performContext?.WriteLine($"Error processing batch {batchNumber}: {ex.Message}");
                throw; // Re-throw to stop processing if a batch fails
            }
        }
        
        performContext?.WriteLine($"eBay price sync completed. Total records processed: {processedRecords}");
    }
    
    private async Task ProcessBatch(List<EbayFile> batch, string token, PerformContext performContext)
    {
        StringBuilder xmlQuery = new StringBuilder();
        xmlQuery.AppendJoin("\n", new string[] {
                        "<?xml version=\"1.0\" encoding=\"utf-8\"?>",
                                "<ReviseInventoryStatusRequest xmlns=\"urn:ebay:apis:eBLBaseComponents\">",
            "<RequesterCredentials>",
                                "<eBayAuthToken>"+token+"</eBayAuthToken>",
                                "</RequesterCredentials>",
                                "<ErrorLanguage>en_US</ErrorLanguage>",
                                "<WarningLevel>Low</WarningLevel>"
                });
        
        for (var i = 0; i < batch.Count; i++)
        {
            xmlQuery.AppendJoin("\n", new string[] {
                                "<InventoryStatus>",
                                "<ItemID>"+ batch[i].ItemId +"</ItemID>",
                                "<StartPrice currencyID=\""+ "GBP"+"\">"+batch[i].BestOfferAutoAcceptPrice+"</StartPrice>",
                                "</InventoryStatus>"
                            });
        }
        
        xmlQuery.AppendJoin("\n", new string[] {
                                "</ReviseInventoryStatusRequest>"
                                });
        
        var ProductResp = await HttpPostXMLAsync(xmlQuery.ToString(), _ebayApiSettings.ApiUrl,
                    new Dictionary<string, string>() {
                                {"X-EBAY-API-SITEID","2" },
                                {"X-EBAY-API-COMPATIBILITY-LEVEL", "1227" },
                                {"X-EBAY-API-CALL-NAME","ReviseInventoryStatus"}
                       }, true);
                       
        performContext?.WriteLine($"Batch API call completed. Response length: {ProductResp?.Length ?? 0} characters");
        
        // Insert batch records into database
        await InsertBatchToDatabase(batch, performContext);
    }
    
    private async Task InsertBatchToDatabase(List<EbayFile> batch, PerformContext performContext)
    {
        try
        {
            var ebayPriceUpdates = batch.Select(item => new EbayPriceUpdate
            {
                EbayItemId = item.ItemId,
                Price = item.BestOfferAutoAcceptPrice.ToString(),
                CreatedAt = DateTime.Now
            }).ToList();
            
            foreach (var update in ebayPriceUpdates)
            {
                await _ebayPriceUpdateRepository.AddAsync(update);
            }
            
            await _unitOfWork.CommitAsync();
            
            performContext?.WriteLine($"Successfully inserted {ebayPriceUpdates.Count} records to database");
        }
        catch (Exception ex)
        {
            performContext?.WriteLine($"Error inserting batch to database: {ex.Message}");
            throw; // Re-throw to stop processing if database insertion fails
        }
    }

    private async Task<string> HttpPostXMLAsync(string XMLData, string URL, Dictionary<string, string> Header, bool DeleteFile = false)
    {
        //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
        HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(URL);
        webRequest.Method = "POST";
        webRequest.ContentType = "text/xml";
        string apiCallNAme = "";
        foreach (var keyVal in Header)
        {
            if (keyVal.Key == ("X-EBAY-API-CALL-NAME"))
            {
                apiCallNAme = keyVal.Value;
            }
            webRequest.Headers.Add(keyVal.Key, keyVal.Value);
        }
        using (new MemoryStream())
        {
            using (var streamWriter = new StreamWriter(webRequest.GetRequestStream()))
            {
                streamWriter.Write(XMLData);
                streamWriter.Close();
            }
        }
        using (HttpWebResponse webResponse = (HttpWebResponse)(await webRequest.GetResponseAsync()))
        {
            using (StreamReader sr = new StreamReader(webResponse.GetResponseStream()))
            {
                string EbayResponse = await sr.ReadToEndAsync();

                return EbayResponse;
            }
        }
    }

    private async Task<string> GenerateToken(PerformContext context)
    {
        string tokenUrl = _ebayApiSettings.TokenUrl;
        string clientId = _ebayApiSettings.ClientId;
        string clientSecret = _ebayApiSettings.ClientSecret;

        var request = new RestRequest(tokenUrl, Method.Post);
        request.AddParameter("grant_type", "client_credentials");
        request.AddParameter("scope", "https://api.ebay.com/oauth/api_scope https://api.ebay.com/oauth/api_scope/sell.inventory");

        // Add Basic Auth header
        var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{clientId}:{clientSecret}"));
        request.AddHeader("Authorization", $"Basic {credentials}");
        request.AddHeader("Content-Type", "application/x-www-form-urlencoded");

        RestClient client = new();
        var response = await client.ExecuteAsync(request);
        if (!response.IsSuccessful)
        {
            context?.WriteLine("Failed to get eBay access token. Status: {StatusCode}, Content: {Content}",
                response.StatusCode, response.Content);
            throw new Exception($"Failed to get eBay access token: {response.StatusCode} - {response.Content}");
        }

        var tokenResponse = JObject.Parse(response.Content);
        return tokenResponse["access_token"]?.ToString();
    }
}
