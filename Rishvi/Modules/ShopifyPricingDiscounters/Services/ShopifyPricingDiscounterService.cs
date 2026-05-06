using CsvHelper;

using LinnworksMacroHelpers;

using Renci.SshNet;

using RestSharp;

using Rishvi.Modules.Core.Authorization;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.ErrorLogs.Models;
using Rishvi.Modules.ErrorLogs.Services;
using Rishvi.Modules.PricingDiscounters.Models.DTOs;
using Rishvi.Modules.ShopifyPricingDiscounters.CacheManagers;
using Rishvi.Modules.ShopifyPricingDiscounters.Models;
using Rishvi.Modules.ShopifyPricingDiscounters.Models.DTOs;
using Rishvi.Modules.ShopifyPricingDiscounters.Validators;
using Rishvi.Modules.SyncData.Models.DTOs;

using System.Globalization;

namespace Rishvi.Modules.ShopifyPricingDiscounters.Services;

/// <summary>
/// Service for managing ShopifyPricingDiscounter
/// </summary>
public class ShopifyPricingDiscounterService : IShopifyPricingDiscounterService
{
    private readonly IRepository<ShopifyPricingDiscounter> _pricingDiscounterRepository;
    private readonly IRepository<ShopifyExceptionList> _exceptionListRepository;
    private readonly IRepository<ShopifyPricingData> _pricingDataRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ShopifyPricingDiscounterCreateValidator _pricingDiscounterCreateValidator;
    private readonly ShopifyPricingDiscounterEditValidator _pricingDiscounterEditValidator;
    public readonly ISystemLogService _systemLogService;
    private readonly LinnworkAppCredentialSettings _linnworkAppCredentialSettings;

    public ShopifyPricingDiscounterService(
        IRepository<ShopifyPricingDiscounter> pricingDiscounterRepository,
        IRepository<ShopifyExceptionList> exceptionListRepository,
        IRepository<ShopifyPricingData> priceDataRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ShopifyPricingDiscounterCreateValidator pricingDiscounterCreateValidator,
        ShopifyPricingDiscounterEditValidator pricingDiscounterEditValidator,
        ISystemLogService systemLogService,
        IOptions<LinnworkAppCredentialSettings> linnworkAppCredential)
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
    }

    /// <summary>
    /// Create ShopifyPricingDiscounter
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(ShopifyPricingDiscounterCreateDto dto, IHeaderDictionary header)
    {
        var result = await _pricingDiscounterCreateValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
            return result;

        var createdById = DeserializeToken.GetLoggedInUserId(header);

        var entity = _mapper.Map<ShopifyPricingDiscounter>(dto);
        entity.IsActive = true;
        entity.CreatedById = createdById;

        await _pricingDiscounterRepository.AddAsync(entity);
        await _unitOfWork.CommitAsync();

        var exceptionListEntities = dto.ExceptionList.Select(item =>
        {
            item.IsActive = true;
            item.CreatedById = createdById;
            item.ShopifyPricingDiscounterId = entity.Id;
            return item;
        }).ToList();

        foreach (var item in exceptionListEntities)
        {
            _exceptionListRepository.Add(item);
        }

        var pricingDataEntities = dto.ShopifyPricingData.Select(item =>
        {
            item.IsActive = true;
            item.CreatedById = createdById;
            item.ShopifyPricingDiscounterId = entity.Id;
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
    /// Edit ShopifyPricingDiscounter
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(ShopifyPricingDiscounterEditDto dto, IHeaderDictionary header)
    {
        dto ??= new ShopifyPricingDiscounterEditDto();

        var result = await _pricingDiscounterEditValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }

        var createdById = DeserializeToken.GetLoggedInUserId(header);

        var entity = await _pricingDiscounterRepository
            .AsNoTracking()
            .FirstAsync(s => s.Id == dto.Id);

        _mapper.Map(dto, entity);
        entity.IsActive = true;

        await _pricingDiscounterRepository.UpdateAsync(entity);

        var exceptionList = _exceptionListRepository
            .Get(x => x.ShopifyPricingDiscounterId == entity.Id)
            .ToList();

        foreach (var exception in exceptionList)
        {
            _exceptionListRepository.Delete(exception.Id);
        }

        var pricingData = _pricingDataRepository
            .Get(x => x.ShopifyPricingDiscounterId == entity.Id)
            .ToList();

        foreach (var pricing in pricingData)
        {
            _pricingDataRepository.Delete(pricing.Id);
        }

        var exceptionListEntities = dto.ExceptionList.Select(item =>
        {
            item.IsActive = true;
            item.CreatedById = createdById;
            item.ShopifyPricingDiscounterId = entity.Id;
            return item;
        }).ToList();

        foreach (var item in exceptionListEntities)
        {
            _exceptionListRepository.Add(item);
        }

        var pricingDataEntities = dto.ShopifyPricingData.Select(item =>
        {
            item.IsActive = true;
            item.CreatedById = createdById;
            item.ShopifyPricingDiscounterId = entity.Id;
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
    /// Get ShopifyPricingDiscounter
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetAsync()
    {
        var entity = await _pricingDiscounterRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.IsActive);

        if (entity != null)
        {
            var pricingDiscounterEditDto = _mapper.Map<ShopifyPricingDiscounterEditDto>(entity);
            pricingDiscounterEditDto.ShopifyPricingData = _pricingDataRepository
                .Get(s => s.ShopifyPricingDiscounterId == entity.Id)
                .ToList();
            pricingDiscounterEditDto.ExceptionList = _exceptionListRepository
                .Get(s => s.ShopifyPricingDiscounterId == entity.Id)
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
    /// Store LinnWork And Shopify File
    /// </summary>
    /// <returns></returns>
    public Result StoreLinnWorkAndShopifFile()
    {
        try
        {

            CreateLogEntry("StoreShopifyPriceDiscounterLinnWorkAndShopifyFile", "Success", "Start", "", "", false);

            string requestJson = string.Empty;
            string errorResponse = string.Empty;

            LinnworksMacroBaseStatic
                .AuthorizeByApplication(
                    Guid.Parse(_linnworkAppCredentialSettings.Token),
                    Guid.Parse(_linnworkAppCredentialSettings.ApplicationId),
                    Guid.Parse(_linnworkAppCredentialSettings.ApplicationSecret));


            int entriesPerPage = 1000;

            List<PricingDiscounters.Models.DTOs.LinnWorkFile> finallinnworklist = new List<PricingDiscounters.Models.DTOs.LinnWorkFile>();
            List<EbayFile> finalEbaylist = new List<EbayFile>();

            int currentPage = 1;

            RestResponse response = new RestResponse();
            InventoryItemResponseDto ebayListingResponseDtoRoot = null;

            int totalRecords = 0;

            ebayListingResponseDtoRoot = CreateShopifylisting(entriesPerPage, currentPage);

            if (ebayListingResponseDtoRoot?.Items?.Count > 0)
            {
                decimal BestOfferAcceptPercentage = _pricingDiscounterRepository
                    .Get()
                    .Select(x => x.BestOfferAcceptPercentage)
                    .FirstOrDefault();

                totalRecords += ebayListingResponseDtoRoot.Items.Count;

                var exceptionList = _exceptionListRepository.Get().ToList();

                List<InventoryItem> items = ebayListingResponseDtoRoot?.Items
                    .Where(x => !exceptionList.Any(exception => x.SKU.Equals(exception.Name) || x.SKU.StartsWith(exception.Name)) && x.Id?.Count() > 0)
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
                            int weekNumber = weekDiff(Convert.ToDateTime(item.CreatedDate), DateTime.Now);
                            decimal pricePercentage = pricingData.TryGetValue(weekNumber, out var pct) ? pct : 0;
                            decimal originalRetailPrice = Convert.ToDecimal(item.RetailPrice);
                            decimal startPrice = Math.Round(originalRetailPrice * (pricePercentage / 100), 2);
                            decimal bestOfferAcceptPrice = Math.Round((startPrice * BestOfferAcceptPercentage) / 100, 2);
                            decimal minimumBestOfferPrice = Math.Round(bestOfferAcceptPrice - 0.01m, 2);

                            return new PricingDiscounters.Models.DTOs.LinnWorkFile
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
                            int weekNumber = weekDiff(Convert.ToDateTime(item.CreatedDate), DateTime.Now);
                            decimal pricePercentage = pricingData.TryGetValue(weekNumber, out var pct) ? pct : 0;
                            decimal originalRetailPrice = Convert.ToDecimal(item.RetailPrice);
                            decimal startPrice = Math.Round(originalRetailPrice * (pricePercentage / 100), 2);
                            decimal bestOfferAcceptPrice = Math.Round((startPrice * BestOfferAcceptPercentage) / 100, 2);
                            decimal minimumBestOfferPrice = Math.Round(bestOfferAcceptPrice - 0.01m, 2);

                            return new EbayFile
                            {
                                Action = "Revise",
                                ItemId = item.Id,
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
            else
            {
                errorResponse = response.Content;

                CreateLogEntry("StoreShopifyPriceDiscounterLinnWorkAndShopifyFile", "Error", $"FAIL Error Reason: {errorResponse}", requestJson, errorResponse, true);
            }

            currentPage++;

            string ftpServer = "10.8.0.1";
            int ftpPort = 22;
            string ftpUsername = "root";
            string ftpPassword = "0eY5O_mK%6";

            // File paths
            string csvContentlinnwork = ConvertListToCsv(finallinnworklist);
            string csvContentebay = ConvertListToCsv(finalEbaylist);
            string remoteFilePath1 = "/var/apps/shopify-pricing-discounter/Linnworks/Linnworks_" + DateTime.Now.ToString("ddMMyyyy") + ".csv";
            string remoteFilePath2 = "/var/apps/shopify-pricing-discounter/Shopify/Shopify_" + DateTime.Now.ToString("ddMMyyyy") + ".csv";

            UploadCsvContentToFTP(ftpServer, ftpPort, ftpUsername, ftpPassword, csvContentlinnwork, remoteFilePath1);
            UploadCsvContentToFTP(ftpServer, ftpPort, ftpUsername, ftpPassword, csvContentebay, remoteFilePath2);

            CreateLogEntry("StoreShopifyPriceDiscounterLinnWorkAndShopifyFile", "Success", "End StoreShopifyPriceDiscounterLinnWorkAndShopifyyFile", $"Total Records:{totalRecords}", "", false);

            return new Result()
                .SetSuccess("Store LinnWork And Ebay File successfully.");
        }
        catch (Exception ex)
        {
            CreateLogEntry("StoreShopifyPriceDiscounterLinnWorkAndShopifyFile", "Error", ex.Message, "", "", true);

            return new Result()
                .SetError(ex.Message.ToString());
        }
    }

    /// <summary>
    /// Create Shopify listing
    /// </summary>
    /// <param name="entriesPerPage"></param>
    /// <param name="totalPageToProcess"></param>
    /// <returns></returns>
    private InventoryItemResponseDto CreateShopifylisting(int entriesPerPage, int totalPageToProcess)
    {
        try
        {
            var systemErrorLog = new SystemLog()
            {
                ModuleName = "CreateShopifylisting Start",
                RequestHeader = "",
                RequestJson = "",
                ResponseJson = "",
                Status = "Success",
                IsError = false
            };

            _systemLogService.Create(systemErrorLog);

            var inventoryRequestDto = new InventoryItemRequestDto()
            {
                startIndex = 1,
                itemsCount = 1,
                preloadChilds = false,
                isDownload = false,
                stockLocationIds = new List<string>() { "00000000-0000-0000-0000-000000000000" }
            };

            inventoryRequestDto.View = new View()
            {
                Id = "d913976d-1f10-4e1a-afcc-07d97cc415ea",
                Name = "listing",
                Mode = "All",
                Source = "All",
                SubSource = "Show all",
                CountryCode = "All",
                CountryName = "All",
                Listing = "All",
                ShowOnlyChanged = false,
                IncludeProducts = "NotArchived",
                Channels = new List<Channel>(),
                IsSearchRequired = true,
                Filters = new List<Filter>(),
                Columns = new List<Column>()
            };

            Filter filter1 = new Filter()
            {
                Condition = "NotListed",
                ConditionDisplayName = "Not listed",
                Field = "Channel",
                FilterName = "Channel",
                Value = "",
                DisplayName = "SHOPIFY: www.messinahembry.com",
                FilterNameExact = new List<object>()
                {
                    "SHOPIFY",
                    "www.messinahembry.com",
                    "",
                    4,
                    "SHOPIFY"
                }
            };

            inventoryRequestDto.View.Filters.Add(filter1);

            Filter filter2 = new Filter()
            {
                FilterName = "General",
                DisplayName = "SKU / Title / Barcode",
                FilterNameExact = null,
                Field = "String",
                Condition = "Contains",
                ConditionDisplayName = "Contains",
                Value = "",
                hashKey = "object:20"
            };
            inventoryRequestDto.View.Filters.Add(filter2);


            Column column2 = new Column()
            {
                ColumnName = "SKU",
                DisplayName = "SKU",
                ExportName = "SKU",
                Field = "String",
                Group = "General",
                IsEditable = false,
                SortDirection = "None",
                Width = 150,
                ColumnIndex = 1
            };
            inventoryRequestDto.View.Columns.Add(column2);

            Column column3 = new Column()
            {
                ColumnName = "Title",
                DisplayName = "Title",
                ExportName = "Title",
                Field = "String",
                Group = "General",
                IsEditable = false,
                SortDirection = "None",
                Width = 532,
                ColumnIndex = 2
            };
            inventoryRequestDto.View.Columns.Add(column3);

            Column column4 = new Column()
            {
                ColumnName = "Barcode",
                DisplayName = "Barcode Number",
                ExportName = "Barcode Number",
                Field = "String",
                Group = "General",
                IsEditable = false,
                SortDirection = "None",
                Width = 130,
                ColumnIndex = 3
            };
            inventoryRequestDto.View.Columns.Add(column4);

            Column column5 = new Column()
            {
                ColumnName = "RetailPrice",
                DisplayName = "Retail Price",
                ExportName = "Retail Price",
                Field = "Double",
                Group = "General",
                IsEditable = false,
                SortDirection = "None",
                Width = 100,
                ColumnIndex = 4
            };
            inventoryRequestDto.View.Columns.Add(column5);

            Column column6 = new Column()
            {
                ColumnName = "PurchasePrice",
                DisplayName = "Purchase Price",
                ExportName = "Purchase Price",
                Field = "Double",
                Group = "General",
                IsEditable = false,
                SortDirection = "None",
                Width = 75,
                ColumnIndex = 5
            };
            inventoryRequestDto.View.Columns.Add(column6);

            Column column7 = new Column()
            {
                ColumnName = "StockLevel",
                DisplayName = "Stock Level",
                ExportName = "Stock Level",
                Field = "Int",
                Group = "Stock",
                IsEditable = false,
                SortDirection = "None",
                Width = 75,
                ColumnIndex = 6
            };
            inventoryRequestDto.View.Columns.Add(column7);

            Column column8 = new Column()
            {
                ColumnName = "InOrder",
                DisplayName = "In Open Orders",
                ExportName = "In Open Orders",
                Field = "Int",
                Group = "Stock",
                IsEditable = false,
                SortDirection = "None",
                Width = 75,
                ColumnIndex = 7
            };
            inventoryRequestDto.View.Columns.Add(column8);


            Column column9 = new Column()
            {
                ColumnName = "Available",
                DisplayName = "Available",
                ExportName = "Available",
                Field = "Int",
                Group = "Stock",
                IsEditable = false,
                SortDirection = "None",
                Width = 75,
                ColumnIndex = 8
            };
            inventoryRequestDto.View.Columns.Add(column9);

            Column column10 = new Column()
            {
                ColumnName = "MinimumLevel",
                DisplayName = "Minimum Level",
                ExportName = "Minimum Level",
                Field = "Int",
                Group = "Stock",
                IsEditable = false,
                SortDirection = "None",
                Width = 75,
                ColumnIndex = 9
            };
            inventoryRequestDto.View.Columns.Add(column10);

            Column column11 = new Column()
            {
                ColumnName = "Tracked",
                DisplayName = "Tracked",
                ExportName = "Tracked",
                Field = "Boolean",
                Group = "General",
                IsEditable = false,
                SortDirection = "None",
                Width = 75,
                ColumnIndex = 10
            };
            inventoryRequestDto.View.Columns.Add(column11);

            Column column12 = new Column()
            {
                ColumnName = "CreatedDate",
                DisplayName = "Created Date",
                ExportName = "Created Date",
                Field = "Date",
                Group = "General",
                IsEditable = false,
                Id = "071e2d08-816a-c72c-5f78-9147c8af1a2a",
                EditorArg = "DateEditor",
                SortDirection = "None",
                Width = 75,
                ColumnIndex = 11
            };
            inventoryRequestDto.View.Columns.Add(column12);

            Channel channel1 = new Channel()
            {
                Source = "SHOPIFY",
                SubSource = "www.messinahembry.com",
                SourceVersion = "",
                SourceType = "SHOPIFY",
                Width = 100,
                ChannelId = 0
            };
            inventoryRequestDto.View.Channels.Add(channel1);

            Channel channel2 = new Channel()
            {
                Source = "EBAY",
                SubSource = "EBAY1",
                SourceVersion = "",
                SourceType = "EBAY",
                Width = 100,
                ChannelId = 0
            };
            inventoryRequestDto.View.Channels.Add(channel2);

            InventoryItemResponseDto data = GetInventoryData(inventoryRequestDto);

            return data;
        }
        catch (Exception ex)
        {
            var systemErrorLog = new SystemLog()
            {
                ModuleName = "CreateShopifylisting",
                RequestHeader = "",
                RequestJson = "",
                ResponseJson = ex.InnerException.Message + " " + ex.Message,
                Status = "Create shopify listing Failed Catch Exception",
                IsError = true
            };

            _systemLogService.Create(systemErrorLog);
        }
        return null;
    }

    /// <summary>
    /// Get Inventory Data
    /// </summary>
    /// <param name="inventoryRequestDto"></param>
    /// <returns></returns>
    private InventoryItemResponseDto GetInventoryData(InventoryItemRequestDto inventoryRequestDto)
    {

        int entriesPerPage = 500;
        inventoryRequestDto.itemsCount = entriesPerPage;
        int totalPageToProcess = 1;

        LinnworksMacroBaseStatic
            .AuthorizeByApplication(
                Guid.Parse(_linnworkAppCredentialSettings.Token),
                Guid.Parse(_linnworkAppCredentialSettings.ApplicationId),
                Guid.Parse(_linnworkAppCredentialSettings.ApplicationSecret));

        var token = LinnworksMacroBaseStatic.authorized.Token.ToString();

        InventoryItemResponseDto inventoryItemList = new InventoryItemResponseDto();
        inventoryItemList.Items = new List<InventoryItem>();

        for (int i = 0; i < totalPageToProcess; i++)
        {
            string inventoryFilterJson = string.Empty;

            inventoryRequestDto.startIndex = totalPageToProcess;

            inventoryRequestDto.startIndex = i == 0 ? 1 : ((i * inventoryRequestDto.itemsCount) + 1);

            inventoryFilterJson = JsonConvert.SerializeObject(inventoryRequestDto);

            var jsonResult = RestHelper.SendShopifylisting("https://eu-ext.linnworks.net/api/Inventory/GetInventoryItems", inventoryFilterJson, token);

            if (jsonResult.StatusCode == HttpStatusCode.OK)
            {
                InventoryItemResponseDto inventoryItems = JsonConvert.DeserializeObject<InventoryItemResponseDto>(jsonResult.Content);

                if (inventoryItems != null && inventoryItems.Items.Count != 0)
                {
                    inventoryItemList.Items.AddRange(inventoryItems.Items);
                    if (totalPageToProcess == i + 1 && inventoryItems.TotalItems > entriesPerPage)
                    {
                        totalPageToProcess = (int)Math.Ceiling((double)inventoryItems.TotalItems / entriesPerPage);
                    }

                }
            }
        }
        return inventoryItemList;
    }


    /// <summary>
    /// Calculate week difference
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
    /// Create log entry
    /// </summary>
    /// <param name="moduleName"></param>
    /// <param name="status"></param>
    /// <param name="message"></param>
    /// <param name="requestJson"></param>
    /// <param name="errorResponse"></param>
    /// <param name="isError"></param>
    private void CreateLogEntry(string moduleName, string status, string message, string requestJson, string errorResponse, bool isError)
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
    /// Convert list to csv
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
    /// Upload csv content to ftp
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
        ShopifyPricingDiscounterCacheManager.ClearCache();
    }

    /// <summary>
    /// Get FTP Files
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetFTPFiles()
    {
        try
        {
            ShopifyPricingDiscounterDownloadFilesDto files = new();

            string host = "10.8.0.1";
            int port = 22;
            string username = "root";
            string password = "0eY5O_mK%6";
            string linnworkdirectory = "/var/apps/shopify-pricing-discounter/Linnworks";
            string ebaydirectory = "/var/apps/shopify-pricing-discounter/Shopify";

            using (var client = new SftpClient(host, port, username, password))
            {
                client.Connect();
                var linnworkfiles = client.ListDirectory(linnworkdirectory);
                var ebayfiles = client.ListDirectory(ebaydirectory);

                files = new ShopifyPricingDiscounterDownloadFilesDto
                {
                    LinnworkFiles = linnworkfiles
                        .Where(x => x.Name.Length > 3)
                        .OrderBy(x => x.LastAccessTime)
                        .Select(file => new Models.DTOs.FileInformation
                        {
                            FileName = file.Name,
                            FilePath = file.FullName
                        }).ToList(),

                    EbayFiles = ebayfiles
                        .Where(x => x.Name.Length > 3)
                        .OrderBy(x => x.LastAccessTime)
                        .Select(file => new Models.DTOs.FileInformation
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
                    return await new Result().SetDataAsync(stream.ToArray());
                }
            }
        }
        catch (Exception ex)
        {
            return await new Result().SetErrorAsync(ex.Message);
        }
    }
}
