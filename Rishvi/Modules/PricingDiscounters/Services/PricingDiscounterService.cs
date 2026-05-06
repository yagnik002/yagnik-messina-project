using CsvHelper;

using Hangfire.Server;

using LinnworksAPI;

using LinnworksMacroHelpers;

using Renci.SshNet;

using RestSharp;

using Rishvi.Modules.Core.Authorization;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.ErrorLogs.Models;
using Rishvi.Modules.ErrorLogs.Services;
using Rishvi.Modules.PricingDiscounters.CacheManagers;
using Rishvi.Modules.PricingDiscounters.Models;
using Rishvi.Modules.PricingDiscounters.Models.DTOs;
using Rishvi.Modules.PricingDiscounters.Validators;
using Rishvi.Modules.SyncData.Models.DTOs;
using Rishvi.Modules.SyncData.Services;

using System.Globalization;

namespace Rishvi.Modules.PricingDiscounters.Services;

/// <summary>
/// Service for managing pricing discounter
/// </summary>
public class PricingDiscounterService : IPricingDiscounterService
{
    private readonly IRepository<PricingDiscounter> _pricingDiscounterRepository;
    private readonly IRepository<ExceptionList> _exceptionListRepository;
    private readonly IRepository<PricingData> _pricingDataRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly PricingDiscounterCreateValidator _pricingDiscounterCreateValidator;
    private readonly PricingDiscounterEditValidator _pricingDiscounterEditValidator;
    public readonly ISystemLogService _systemLogService;
    private readonly LinnworkAppCredentialSettings _linnworkAppCredentialSettings;
    private readonly ISyncEbayPriceService _syncEbayPriceService;

    public PricingDiscounterService(
        IRepository<PricingDiscounter> pricingDiscounterRepository,
        IRepository<ExceptionList> exceptionListRepository,
        IRepository<PricingData> priceDataRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        PricingDiscounterCreateValidator pricingDiscounterCreateValidator,
        PricingDiscounterEditValidator pricingDiscounterEditValidator,
        ISystemLogService systemLogService,
        IOptions<LinnworkAppCredentialSettings> linnworkAppCredential,
        ISyncEbayPriceService syncEbayPriceService)
    {
        _pricingDiscounterRepository = pricingDiscounterRepository;
        _exceptionListRepository = exceptionListRepository;
        _pricingDataRepository = priceDataRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _pricingDiscounterCreateValidator = pricingDiscounterCreateValidator;
        _pricingDiscounterEditValidator = pricingDiscounterEditValidator;
        _systemLogService = systemLogService;
        _linnworkAppCredentialSettings = linnworkAppCredential.Value;
        _syncEbayPriceService = syncEbayPriceService;
    }

    /// <summary>
    /// Create pricing discounter
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(PricingDiscounterCreateDto dto, IHeaderDictionary header)
    {
        var result = await _pricingDiscounterCreateValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
            return result;

        var CreatedById = DeserializeToken.GetLoggedInUserId(header);

        var entity = _mapper.Map<PricingDiscounter>(dto);
        entity.IsActive = true;
        entity.CreatedById = CreatedById;

        await _pricingDiscounterRepository.AddAsync(entity);
        await _unitOfWork.CommitAsync();

        var exceptionListEntities = dto.ExceptionList.Select(item =>
        {
            item.IsActive = true;
            item.CreatedById = CreatedById;
            item.PricingDiscounterId = entity.Id;
            return item;
        }).ToList();

        foreach (var item in exceptionListEntities)
        {
            _exceptionListRepository.Add(item);
        }

        var pricingDataEntities = dto.PricingData.Select(item =>
        {
            item.IsActive = true;
            item.CreatedById = CreatedById;
            item.PricingDiscounterId = entity.Id;
            return item;
        }).ToList();

        foreach (var item in pricingDataEntities)
        {
            _pricingDataRepository.Add(item);
        }

        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Edit pricing discounter
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(PricingDiscounterEditDto dto, IHeaderDictionary header)
    {
        dto ??= new PricingDiscounterEditDto();

        var result = await _pricingDiscounterEditValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }

        var CreatedById = DeserializeToken.GetLoggedInUserId(header);

        var entity = await _pricingDiscounterRepository
            .AsNoTracking()
            .FirstAsync(s => s.Id == dto.Id);

        _mapper.Map(dto, entity);
        entity.IsActive = true;

        await _pricingDiscounterRepository.UpdateAsync(entity);

        var exceptionList = _exceptionListRepository
            .Get(x => x.PricingDiscounterId == entity.Id)
            .ToList();

        foreach (var exception in exceptionList)
        {
            _exceptionListRepository.Delete(exception.Id);
        }

        var pricingData = _pricingDataRepository
            .Get(x => x.PricingDiscounterId == entity.Id)
            .ToList();

        foreach (var pricing in pricingData)
        {
            _pricingDataRepository.Delete(pricing.Id);
        }

        var exceptionListEntities = dto.ExceptionList.Select(item =>
        {
            item.IsActive = true;
            item.CreatedById = CreatedById;
            item.PricingDiscounterId = entity.Id;
            return item;
        }).ToList();

        foreach (var item in exceptionListEntities)
        {
            _exceptionListRepository.Add(item);
        }

        var pricingDataEntities = dto.PricingData.Select(item =>
        {
            item.IsActive = true;
            item.CreatedById = CreatedById;
            item.PricingDiscounterId = entity.Id;
            return item;
        }).ToList();

        foreach (var item in pricingDataEntities)
        {
            _pricingDataRepository.Add(item);
        }

        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        return result;
    }

    /// <summary>
    /// Get pricing discounter
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetAsync()
    {
        var entity = await _pricingDiscounterRepository
        .AsNoTracking()
        .FirstOrDefaultAsync(s => s.IsActive);

        if (entity != null)
        {
            var pricingDiscounterEditDto = _mapper.Map<PricingDiscounterEditDto>(entity);
            pricingDiscounterEditDto.PricingData = _pricingDataRepository
                .Get(s => s.PricingDiscounterId == entity.Id)
                .ToList();
            pricingDiscounterEditDto.ExceptionList = _exceptionListRepository
                .Get(s => s.PricingDiscounterId == entity.Id)
                .ToList();

            return await new Result()
                .SetDataAsync(pricingDiscounterEditDto);
        }
        else
        {
            return await new Result()
                .SetErrorAsync(Messages.RecordNotFound);
        }
    }

    /// <summary>
    /// Store LinnWork And Ebay File
    /// </summary>
    /// <returns></returns>
    public Result StoreLinnWorkAndEbayFile(PerformContext performContext)
    {
        try
        {
            CreateLogEntry("StorePriceDiscounterLinnWorkAndEbayFile", "Success", "Start", "", "", false);

            string requestJson = string.Empty;
            string errorResponse = string.Empty;

            LinnworksMacroBaseStatic
                .AuthorizeByApplication(
                    Guid.Parse(_linnworkAppCredentialSettings.Token),
                    Guid.Parse(_linnworkAppCredentialSettings.ApplicationId),
                    Guid.Parse(_linnworkAppCredentialSettings.ApplicationSecret));

            string token = LinnworksMacroBaseStatic.authorized.Token.ToString();

            int entriesPerPage = 2000;

            List<LinnWorkFile> finallinnworklist = new List<LinnWorkFile>();
            List<EbayFile> finalEbaylist = new List<EbayFile>();

            int currentPage = 1;

            RestResponse response = new RestResponse();
            EbayListingResponseDtoRoot ebayListingResponseDtoRoot = null;

            int totalRecords = 0;

            do
            {
                ebayListingResponseDtoRoot = GeteBayTemplates(currentPage, entriesPerPage, token, ref response, ref requestJson);

                if (ebayListingResponseDtoRoot.TotalItems > 0)
                {
                    decimal BestOfferAcceptPercentage = _pricingDiscounterRepository
                        .Get()
                        .Select(x => x.BestOfferAcceptPercentage)
                        .FirstOrDefault();

                    if (ebayListingResponseDtoRoot?.Items?.Count > 0)
                    {
                        totalRecords = totalRecords + ebayListingResponseDtoRoot.Items.Count;

                        var exceptionList = _exceptionListRepository.Get().ToList();

                        var items = ebayListingResponseDtoRoot?.Items
                            .Where(x => !exceptionList.Any(exception => x.SKU.Equals(exception.Name) || x.SKU.StartsWith(exception.Name)) && x.ListingIds?.Count() > 0)
                            .ToList();

                        if (items.Count > 0)
                        {
                            var pricingData = _pricingDataRepository
                                .Get()
                                .ToDictionary(x => x.AgeOfListingInWeeks, x => x.PricePercentage);

                            finallinnworklist.AddRange(
                                items
                                .Select(item =>
                                {
                                    int weekNumber = weekDiff(Convert.ToDateTime(item.StartTime), DateTime.Now);
                                    decimal pricePercentage = pricingData.TryGetValue(weekNumber, out var pct) ? pct : 0;
                                    decimal originalRetailPrice = Convert.ToDecimal(item.Price.OriginalRetailPrice);
                                    decimal startPrice = Math.Round(originalRetailPrice * (pricePercentage / 100), 2);
                                    decimal bestOfferAcceptPrice = Math.Round((startPrice * BestOfferAcceptPercentage) / 100, 2);
                                    decimal minimumBestOfferPrice = Math.Round(bestOfferAcceptPrice - 0.01m, 2);

                                    return new LinnWorkFile
                                    {
                                        StartPrice = startPrice,
                                        CustomLabel = item.SKU,
                                        MinimumBestOfferPrice = minimumBestOfferPrice,
                                        BestOfferAutoAcceptPrice = bestOfferAcceptPrice
                                    };
                                })
                            );

                            finalEbaylist.AddRange(
                                items
                                .Select(item =>
                                {
                                    int weekNumber = weekDiff(Convert.ToDateTime(item.StartTime), DateTime.Now);
                                    decimal pricePercentage = pricingData.TryGetValue(weekNumber, out var pct) ? pct : 0;
                                    decimal originalRetailPrice = Convert.ToDecimal(item.Price.OriginalRetailPrice);
                                    decimal startPrice = Math.Round(originalRetailPrice * (pricePercentage / 100), 2);
                                    decimal bestOfferAcceptPrice = Math.Round((startPrice * BestOfferAcceptPercentage) / 100, 2);
                                    decimal minimumBestOfferPrice = Math.Round(bestOfferAcceptPrice - 0.01m, 2);

                                    return new EbayFile
                                    {
                                        Action = "Revise",
                                        ItemId = item.ListingIds?.FirstOrDefault()?.ToString(),
                                        SiteId = "UK",
                                        Currency = "GBP",
                                        StartPrice = startPrice,
                                        BuyItNow = "",
                                        Quantity = 1,
                                        Relationship = "",
                                        RelationshipDetails = "",
                                        CustomLabel = item.SKU,
                                        BestOfferEnabled = 1,
                                        MinimumBestOfferPrice = minimumBestOfferPrice,
                                        BestOfferAutoAcceptPrice = bestOfferAcceptPrice
                                    };
                                })
                            );
                        }
                    }
                }
                else
                {
                    errorResponse = response.Content;
                    CreateLogEntry("StorePriceDiscounterLinnWorkAndEbayFile", "Error", $"FAIL Error Reason: {errorResponse}", requestJson, errorResponse, true);
                }

                currentPage = currentPage + 1;

            } while (ebayListingResponseDtoRoot?.Items?.Count > 0);

            string ftpServer = "10.8.0.1";
            int ftpPort = 22;
            string ftpUsername = "root";
            string ftpPassword = "0eY5O_mK%6";

            // File paths
            string csvContentlinnwork = ConvertListToCsv(finallinnworklist);
            string csvContentebay = ConvertListToCsv(finalEbaylist);
            string remoteFilePath1 = "/var/apps/pricing-discounter/Linnworks/Linnworks_" + DateTime.Now.ToString("ddMMyyyy") + ".csv";
            string remoteFilePath2 = "/var/apps/pricing-discounter/Ebay/Ebay_" + DateTime.Now.ToString("ddMMyyyy") + ".csv";


            UploadCsvContentToFTP(ftpServer, ftpPort, ftpUsername, ftpPassword, csvContentlinnwork, remoteFilePath1);
            UploadCsvContentToFTP(ftpServer, ftpPort, ftpUsername, ftpPassword, csvContentebay, remoteFilePath2);


            CreateLogEntry("StorePriceDiscounterLinnWorkAndEbayFile", "Success", "End StorePriceDiscounterLinnWorkAndEbayFile", $"Total Records:{totalRecords}", "", false);
            this._syncEbayPriceService
                .SyncEbayPrice(finalEbaylist, performContext)
                .GetAwaiter()
                .GetResult();
            return new Result()
                .SetSuccess("Store LinnWork And Ebay File successfully.");
        }
        catch (Exception ex)
        {
            CreateLogEntry("StorePriceDiscounterLinnWorkAndEbayFile", "Error", ex.Message, "", "", true);

            return new Result()
                .SetError(ex.Message.ToString());
        }
    }

    /// <summary>
    /// Get weekly difference
    /// </summary>
    /// <param name="d1"></param>
    /// <param name="d2"></param>
    /// <param name="startOfWeek"></param>
    /// <returns></returns>
    private static int weekDiff(
        DateTime d1,
        DateTime d2,
        DayOfWeek startOfWeek = DayOfWeek.Monday)
    {
        var diff = d2.Subtract(d1);

        var weeks = diff.Days / 7;

        // need to check if there's an extra week to count
        var remainingDays = diff.Days % 7;
        var cal = CultureInfo.InvariantCulture.Calendar;
        var d1WeekNo = cal.GetWeekOfYear(d1, CalendarWeekRule.FirstFullWeek, startOfWeek);
        var d1PlusRemainingWeekNo = cal.GetWeekOfYear(d1.AddDays(remainingDays), CalendarWeekRule.FirstFullWeek, startOfWeek);

        if (d1WeekNo != d1PlusRemainingWeekNo)
            weeks++;

        return weeks;
    }

    /// <summary>
    /// Get eBay templates
    /// </summary>
    /// <param name="pageNumber"></param>
    /// <param name="entriesPerPage"></param>
    /// <param name="token"></param>
    /// <param name="response"></param>
    /// <param name="requestBody"></param>
    /// <returns></returns>
    private static EbayListingResponseDtoRoot GeteBayTemplates(
        int pageNumber,
        int entriesPerPage,
        string token,
        ref RestResponse response,
        ref string requestBody)
    {
        string query = @"SELECT EBT.pkTemplateId, ProperyValue AS 'DateAdded'
                    FROM StockLevel SL 
                    INNER JOIN eBay_Templates2 EBT ON EBT.fkInventoryItemId = SL.FKStockItemId
                    LEFT JOIN StockItem_ExtendedProperties SEP ON SEP.fkStockItemId=EBT.fkInventoryItemId AND  SEP.ProperyName = 'Date Added'
                    WHERE SL.FkStockLocationId = '00000000-0000-0000-0000-000000000000'  AND (SL.Quantity - SL.InOrderBook) > 0
                    ORDER BY EBT.CreatedDate DESC
                    OFFSET " + (pageNumber * entriesPerPage) + " ROWS FETCH NEXT " + entriesPerPage + " ROWS ONLY;";

        CustomScriptResult queryResult = LinnworksMacroBaseStatic
            .Api
            .Dashboards
            .ExecuteCustomScriptQuery(new ExecuteCustomScriptQueryRequest() { Script = query });

        EbayListingTemplateRequestRoot ebayListingRequestRoot = new()
        {
            parameters = new EbayListingTemplateRequestDto()
        };

        ebayListingRequestRoot.parameters.TemplateIds = new List<string>();

        Dictionary<string, string> dateTemplateIds = new Dictionary<string, string>();

        if (!queryResult.IsError)
        {
            foreach (var item in queryResult.Results)
            {
                ebayListingRequestRoot.parameters.TemplateIds.Add(Convert.ToString(item["pkTemplateId"]));
                dateTemplateIds.Add(Convert.ToString(item["pkTemplateId"]), Convert.ToString(item["DateAdded"]));
            }
        }

        requestBody = JsonConvert.SerializeObject(ebayListingRequestRoot);
        var client = new RestClient("https://eu-ext.linnworks.net/api/Listings/GeteBayTemplates");

        RestRequest request = new RestRequest();
        request.Method = Method.Post;
        request.Timeout = TimeSpan.FromMilliseconds(100000);
        request.AddHeader("Authorization", token);
        request.AddHeader("Content-Type", "application/json");
        request.AddParameter("application/json", requestBody, ParameterType.RequestBody);

        response = client.Execute(request);

        EbayListingResponseDtoRoot ebayListingResponseDtoRoot = new EbayListingResponseDtoRoot();

        if (response.StatusCode == HttpStatusCode.OK)
        {
            ebayListingResponseDtoRoot = JsonConvert.DeserializeObject<EbayListingResponseDtoRoot>(response.Content);
            foreach (var item in ebayListingResponseDtoRoot.Items)
            {
                item.StartTime = dateTemplateIds[item.TemplateId];
            }
        }

        return ebayListingResponseDtoRoot;
    }

    /// <summary>
    /// Create log entry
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
    /// Convert list to CSV
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="dataList"></param>
    /// <returns></returns>
    static string ConvertListToCsv<T>(List<T> dataList)
    {
        using (StringWriter writer = new StringWriter())
        {
            using (CsvWriter csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                csv.WriteRecords(dataList);
            }
            return writer.ToString();
        }
    }

    /// <summary>
    /// Upload CSV content to FTP
    /// </summary>
    /// <param name="ftpServer"></param>
    /// <param name="port"></param>
    /// <param name="ftpUsername"></param>
    /// <param name="ftpPassword"></param>
    /// <param name="csvContent"></param>
    /// <param name="remoteFilePath"></param>
    static void UploadCsvContentToFTP(
        string ftpServer,
        int port,
        string ftpUsername,
        string ftpPassword,
        string csvContent,
        string remoteFilePath)
    {
        try
        {
            using (var client = new SftpClient(ftpServer, port, ftpUsername, ftpPassword))
            {
                client.Connect();

                using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(csvContent)))
                {
                    client.UploadFile(stream, remoteFilePath);
                }
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("An error occurred", ex);
        }
    }

    /// <summary>
    /// Clear cache
    /// </summary>
    private static void ClearCache()
    {
        PricingDiscounterCacheManager.ClearCache();
    }

    /// <summary>
    /// Get FTP files
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetFTPFiles()
    {
        try
        {
            PricingDiscounterDownloadFilesDto files = new();

            string host = "10.8.0.1";
            int port = 22;
            string username = "root";
            string password = "0eY5O_mK%6";
            string linnworkdirectory = "/var/apps/pricing-discounter/Linnworks";
            string ebaydirectory = "/var/apps/pricing-discounter/Ebay";

            using (var client = new SftpClient(host, port, username, password))
            {
                client.Connect();

                var linnworkfiles = client.ListDirectory(linnworkdirectory);
                var ebayfiles = client.ListDirectory(ebaydirectory);

                files = new PricingDiscounterDownloadFilesDto
                {
                    LinnworkFiles = linnworkfiles
                        .Where(x => x.Name.Length > 3)
                        .OrderBy(x => x.LastAccessTime).
                        Select(file => new FileInformation
                        {
                            FileName = file.Name,
                            FilePath = file.FullName
                        }).ToList(),

                    EbayFiles = ebayfiles
                        .Where(x => x.Name.Length > 3)
                        .OrderBy(x => x.LastAccessTime)
                        .Select(file => new FileInformation
                        {
                            FileName = file.Name,
                            FilePath = file.FullName

                        }).ToList()
                };

                client.Disconnect();
            }

            return await new Result()
                .SetDataAsync(files);
        }
        catch (Exception ex)
        {
            return await new Result()
                .SetErrorAsync(ex.Message);
        }
    }

    /// <summary>
    /// Download file
    /// </summary>
    /// <param name="fileName"></param>
    /// <param name="fileType"></param>
    /// <returns></returns>
    public async Task<Result> DownloadFile(string fileName, string fileType)
    {
        try
        {
            string host = "10.8.0.1";
            int port = 22;
            string username = "root";
            string password = "0eY5O_mK%6";
            string filepath = string.Empty;

            if (fileType == "Linnwork")
            {
                filepath = "/var/apps/pricing-discounter/Linnworks/" + fileName;
            }
            else
            {
                filepath = "/var/apps/pricing-discounter/Ebay/" + fileName;
            }
            using (var client = new SftpClient(host, port, username, password))
            {
                client.Connect();

                using (MemoryStream stream = new MemoryStream())
                {
                    client.DownloadFile(filepath, stream);
                    client.Disconnect();

                    return await new Result()
                        .SetDataAsync(stream.ToArray());
                }
            }
        }
        catch (Exception ex)
        {
            return await new Result()
                .SetErrorAsync(ex.Message);
        }
    }
}
