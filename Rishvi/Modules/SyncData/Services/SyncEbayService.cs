using CsvHelper;
using Hangfire.Server;

using LinnworksAPI;

using LinnworksMacroHelpers;

using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;

using RestSharp;

using Rishvi.Modules.Core.Authorization;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.DatabaseForms.CacheManagers;
using Rishvi.Modules.ErrorLogs.Models;
using Rishvi.Modules.ErrorLogs.Services;
using Rishvi.Modules.ExcludeChannelConfigurations.Models;
using Rishvi.Modules.StudioForms.Models;
using Rishvi.Modules.SyncData.Models;
using Rishvi.Modules.SyncData.Models.DTOs;
using System.Globalization;

using Rishvi.Modules.GeneralSetting.Models;

namespace Rishvi.Modules.SyncData.Services;

/// <summary>
/// Service responsible for managing sync ebay.
/// </summary>
public class SyncEbayService : ISyncEbayService
{
    private readonly IRepository<StudioForms.Models.EbayListing> _ebayListingRepository;
    private readonly IRepository<EbayTemplates> _ebayTemplateRepository;
    private readonly IRepository<ArchivedProducts> _archiveProductRepository;
    private readonly IRepository<ExcludeChannelConfig> _excludeChannelConfigRepository;
    private readonly IRepository<GeneralSettings> _generalSettingsRepository;

    private readonly LinnworkAppCredentialSettings _linnworkAppCredentialSettings;
    public readonly ISystemLogService _systemLogService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly SqlContext _sqlContext;
    private readonly IMemoryCache _memoryCache;
    private readonly ConnectionStringSettings _connectionStringSettings;


    public SyncEbayService(
        IRepository<EbayListing> ebayListingRepository,
        IOptions<LinnworkAppCredentialSettings> linnworkAppCredentialSettings,
        ISystemLogService systemLogService,
        IUnitOfWork unitOfWork,
        SqlContext sqlContext,
        IMemoryCache memoryCache,
        IRepository<EbayTemplates> ebayTemplateRepository,
        IRepository<ArchivedProducts> archiveProductRepository,
        IOptions<ConnectionStringSettings> connectionStrings,
        IRepository<ExcludeChannelConfig> excludeChannelConfigRepository,
        IRepository<GeneralSettings> generalSettingsRepository)
    {
        _ebayListingRepository = ebayListingRepository;
        _linnworkAppCredentialSettings = linnworkAppCredentialSettings.Value;
        _systemLogService = systemLogService;
        _unitOfWork = unitOfWork;
        _sqlContext = sqlContext;
        _memoryCache = memoryCache;
        _ebayTemplateRepository = ebayTemplateRepository;
        _archiveProductRepository = archiveProductRepository;
        _connectionStringSettings = connectionStrings.Value;
        _excludeChannelConfigRepository = excludeChannelConfigRepository;
        _generalSettingsRepository = generalSettingsRepository;
    }

    /// <summary>
    /// Sync Ebay end listing and reListing
    /// </summary>
    /// <returns></returns>
    public async Task<Result> EbayEndListingAndReListing()
    {
        try
        {
            var systemErrorLog = new SystemLog()
            {
                ModuleName = "EbayEndListingAndReListing Start",
                RequestHeader = "",
                RequestJson = "",
                ResponseJson = "",
                Status = "Success",
                IsError = false
            };

            _systemLogService.Create(systemErrorLog);

            string token = string.Empty;
            string requestBody = string.Empty;
            int entriesPerPage = 1000;

            LinnworksMacroBaseStatic
                .AuthorizeByApplication(
                    Guid.Parse(_linnworkAppCredentialSettings.Token),
                    Guid.Parse(_linnworkAppCredentialSettings.ApplicationId),
                    Guid.Parse(_linnworkAppCredentialSettings.ApplicationSecret));

            token = LinnworksMacroBaseStatic.authorized.Token.ToString();
            RestResponse response = new RestResponse();

            string[] allData = _ebayListingRepository
                .AsNoTracking()
                .Where(x => !x.IsEnd && !x.IsList).Select(x => x.EbaySQ)
                .ToArray();

            int totalPageToProcess = 1;
            int completedRecord = 0;
            EbayListingResponseDtoRoot ebayListingResponseDtoRoot;

            for (int i = 0; i < totalPageToProcess; i++)
            {
                ebayListingResponseDtoRoot = GeteBayTemplates(i + 1, entriesPerPage, token, ref requestBody, ref response);

                if (totalPageToProcess == i + 1 && ebayListingResponseDtoRoot.TotalItems > entriesPerPage)
                {
                    totalPageToProcess = ebayListingResponseDtoRoot.TotalItems / entriesPerPage;
                }

                ebayListingResponseDtoRoot.Items = ebayListingResponseDtoRoot
                    .Items
                    .Where(x => allData.Contains(x.SKU))
                    .ToList();

                if (ebayListingResponseDtoRoot.Items.Count != 0)
                {
                    int listingPages = (int)Math.Ceiling((double)ebayListingResponseDtoRoot.Items.Count / 10);

                    for (int j = 1; j <= listingPages; j++)
                    {
                        var skip = j == 1 ? 0 : ((j - 1) * 10);
                        var processEbayListingData = ebayListingResponseDtoRoot.Items.Skip(skip).Take(10).ToList();

                        Thread.Sleep(2000);
                        bool isEnding = await EbayListingResponse(processEbayListingData, "ENDING", token);

                        Thread.Sleep(2000);
                        bool isRelist = await EbayListingResponse(processEbayListingData, "CREATING", token);

                        if (isEnding && isRelist)
                            UpdateSQU(isEnding, isRelist, processEbayListingData);
                        else if (isEnding)
                            UpdateSQU(isEnding, false, processEbayListingData);
                        else if (isRelist)
                            UpdateSQU(false, isRelist, processEbayListingData);

                        completedRecord = completedRecord + processEbayListingData.Count;
                        if (completedRecord >= 500)
                        {
                            totalPageToProcess = 0;
                            break;
                        }

                    }
                }
            }

        }
        catch (Exception ex)
        {
            var systemErrorLog = new SystemLog()
            {
                ModuleName = "EbayEndListingAndReListing",
                RequestHeader = "",
                RequestJson = "",
                ResponseJson = ex.InnerException.Message + " " + ex.Message,
                Status = "Ebay end listing and reListing Failed Catch Exception",
                IsError = true
            };

            _systemLogService.Create(systemErrorLog);
        }
        return await new Result().SetSuccessAsync("success");

    }

    /// <summary>
    /// Sync Ebay Template
    /// </summary>
    /// <param name="context"></param>
    public void SyncEBayTemplates(PerformContext context)
    {
        string requestJson = string.Empty;
        string errorResponse = string.Empty;
        int itemsCount = 0;

        try
        {
            LinnworksMacroBaseStatic
                .AuthorizeByApplication(
                    Guid.Parse(_linnworkAppCredentialSettings.Token),
                    Guid.Parse(_linnworkAppCredentialSettings.ApplicationId),
                    Guid.Parse(_linnworkAppCredentialSettings.ApplicationSecret));

            string token = LinnworksMacroBaseStatic.authorized.Token.ToString();

            //Log just to note start only
            CreateLogEntry("SyncEBayTemplates", "Success", "Start", "", "", false);

            //execute query
            DateTime syncDate = DateTime.Now.AddDays(-1);
            string query = $"SELECT pkTemplateId FROM eBay_Templates2 WHERE MONTH(ChangedDate) = {syncDate.Month} and DAY(ChangedDate) = {syncDate.Day} AND YEAR(ChangedDate) = {syncDate.Year}";

            CustomScriptResult queryResult = LinnworksMacroBaseStatic
                .Api
                .Dashboards
                .ExecuteCustomScriptQuery(new ExecuteCustomScriptQueryRequest() { Script = query });

            //get templates data
            List<string> ids = queryResult.Results.SelectMany(m => m.Values).Select(m => Convert.ToString(m)).ToList();
            EbayListingTemplateRequestRoot ebayListingRequestRoot = GetRequestPayload(ids);
            requestJson = JsonConvert.SerializeObject(ebayListingRequestRoot);
            RestResponse response = ExecuteAPI(token, requestJson);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                EbayListingResponseDtoRoot ebayListingResponseDtoRoot = JsonConvert.DeserializeObject<EbayListingResponseDtoRoot>(response.Content);
                itemsCount = ebayListingResponseDtoRoot.Items?.Count ?? 0;
                if (itemsCount > 0)
                {
                    SaveData(ebayListingResponseDtoRoot.Items);
                }

                //Display on Hangfire Dashboard Console
                context.WriteLine($"Success : {itemsCount} records inserted");
            }
            else
            {
                errorResponse = response.Content;

                //In case of failure show error resposne on hangfire
                context.WriteLine($"FAIL Error Reason: {errorResponse}");
                CreateLogEntry("SyncEBayTemplates", "Error", $"FAIL Error Reason: {errorResponse}", requestJson, errorResponse, true);
            }
        }
        catch (Exception ex)
        {
            //Error log entry, any unhandled exception
            context.WriteLine($"FAIL : Error Reason: {ex.Message}");
            CreateLogEntry("SyncEBayTemplates", "Error", ex.Message, requestJson, errorResponse, true);
        }
    }

    /// <summary>
    /// Sync All Ebay Template
    /// </summary>
    /// <param name="pageNumber"></param>
    /// <param name="token"></param>
    /// <param name="context"></param>
    public void SyncAllEBayTemplate(int pageNumber, string token, PerformContext context)
    {
        string requestJson = string.Empty;
        string errorResponse = string.Empty;
        try
        {
            List<EbayTemplateCsvDto> ebayTemplates = _memoryCache.Get<List<EbayTemplateCsvDto>>("CSV_EBAY_TEMPLATE");
            if (ebayTemplates == null || ebayTemplates.Count == 0)
            {
                var result = this._ebayTemplateRepository.Get().FirstOrDefault();
                if (result == null)
                {
                    context.WriteLine($"NO RECORD FOUND IN TABLE, SO READING CSV AND PROCESSING");

                    byte[] csvfile = new WebClient().DownloadData("https://messina-public.s3.eu-west-2.amazonaws.com/csvfiles/EbayTemplate.csv");
                    using (var reader = new StreamReader(new MemoryStream(csvfile)))
                    using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                    {
                        var records = csv.GetRecords<EbayTemplateCsvDto>();
                        ebayTemplates = records.ToList();
                        _memoryCache.Set<List<EbayTemplateCsvDto>>("CSV_EBAY_TEMPLATE", ebayTemplates);
                    }
                }
                else
                {
                    context.WriteLine($"RECORD ALREADY FOUND.. NO NEED TO PROCESS");
                    return;
                }
            }

            //Generate Token First Time only
            if (string.IsNullOrEmpty(token))
            {
                LinnworksMacroBaseStatic
                    .AuthorizeByApplication(
                        Guid.Parse(_linnworkAppCredentialSettings.Token),
                        Guid.Parse(_linnworkAppCredentialSettings.ApplicationId),
                        Guid.Parse(_linnworkAppCredentialSettings.ApplicationSecret));

                token = LinnworksMacroBaseStatic.authorized.Token.ToString();

                //Log just to note start only
                CreateLogEntry("SyncAllEBayTemplate", "Success", "Start SyncAllEBayTemplate", "", "", false);
            }

            int pageSize = 1000;
            int skipRecords = pageSize * (pageNumber - 1);
            if (skipRecords >= ebayTemplates.Count)
            {
                //Done with Process, do memory cache cleanup
                CreateLogEntry("SyncAllEBayTemplate", "Success", "End SyncAllEBayTemplate", "", "", false);
                this._memoryCache.Remove("CSV_EBAY_TEMPLATE");
                return;
            }

            List<string> requestTemplateIds = ebayTemplates.Skip(skipRecords).Take(pageSize).Select(m => m.PkTemplateId).ToList();
            EbayListingTemplateRequestRoot ebayListingRequestRoot = GetRequestPayload(requestTemplateIds);
            requestJson = JsonConvert.SerializeObject(ebayListingRequestRoot);
            RestResponse response = ExecuteAPI(token, requestJson);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                EbayListingResponseDtoRoot ebayListingResponseDtoRoot = JsonConvert.DeserializeObject<EbayListingResponseDtoRoot>(response.Content);
                if (ebayListingResponseDtoRoot?.Items?.Count > 0)
                {
                    SaveData(ebayListingResponseDtoRoot.Items);
                }
                //Display on Hangfire Dashboard Console
                context.WriteLine($"Success : PageNumber:{pageNumber}");
                pageNumber++;
                BackgroundJob.Enqueue(() => SyncAllEBayTemplate(pageNumber, token, null));
            }
            else
            {
                errorResponse = response.Content;
                //In case of failure show error resposne on hangfire
                context.WriteLine($"FAIL : PageNumber:{pageNumber} Error Reason: {errorResponse}");
                CreateLogEntry("SyncAllEBayTemplate", "Error", $"FAIL : PageNumber:{pageNumber} Error Reason: {errorResponse}", requestJson, errorResponse, true);
            }
        }
        catch (Exception ex)
        {
            context.WriteLine($"FAIL : PageNumber:{pageNumber} Error Reason: {ex.Message}");
            CreateLogEntry("SyncAllEBayTemplate", "Error", ex.Message, requestJson, errorResponse, true);
        }
    }

    /// <summary>
    /// Sync Archived Product
    /// </summary>
    /// <param name="context"></param>
    public void SyncArchivedProduct(PerformContext context)
    {
        string query = String.Empty;
        CustomScriptResult queryResult = null;
        try
        {
            LinnworksMacroBaseStatic
                .AuthorizeByApplication(
                    Guid.Parse(_linnworkAppCredentialSettings.Token),
                    Guid.Parse(_linnworkAppCredentialSettings.ApplicationId),
                    Guid.Parse(_linnworkAppCredentialSettings.ApplicationSecret));

            CreateLogEntry("SyncArchivedProduct", "Success", "Start", "", "", false);

            DateTime syncDate = DateTime.Now.AddDays(-1);
            query = $"SELECT pkStockItemID,ItemNumber,ItemTitle FROM StockItem WHERE IsArchived = 1 AND MONTH(modifiedDate) = {syncDate.Month} and DAY(modifiedDate) = {syncDate.Day} AND YEAR(modifiedDate) = {syncDate.Year}";

            queryResult = LinnworksMacroBaseStatic
                .Api
                .Dashboards
                .ExecuteCustomScriptQuery(new ExecuteCustomScriptQueryRequest() { Script = query });

            List<dynamic> templateIds = SaveArchiveProductData(JsonConvert.SerializeObject(queryResult.Results));
            List<dynamic> templateIdString = templateIds.Select(m => m.TemplateId).ToList();

            var restResponse = DeleteEBayTemplate(LinnworksMacroBaseStatic.authorized.Token.ToString(), templateIdString);

            //Done with Process
            UpdateArchiveStatus(JsonConvert.SerializeObject(templateIds));
            CreateLogEntry("SyncArchivedProduct", "Success", "End SyncArchivedProduct", "", "", false);
        }
        catch (Exception ex)
        {
            context.WriteLine($"FAIL Error Reason: {ex.Message}");
            CreateLogEntry("SyncArchivedProduct", "Error", ex.Message, query, queryResult?.ErrorMessage, true);
        }
    }

    /// <summary>
    /// Sync All Archived Products
    /// </summary>
    /// <param name="pageNumber"></param>
    /// <param name="context"></param>
    public void SyncAllArchivedProducts(int pageNumber, PerformContext context)
    {
        string query = String.Empty;
        CustomScriptResult queryResult = null;
        try
        {
            if (pageNumber == 0)
            {
                var result = _archiveProductRepository
                    .Get()
                    .FirstOrDefault();

                if (result == null)
                {
                    context.WriteLine("Data Not Found in table, processing futher.");
                }
                else
                {
                    context.WriteLine("Data  Found in table, aborting process here.");
                    return;
                }
            }

            LinnworksMacroBaseStatic
                .AuthorizeByApplication(
                    Guid.Parse(_linnworkAppCredentialSettings.Token),
                    Guid.Parse(_linnworkAppCredentialSettings.ApplicationId),
                    Guid.Parse(_linnworkAppCredentialSettings.ApplicationSecret));

            //Log just to note start only
            if (pageNumber == 1)
            {
                CreateLogEntry("SyncAllArchivedProducts", "Success", "Start", "", "", false);
            }

            int pageSize = 50000;
            int skipRecords = pageSize * (pageNumber - 1);

            query = $"SELECT pkStockItemID,ItemNumber,ItemTitle FROM StockItem WHERE IsArchived = 1 ORDER BY 1 DESC OFFSET {skipRecords} ROWS FETCH NEXT {pageSize} ROWS ONLY;";

            queryResult = LinnworksMacroBaseStatic
                .Api
                .Dashboards
                .ExecuteCustomScriptQuery(new ExecuteCustomScriptQueryRequest() { Script = query });

            if (queryResult.TotalResults > 0)
            {
                SaveArchiveProductData(JsonConvert.SerializeObject(queryResult.Results));
                pageNumber++;
                BackgroundJob.Enqueue(() => SyncAllArchivedProducts(pageNumber, null));
            }
            else
            {
                //Done with Process
                CreateLogEntry("SyncAllArchivedProducts", "Success", "End SyncAllArchivedProducts", "", "", false);
            }
        }
        catch (Exception ex)
        {
            context.WriteLine($"FAIL : PageNumber:{pageNumber} Error Reason: {ex.Message}");
            CreateLogEntry("SyncAllArchivedProducts", "Error", ex.Message, query, queryResult?.ErrorMessage, true);
        }
    }

    /// <summary>
    /// End and ReListing Product
    /// </summary>
    /// <param name="context"></param>
    public void EbayEndAndReListingProduct(PerformContext context)
    {
        try
        {
            //Log just to note start only
            CreateLogEntry("EbayEndAndReListingProduct", "Success", "Start", "", "", false);

            List<string> templateIds = this.GetEbayReListProducts();
            if (templateIds.Count > 0)
            {
                context.WriteLine($"Total Record : {templateIds.Count} for process");

                LinnworksMacroBaseStatic
                    .AuthorizeByApplication(
                        Guid.Parse(_linnworkAppCredentialSettings.Token),
                        Guid.Parse(_linnworkAppCredentialSettings.ApplicationId),
                        Guid.Parse(_linnworkAppCredentialSettings.ApplicationSecret));

                string token = LinnworksMacroBaseStatic.authorized.Token.ToString();

                string[] exludedSkus = _excludeChannelConfigRepository
                    .AsNoTracking()
                    .Where(x => x.IsActive)
                    .Select(x => x.ExcludeCharacter)
                    .Select(m => m.ToUpper())
                    .ToArray();

                RestResponse response = null;

                string requestJson = string.Empty;
                try
                {
                    EbayListingTemplateRequestRoot ebayListingRequestRoot = GetRequestPayload(templateIds);
                    requestJson = JsonConvert.SerializeObject(ebayListingRequestRoot);
                    response = ExecuteAPI(token, requestJson);
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        EndAndRelistTemplates(context, templateIds, token, response, exludedSkus);
                    }
                    else
                    {
                        string errorResponse = response.Content;

                        //In case of failure show error resposne on hangfire
                        context.WriteLine($"FAIL Error Reason: {errorResponse}");
                        CreateLogEntry("EbayEndAndReListingProduct", "Error", $"FAIL Error Reason: {errorResponse}", requestJson, errorResponse, true);
                    }
                }
                catch
                {
                    string errorResponse = response?.Content;

                    //In case of failure show error resposne on hangfire
                    context.WriteLine($"FAIL Error Reason: {errorResponse}");
                    CreateLogEntry("EbayEndAndReListingProduct", "Error", $"FAIL Error Reason: {errorResponse}", requestJson, errorResponse, true);
                }
            }
        }
        catch (Exception ex)
        {
            //Error log entry, any unhandled exception
            context.WriteLine($"FAIL : Error Reason: {ex.Message}");
            CreateLogEntry("EbayEndAndReListingProduct", "Error", ex.Message, string.Empty, string.Empty, true);
        }
    }

    /// <summary>
    /// End and Relist Templates
    /// </summary>
    /// <param name="context"></param>
    /// <param name="templateIds"></param>
    /// <param name="token"></param>
    /// <param name="response"></param>
    /// <param name="exludedSkus"></param>
    private void EndAndRelistTemplates(
        PerformContext context,
        List<string> templateIds,
        string token,
        RestResponse response,
        string[] exludedSkus)
    {
        EbayListingResponseDtoRoot ebayListingResponseDtoRoot = JsonConvert.DeserializeObject<EbayListingResponseDtoRoot>(response.Content);

        int itemsCount = ebayListingResponseDtoRoot.Items?.Count ?? 0;
        bool endList = false, relist = false;

        List<string> exludedSKUTemplateIds = new();
        var processingList = ebayListingResponseDtoRoot.Items.ToList();

        exludedSKUTemplateIds = processingList
            .Where(m => exludedSkus.Contains(m.SKU.ToUpper()))
            .Select(m => m.TemplateId)
            .ToList();

        processingList = processingList
            .Where(m => !exludedSkus.Contains(m.SKU.ToUpper()))
            .ToList();

        endList = EbayListingResponse(processingList, "ENDING", token).GetAwaiter().GetResult();

        if (!endList)
        {
            context.WriteLine($"ENDING FAILED : {string.Join(",", processingList.Select(m => m.TemplateId))}");
            return;
        }

       

        context.WriteLine($"ENDING : {string.Join(",", processingList.Select(m => m.TemplateId))} records Ended");
        relist = EbayListingResponse(processingList, "CREATING", token).GetAwaiter().GetResult();
        context.WriteLine($"CREATING : {string.Join(",", processingList.Select(m => m.TemplateId))} records Created");

        try
        {
            context.WriteLine($"REVISE PRICING START");
            var adjustmentOptions = new AdjustmentOptions
            {
                Title = false,
                Price = true,  // Enable price adjustment
                Description = false,
                AddExtendedProperties = false,
                ReviseExtendedProperties = false,
                UpdateImages = false,
                VariationAttributes = false,
                ReloadAllImages = false
            };

            LinnworksMacroBaseStatic.Api.Inventory.AdjustTemplatesInstant(new List<Guid>(processingList.Select(m => Guid.Parse(m.TemplateId))), "EBAY", "EBAY1", adjustmentOptions);
            context.WriteLine($"REVISE PRICING END");
        }
        catch (Exception ex)
        {
            context.WriteLine($"REVISE PRICING FAIL: {ex.Message}");
        }

        //update template status
        foreach (var templateId in templateIds)
        {
            var entityForRelist = _ebayTemplateRepository
                .AsNoTracking()
                .FirstOrDefault(m => m.TemplateId == templateId);

            if (entityForRelist != null)
            {
                string reListStatus = "SUCCESS", endListStatus = "SUCCESS";
                if (exludedSKUTemplateIds?.Contains(templateId) == true)
                {
                    reListStatus = "EXLUDED SKU";
                    endListStatus = "EXLUDED SKU";
                }

                entityForRelist.IsRelist = true;
                entityForRelist.ReListAt = DateTime.UtcNow;
                entityForRelist.ReListStatus = reListStatus;
                entityForRelist.EndListStatus = endListStatus;

                _ebayTemplateRepository.Update(entityForRelist);
            }
        }
        _unitOfWork.Commit();
        //Display on Hangfire Dashboard Console
        context.WriteLine($"Success : {itemsCount} records processed");
    }

    /// <summary>
    /// Get Ebay ReList Products
    /// </summary>
    /// <returns></returns>
    private List<string> GetEbayReListProducts()
    {
        var endRelistDays = _generalSettingsRepository
            .Get(m => m.Key == "END_RELIST_DAYS")
            .ToList();

        var endRelistRecord = _generalSettingsRepository
            .Get(m => m.Key == "END_RELIST_RECORDS")
            .ToList();


        int relistDays = endRelistDays?.Count > 0
            ? Convert.ToInt32(endRelistDays.FirstOrDefault()?.Value)
            : 90;

        int records = endRelistRecord?.Count > 0
            ? Convert.ToInt32(endRelistRecord.FirstOrDefault()?.Value)
            : 200;

        //execute query
        DateTime syncDate = DateTime.Now;
        string query = @"SELECT TOP " + records.ToString() + @"  EBT.pkTemplateId
                            FROM StockLevel SL 
                            JOIN eBay_Templates2 EBT ON EBT.fkInventoryItemId = SL.FKStockItemId
                            WHERE SL.FkStockLocationId = '00000000-0000-0000-0000-000000000000' AND  DATEDIFF(DAY, CreatedDate, '" + syncDate.ToString("yyyy-MM-dd") + "') > " + relistDays + " AND (SL.Quantity - SL.InOrderBook) > 0 ORDER BY CreatedDate DESC";

        LinnworksMacroBaseStatic
            .AuthorizeByApplication(
                Guid.Parse(_linnworkAppCredentialSettings.Token),
                Guid.Parse(_linnworkAppCredentialSettings.ApplicationId),
                Guid.Parse(_linnworkAppCredentialSettings.ApplicationSecret));

        CustomScriptResult queryResult = LinnworksMacroBaseStatic
            .Api
            .Dashboards
            .ExecuteCustomScriptQuery(new ExecuteCustomScriptQueryRequest() { Script = query });

        List<string> ids = queryResult
            .Results
            .SelectMany(m => m.Values)
            .Select(m => Convert.ToString(m))
            .ToList();

        return ids;
    }

    /// <summary>
    /// Sync Ebay Template
    /// </summary>
    /// <param name="context"></param>
    /// <exception cref="ApplicationException"></exception>
    public void SyncDeleteEbayTemplate(PerformContext context)
    {
        try
        {
            CreateLogEntry("SyncDeleteEbayTemplate", "Success", "Start", "", "", false);

            List<dynamic> templateIds = GetPendingArchivedRecords();

            if (templateIds?.Count > 0)
            {
                LinnworksMacroBaseStatic
                    .AuthorizeByApplication(
                        Guid.Parse(_linnworkAppCredentialSettings.Token),
                        Guid.Parse(_linnworkAppCredentialSettings.ApplicationId),
                        Guid.Parse(_linnworkAppCredentialSettings.ApplicationSecret));

                List<dynamic> templateIdString = templateIds.Select(m => m.TemplateId).ToList();

                var restResponse = DeleteEBayTemplate(LinnworksMacroBaseStatic.authorized.Token.ToString(), templateIdString);

                if (restResponse.StatusCode != HttpStatusCode.NoContent)
                {
                    throw new InvalidOperationException($"Error Occurred: {restResponse.ErrorMessage}");
                }
                UpdateArchiveStatus(JsonConvert.SerializeObject(templateIds));

                CreateLogEntry("SyncDeleteEbayTemplate", "Success", "End SyncDeleteEbayTemplate", $"Total Records:{templateIds.Count}", "", false);
                context.WriteLine($"Total Records Processed. Recounrd Count : {templateIds.Count}");
            }
        }
        catch (Exception ex)
        {
            context.WriteLine($"FAIL Error Reason: {ex.Message}");
            CreateLogEntry("SyncDeleteEbayTemplate", "Error", ex.Message, "", "", true);
        }
    }

    /// <summary>
    /// Delete eBay Template
    /// </summary>
    /// <param name="token"></param>
    /// <param name="templateIds"></param>
    /// <returns></returns>
    private static RestResponse DeleteEBayTemplate(string token, List<dynamic> templateIds)
    {
        string requestBody = JsonConvert.SerializeObject(new JObject() { ["templateIds"] = JArray.FromObject(templateIds) });

        RestResponse restResponse = null;

        using (var client = new RestClient("https://eu-ext.linnworks.net/api/Listings/DeleteEbayTemplates"))
        {
            RestRequest request = new()
            {
                Method = Method.Post
            };
            request.AddHeader("Authorization", token);
            request.AddHeader("Content-Type", "application/json");
            request.AddParameter("application/json", requestBody, ParameterType.RequestBody);
            restResponse = client.Execute(request);
        }

        return restResponse;
    }

    /// <summary>
    /// Update archive status
    /// </summary>
    /// <param name="json"></param>
    private void UpdateArchiveStatus(string json)
    {
        var templateParams = new SqlParameter("@ArchivedProducts", json);
        _sqlContext.Database.ExecuteSqlRaw($"UpdateArchivedStatus @ArchivedProducts", templateParams);
    }

    /// <summary>
    /// Save archive product data
    /// </summary>
    /// <param name="json"></param>
    /// <returns></returns>
    private List<dynamic> SaveArchiveProductData(string json)
    {
        DataSet ds = new DataSet();

        using (SqlConnection conn = new SqlConnection(_connectionStringSettings.Connection))
        {
            SqlCommand cmd = new SqlCommand("SyncArchivedProducts", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ArchivedProducts", json);
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd;
            da.Fill(ds);
            conn.Close();
        }

        List<dynamic> dynamicDt = ds.Tables[0].ToDynamic();
        return dynamicDt;
    }

    /// <summary>
    /// Get Pending Archived Records
    /// </summary>
    /// <returns></returns>
    private List<dynamic> GetPendingArchivedRecords()
    {
        DataSet ds = new DataSet();

        using (SqlConnection conn = new SqlConnection(_connectionStringSettings.Connection))
        {
            SqlCommand cmd = new SqlCommand("GetPendingArchivedRecords", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd;
            da.Fill(ds);
            conn.Close();
        }

        List<dynamic> dynamicDt = ds.Tables[0].ToDynamic();
        return dynamicDt;
    }

    /// <summary>
    /// Get eBay Templates
    /// </summary>
    /// <param name="pageNumber"></param>
    /// <param name="entriesPerPage"></param>
    /// <param name="token"></param>
    /// <param name="requestBody"></param>
    /// <param name="response"></param>
    /// <returns></returns>
    private static EbayListingResponseDtoRoot GeteBayTemplates(
        int pageNumber,
        int entriesPerPage,
        string token,
        ref string requestBody,
        ref RestResponse response)
    {
        EbayListingRequestRoot ebayListingRequestRoot = new()
        {
            parameters = new EbayListingRequestDto()
        };

        ebayListingRequestRoot.parameters.PageNumber = pageNumber;
        ebayListingRequestRoot.parameters.EntriesPerPage = entriesPerPage;
        ebayListingRequestRoot.parameters.ConfigId = "7d5deb8c-970a-4167-9d60-4b5dd46e94df";
        ebayListingRequestRoot.parameters.TemplatesType = "Simple";
        ebayListingRequestRoot.parameters.Source = "EBAY";
        ebayListingRequestRoot.parameters.SubSource = "EBAY1";

        requestBody = JsonConvert.SerializeObject(ebayListingRequestRoot);
        var client = new RestClient("https://eu-ext.linnworks.net/api/Listings/GeteBayTemplates");

        RestRequest request = new RestRequest();

        request.Method = Method.Get;
        request.AddHeader("Authorization", token);
        request.AddHeader("Content-Type", "application/json");
        request.AddParameter("application/json", requestBody, ParameterType.RequestBody);

        response = client.Execute(request);

        EbayListingResponseDtoRoot ebayListingResponseDtoRoot = new EbayListingResponseDtoRoot();

        if (response.StatusCode == HttpStatusCode.OK)
        {
            ebayListingResponseDtoRoot = JsonConvert.DeserializeObject<EbayListingResponseDtoRoot>(response.Content);
        }
        return ebayListingResponseDtoRoot;
    }

    /// <summary>
    /// Save Data
    /// </summary>
    /// <param name="items"></param>
    private void SaveData(List<EbayListingResponseDto> items)
    {
        List<EbayTemplates> ebayTemplates = new();

        foreach (var item in items)
        {
            ebayTemplates.Add(new EbayTemplates()
            {
                AccountId = item.AccountId,
                Adjustments = item.Adjustments,
                AllowCategoryChange = item.AllowCategoryChange,
                AutoAccept = item.Price?.AutoAccept ?? 0,
                AutoDecline = item.Price?.AutoDecline ?? 0,
                AvailableQuantity = item.AvailableQuantity,
                Barcode = item.Barcode,
                BINPrice = item.Price?.BINPrice ?? 0,
                ConfigId = item.ConfigId,
                ConfigName = item.ConfigName,
                DontUseVariationPictures = item.DontUseVariationPictures,
                ePID = item.ePID,
                ErrorMessage = item.ErrorMessage,
                InventoryItemId = item.InventoryItemId,
                IsCatalogMatch = item.IsCatalogMatch,
                IsCreatedWithMappingTool = item.IsCreatedWithMappingTool,
                IsPendingRelist = item.IsPendingRelist,
                IsProductConfirmationRequired = item.IsProductConfirmationRequired,
                IsReadOnly = item.IsReadOnly,
                IsRecommendation = item.IsRecommendation,
                IsVirtualTemplate = item.IsVirtualTemplate,
                ListingIds = JsonConvert.SerializeObject(item.ListingIds),
                OriginalRetailPrice = item.Price?.OriginalRetailPrice ?? 0,
                ReservePrice = item.Price?.ReservePrice ?? 0,
                SKU = item.SKU,
                StartPrice = item.Price?.StartPrice ?? 0,
                StartTime = item.StartTime,
                Status = item.Status,
                TemplateId = item.TemplateId,
                Title = item.Title,
                UseNewApi = item.UseNewApi,
                UseSuggestedCategory = item.UseSuggestedCategory
            });
        }

        var templateParams = new SqlParameter("@Templates", JsonConvert.SerializeObject(ebayTemplates));
        _sqlContext.Database.ExecuteSqlRaw($"SyncEBayTemplates @Templates", templateParams);
    }

    /// <summary>
    /// Execute API
    /// </summary>
    /// <param name="token"></param>
    /// <param name="requestJson"></param>
    /// <returns></returns>
    private static RestResponse ExecuteAPI(string token, string requestJson)
    {
        RestResponse restResponse = null;

        using (var client = new RestClient("https://eu-ext.linnworks.net/api/Listings/GeteBayTemplates"))
        {
            RestRequest request = new()
            {
                Method = Method.Get
            };
            request.AddHeader("Authorization", token);
            request.AddHeader("Content-Type", "application/json");
            request.AddParameter("application/json", requestJson, ParameterType.RequestBody);
            restResponse = client.Execute(request);
        }

        return restResponse;
    }

    /// <summary>
    /// Create Log Entry
    /// </summary>
    /// <param name="moduleName"></param>
    /// <param name="status"></param>
    /// <param name="message"></param>
    /// <param name="requestJson"></param>
    /// <param name="errorResponse"></param>
    /// <param name="isError"></param>
    private void CreateLogEntry(
        string moduleName,
        string status,
        string message,
        string requestJson,
        string errorResponse,
        bool isError)
    {
        var systemLog = new SystemLog()
        {
            ModuleName = moduleName,
            RequestHeader = "",
            RequestJson = requestJson,
            ResponseJson = errorResponse,
            Status = status,
            IsError = isError,
            Message = message,
        };

        _systemLogService.Create(systemLog);
        _unitOfWork.Commit();
    }

    /// <summary>
    /// Get eBay Templates
    /// </summary>
    /// <param name="templateIds"></param>
    /// <param name="token"></param>
    /// <param name="requestBody"></param>
    /// <param name="response"></param>
    /// <returns></returns>
    private EbayListingResponseDtoRoot GeteBayTemplates(
        List<string> templateIds,
        string token,
        ref string requestBody,
        ref RestResponse response)
    {
        EbayListingTemplateRequestRoot ebayListingRequestRoot = GetRequestPayload(templateIds);

        requestBody = JsonConvert.SerializeObject(ebayListingRequestRoot);

        var client = new RestClient("https://eu-ext.linnworks.net/api/Listings/GeteBayTemplates");

        RestRequest request = new RestRequest();

        request.Method = Method.Post;
        request.AddHeader("Authorization", token);
        request.AddHeader("Content-Type", "application/json");
        request.AddParameter("application/json", requestBody, ParameterType.RequestBody);

        response = client.Execute(request);

        EbayListingResponseDtoRoot ebayListingResponseDtoRoot = new EbayListingResponseDtoRoot();

        if (response.StatusCode == System.Net.HttpStatusCode.OK)
        {
            ebayListingResponseDtoRoot = JsonConvert.DeserializeObject<EbayListingResponseDtoRoot>(response.Content);
        }
        return ebayListingResponseDtoRoot;
    }

    /// <summary>
    /// Get Request Payload
    /// </summary>
    /// <param name="templateIds"></param>
    /// <returns></returns>
    private static EbayListingTemplateRequestRoot GetRequestPayload(List<string> templateIds)
    {
        EbayListingTemplateRequestRoot ebayListingRequestRoot = new()
        {
            parameters = new EbayListingTemplateRequestDto()
        };
        ebayListingRequestRoot.parameters.TemplateIds = templateIds;
        return ebayListingRequestRoot;
    }

    /// <summary>
    /// Update SQU
    /// </summary>
    /// <param name="isEnding"></param>
    /// <param name="isRelist"></param>
    /// <param name="ebayListingResponseDtos"></param>
    /// <returns></returns>
    private bool UpdateSQU(bool isEnding, bool isRelist, List<EbayListingResponseDto> ebayListingResponseDtos)
    {
        foreach (var item in ebayListingResponseDtos)
        {

            var entityForRelist = _ebayListingRepository
                .AsNoTracking()
                .FirstOrDefault(x => x.EbaySQ.ToLower() == item.SKU.ToLower());

            if (entityForRelist != null)
            {
                entityForRelist.IsEnd = isEnding;
                entityForRelist.IsList = isRelist;
                _ebayListingRepository.Update(entityForRelist);
            }
        }
        _unitOfWork.Commit();

        ClearCache();

        return true;
    }

    /// <summary>
    /// Ebay Listing Response
    /// </summary>
    /// <param name="ebayListingResponseDtos"></param>
    /// <param name="status"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    private async Task<bool> EbayListingResponse(List<EbayListingResponseDto> ebayListingResponseDtos, string status, string token)
    {
        ebayListingResponseDtos.ForEach(x => x.Status = status);

        if (status == "CREATING")
            ebayListingResponseDtos.ForEach(x => x.ListingIds = new List<object>());

        var clientForEndingProcess = new RestClient("https://eu-ext.linnworks.net/api/Listings/ProcesseBayListings");

        RestRequest request = new RestRequest();

        request.Method = Method.Post;
        var filtereBayEndingJson = JsonConvert.SerializeObject(ebayListingResponseDtos);
        filtereBayEndingJson = "{" + "\"items\"" + ":" + filtereBayEndingJson + "," + "\"force\"" + ":" + "\"true\"" + "}";
        request.AddHeader("Authorization", token);
        request.AddHeader("Content-Type", "application/json");
        request.AddParameter("application/json", filtereBayEndingJson, ParameterType.RequestBody);

        RestResponse response = clientForEndingProcess.Execute(request);

        if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
            return true;
        else
        {
            var systemErrorLog2 = new SystemLog()
            {
                ModuleName = "EbayEndListingAndReListing - ProcesseBayListings - " + status,
                RequestHeader = "",
                RequestJson = "",
                ResponseJson = response.Content,
                Status = "Error",
                IsError = false
            };
            _systemLogService.Create(systemErrorLog2);
            return false;
        }
    }

    /// <summary>
    /// Clear Cache
    /// </summary>
    private static void ClearCache()
    {
        DatabaseFormCacheManager.ClearCache();
    }
}
