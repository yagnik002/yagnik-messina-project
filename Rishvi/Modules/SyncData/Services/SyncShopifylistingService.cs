using LinnworksMacroHelpers;

using RestSharp;

using Rishvi.Modules.Core.Authorization;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.DatabaseForms.CacheManagers;
using Rishvi.Modules.ErrorLogs.Models;
using Rishvi.Modules.ErrorLogs.Services;
using Rishvi.Modules.ExcludeChannelConfigurations.Models;
using Rishvi.Modules.GeneralSetting.Models;
using Rishvi.Modules.StudioForms.Models;
using Rishvi.Modules.SyncData.Filters;
using Rishvi.Modules.SyncData.ListOrders;
using Rishvi.Modules.SyncData.Models;
using Rishvi.Modules.SyncData.Models.DTOs;

namespace Rishvi.Modules.SyncData.Services;

/// <summary>
/// Service for managing sync shopify and ebay listing
/// </summary>
public class SyncShopifylistingService : ISyncShopifylistingService
{
    private readonly LinnworkAppCredentialSettings _linnworkAppCredentialSettings;
    public readonly ISystemLogService _systemLogService;
    private readonly IRepository<ShopifyAndEbayListing> _repositoryShopifyAndEbayListing;
    private readonly IRepository<EbayTemplates> _ebayTemplateRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepository<ExcludeChannelConfig> _excludeChannelConfigRepository;
    private readonly IRepository<GeneralSettings> _generalsettingRepository;

    public SyncShopifylistingService(
        IRepository<GeneralSettings> generalsettingRepository,
        IRepository<EbayTemplates> ebayTemplateRepository,
        IRepository<ExcludeChannelConfig> excludeChannelConfigRepository,
        IUnitOfWork unitOfWork,
        IRepository<ShopifyAndEbayListing> repositoryShopifyAndEbayListing,
        IOptions<LinnworkAppCredentialSettings> linnworkAppCredential,
        ISystemLogService systemLogService)
    {
        _excludeChannelConfigRepository = excludeChannelConfigRepository;
        _repositoryShopifyAndEbayListing = repositoryShopifyAndEbayListing;
        _systemLogService = systemLogService;
        _linnworkAppCredentialSettings = linnworkAppCredential.Value;
        _unitOfWork = unitOfWork;
        _ebayTemplateRepository = ebayTemplateRepository;
        _generalsettingRepository = generalsettingRepository;
    }

    /// <summary>
    /// Create shopify listing
    /// </summary>
    /// <returns></returns>
    public async Task<Result> CreateShopifylisting()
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
                Channels = new List<Models.DTOs.Channel>(),
                IsSearchRequired = true,
                Filters = new List<Models.DTOs.Filter>(),
                Columns = new List<Models.DTOs.Column>()
            };

            Models.DTOs.Filter filter1 = new Models.DTOs.Filter()
            {
                Condition = "NotListed",
                ConditionDisplayName = "Not listed",
                Field = "Channel",
                FilterName = "Channel",
                Value = "",
                DisplayName = "SHOPIFY: www.messinahembry.com",
                FilterNameExact = new List<object>() {
                    "SHOPIFY",
                    "www.messinahembry.com",
                    "",
                    4,
                    "SHOPIFY"
            }
            };
            inventoryRequestDto.View.Filters.Add(filter1);

            Models.DTOs.Filter filter2 = new Models.DTOs.Filter()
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


            Models.DTOs.Column column2 = new Models.DTOs.Column()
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

            Models.DTOs.Column column3 = new Models.DTOs.Column()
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

            Models.DTOs.Column column4 = new Models.DTOs.Column()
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

            Models.DTOs.Column column5 = new Models.DTOs.Column()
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

            Models.DTOs.Column column6 = new Models.DTOs.Column()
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

            Models.DTOs.Column column7 = new Models.DTOs.Column()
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

            Models.DTOs.Column column8 = new Models.DTOs.Column()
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

            Models.DTOs.Column column9 = new Models.DTOs.Column()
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

            Models.DTOs.Column column10 = new Models.DTOs.Column()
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

            Models.DTOs.Column column11 = new Models.DTOs.Column()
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

            Models.DTOs.Column column12 = new Models.DTOs.Column()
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

            Models.DTOs.Channel channel1 = new Models.DTOs.Channel()
            {
                Source = "SHOPIFY",
                SubSource = "www.messinahembry.com",
                SourceVersion = "",
                SourceType = "SHOPIFY",
                Width = 100,
                ChannelId = 0
            };
            inventoryRequestDto.View.Channels.Add(channel1);

            Models.DTOs.Channel channel2 = new Models.DTOs.Channel()
            {
                Source = "EBAY",
                SubSource = "EBAY1",
                SourceVersion = "",
                SourceType = "EBAY",
                Width = 100,
                ChannelId = 0
            };
            inventoryRequestDto.View.Channels.Add(channel2);

            await GetInventoryData("CreateShopifylisting", inventoryRequestDto, null);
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

        return await new Result()
            .SetSuccessAsync("success");
    }

    /// <summary>
    /// Create ebay listing
    /// </summary>
    /// <returns></returns>
    public async Task<Result> CreateEbaylisting()
    {
        try
        {
            var systemErrorLog = new SystemLog()
            {
                ModuleName = "CreateEbaylisting Start",
                RequestHeader = "",
                RequestJson = "",
                ResponseJson = "",
                Status = "Success",
                IsError = false
            };

            _systemLogService.Create(systemErrorLog);

            var inventoryRequestDto = new EbayInventoryItemRequestDto()
            {
                startIndex = 1,
                itemsCount = 100,
                preloadChilds = false,
                isDownload = false,
                stockLocationIds = new List<string>() { "00000000-0000-0000-0000-000000000000" }
            };

            inventoryRequestDto.view = new ViewForEbay()
            {
                Id = "d913976d-1f10-4e1a-afcc-07d97cc415ea",
                Name = "listing",
                Source = "All",
                SubSource = "Show all",
                CountryCode = "All",
                CountryName = "All",
                Listing = "All",
                ShowOnlyChanged = false,
                IncludeProducts = "All",
                Filters = new List<Models.DTOs.FilterForEbay>(),
                Columns = new List<Models.DTOs.ColumnForEbay>(),
                Channels = new List<Models.DTOs.ChannelForEbay>(),
                IsSearchRequired = true,
                MerchantKey = "All"
            };

            Models.DTOs.FilterForEbay filter1 = new Models.DTOs.FilterForEbay()
            {
                Condition = "Greater",
                ConditionDisplayName = "Greater",
                Field = "Int",
                FilterName = "Available",
                Value = "0",
                DisplayName = "Available",
                FilterNameExact = null
            };
            inventoryRequestDto.view.Filters.Add(filter1);

            Models.DTOs.FilterForEbay filter2 = new Models.DTOs.FilterForEbay()
            {
                Condition = "NotListed",
                ConditionDisplayName = "Not listed",
                Field = "Channel",
                FilterName = "Channel",
                Value = "UK",
                DisplayName = "EBAY: EBAY1",
                FilterNameExact = new List<object>()
                {
                    "EBAY",
                    "EBAY1",
                    "",
                    1,
                    "EBAY"
                }
            };
            inventoryRequestDto.view.Filters.Add(filter2);

            Models.DTOs.FilterForEbay filter3 = new Models.DTOs.FilterForEbay()
            {
                FilterName = "General",
                DisplayName = "SKU / Title / Barcode",
                FilterNameExact = null,
                Field = "String",
                Condition = "Contains",
                ConditionDisplayName = "Contains",
                Value = ""
            };
            inventoryRequestDto.view.Filters.Add(filter3);

            Models.DTOs.ColumnForEbay column2 = new Models.DTOs.ColumnForEbay()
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
            inventoryRequestDto.view.Columns.Add(column2);

            Models.DTOs.ColumnForEbay column3 = new Models.DTOs.ColumnForEbay()
            {
                ColumnName = "Title",
                DisplayName = "Title",
                ExportName = "Title",
                Field = "String",
                Group = "General",
                IsEditable = false,
                SortDirection = "None",
                Width = 376,
                ColumnIndex = 2
            };
            inventoryRequestDto.view.Columns.Add(column3);

            Models.DTOs.ColumnForEbay column4 = new Models.DTOs.ColumnForEbay()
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
            inventoryRequestDto.view.Columns.Add(column4);

            Models.DTOs.ColumnForEbay column5 = new Models.DTOs.ColumnForEbay()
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
            inventoryRequestDto.view.Columns.Add(column5);

            Models.DTOs.ColumnForEbay column6 = new Models.DTOs.ColumnForEbay()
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
            inventoryRequestDto.view.Columns.Add(column6);

            Models.DTOs.ColumnForEbay column7 = new Models.DTOs.ColumnForEbay()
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
            inventoryRequestDto.view.Columns.Add(column7);

            Models.DTOs.ColumnForEbay column8 = new Models.DTOs.ColumnForEbay()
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
            inventoryRequestDto.view.Columns.Add(column8);

            Models.DTOs.ColumnForEbay column9 = new Models.DTOs.ColumnForEbay()
            {
                ColumnName = "Available",
                DisplayName = "Available",
                ExportName = "Available",
                Field = "Int",
                Group = "Stock",
                IsEditable = false,
                SortDirection = "Ascending",
                Width = 75,
                ColumnIndex = 8
            };
            inventoryRequestDto.view.Columns.Add(column9);

            Models.DTOs.ColumnForEbay column10 = new Models.DTOs.ColumnForEbay()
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
            inventoryRequestDto.view.Columns.Add(column10);

            Models.DTOs.ColumnForEbay column11 = new Models.DTOs.ColumnForEbay()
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
            inventoryRequestDto.view.Columns.Add(column11);

            Models.DTOs.ColumnForEbay column12 = new Models.DTOs.ColumnForEbay()
            {
                ColumnName = "CreatedDate",
                DisplayName = "Created Date",
                ExportName = "Created Date",
                Field = "Date",
                Group = "General",
                IsEditable = false,
                //    Id = "071e2d08-816a-c72c-5f78-9147c8af1a2a",
                //  EditorArg = "DateEditor",
                SortDirection = "None",
                Width = 108,
                ColumnIndex = 11
            };
            inventoryRequestDto.view.Columns.Add(column12);

            Models.DTOs.ColumnForEbay column13 = new Models.DTOs.ColumnForEbay()
            {
                ColumnName = "ModifiedDate",
                DisplayName = "Modified Date",
                ExportName = "Modified Date",
                Field = "Date",
                Group = "General",
                IsEditable = false,
                //    Id = "071e2d08-816a-c72c-5f78-9147c8af1a2a",
                //  EditorArg = "DateEditor",
                SortDirection = "None",
                Width = 108,
                ColumnIndex = 12
            };
            inventoryRequestDto.view.Columns.Add(column13);

            Models.DTOs.ChannelForEbay channel1 = new Models.DTOs.ChannelForEbay()
            {
                Source = "SHOPIFY",
                SubSource = "www.messinahembry.com",
                SourceVersion = "",
                SourceType = "SHOPIFY",
                Width = 100,
                ChannelId = 0,
                ColumnIndex = 1
            };
            inventoryRequestDto.view.Channels.Add(channel1);

            Models.DTOs.ChannelForEbay channel2 = new Models.DTOs.ChannelForEbay()
            {
                Source = "EBAY",
                SubSource = "EBAY1",
                SourceVersion = "",
                SourceType = "EBAY",
                Width = 100,
                ColumnIndex = 2,
                ChannelId = 0
            };
            inventoryRequestDto.view.Channels.Add(channel2);

            await GetInventoryData("CreateEbaylisting", null, inventoryRequestDto);
        }
        catch (Exception ex)
        {
            var systemErrorLog = new SystemLog()
            {
                ModuleName = "CreateEbaylisting",
                RequestHeader = "",
                RequestJson = "",
                ResponseJson = ex.InnerException.Message + " " + ex.Message,
                Status = "Create ebay listing Failed Catch Exception",
                IsError = true
            };

            _systemLogService.Create(systemErrorLog);
        }
        return await new Result()
            .SetSuccessAsync("success");
    }

    /// <summary>
    /// Get inventory data
    /// </summary>
    /// <param name="moduleName"></param>
    /// <param name="inventoryRequestDto"></param>
    /// <param name="ebayInventoryItemRequestDto"></param>
    /// <returns></returns>
    private async Task GetInventoryData(
        string moduleName,
        InventoryItemRequestDto inventoryRequestDto,
        EbayInventoryItemRequestDto ebayInventoryItemRequestDto)
    {

        int entriesPerPage = 500;
        bool isShopify = moduleName == "CreateShopifylisting";

        if (isShopify)
            inventoryRequestDto.itemsCount = entriesPerPage;
        else
            ebayInventoryItemRequestDto.itemsCount = entriesPerPage;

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

            if (isShopify)
            {
                inventoryRequestDto.startIndex = i == 0 ? 1 : ((i * inventoryRequestDto.itemsCount) + 1);
                inventoryFilterJson = JsonConvert.SerializeObject(inventoryRequestDto);
            }
            else
            {
                ebayInventoryItemRequestDto.startIndex = i == 0 ? 1 : ((i * ebayInventoryItemRequestDto.itemsCount) + 1);
                inventoryFilterJson = JsonConvert.SerializeObject(ebayInventoryItemRequestDto);
            }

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

        CretateTemplateResponseDto cretateTemplateResponse;
        int processItemCount = 10;

        string[] allSKU = _excludeChannelConfigRepository
            .AsNoTracking()
            .Where(x => x.IsActive)
            .Select(x => x.ExcludeCharacter)
            .ToArray();

        allSKU = allSKU.Select(s => s.ToUpperInvariant()).ToArray();

        if (isShopify)
            inventoryItemList.Items = inventoryItemList.Items
                .Where(x => x.Channels.Shopifywwwmessinahembrycom == null)
                .ToList();
        else
            inventoryItemList.Items = inventoryItemList.Items
                .Where(x => x.Channels.EBAY1 == null)
                .ToList();

        int listingDays = 3;

        var days = _generalsettingRepository
            .AsNoTracking()
            .FirstOrDefault(w => w.IsActive && w.Key.ToLower() == "EBAY_SHOPIFY_LISTING_DAYS");

        if (days != null && !string.IsNullOrEmpty(days.Value))
        {
            listingDays = Convert.ToInt32(days.Value);
        }
        var excludedSKU = inventoryItemList.Items
            .Where(x => x.SKU.ToUpperInvariant().Contains(allSKU) &&
                x.Available > 0 && DateTime.Now.Date.AddDays(-1 * listingDays) >= x.CreatedDate.Date)
            .ToList();

        if (excludedSKU != null && excludedSKU.Count != 0)
        {
            foreach (var item in excludedSKU)
            {
                var result = _repositoryShopifyAndEbayListing
                    .AsNoTracking()
                    .FirstOrDefault(x => x.SKU.ToUpper() == item.SKU.ToUpper() && (x.ShopifyStatus.Equals(ProcessTypeEnum.EXCLUDED) || x.EbayStatus.Equals(ProcessTypeEnum.EXCLUDED)));

                if (result == null)
                {
                    _repositoryShopifyAndEbayListing.Add(new ShopifyAndEbayListing()
                    {
                        ItemID = item.IntId,
                        SKU = item.SKU,
                        Quantity = item.Available,
                        ShopifyStatus = isShopify ? ProcessTypeEnum.EXCLUDED : ProcessTypeEnum.NOTPROCESSED,
                        EbayStatus = !isShopify ? ProcessTypeEnum.EXCLUDED : ProcessTypeEnum.NOTPROCESSED,
                        Title = item.Title,
                        ShopifyErrorMsg = string.Empty,
                        EbayErrorMsg = string.Empty,
                        ShopifyCreatedAt = isShopify ? DateTime.Now : null,
                        EbayCreatedAt = !isShopify ? DateTime.Now : null
                    });
                }
                else
                {
                    if (isShopify && result.ShopifyStatus != ProcessTypeEnum.EXCLUDED)
                    {
                        result.ShopifyStatus = ProcessTypeEnum.EXCLUDED;
                        result.ShopifyCreatedAt = DateTime.Now;

                        _repositoryShopifyAndEbayListing.Update(result);
                    }
                    else if (!isShopify && result.EbayStatus != ProcessTypeEnum.EXCLUDED)
                    {
                        result.EbayStatus = ProcessTypeEnum.EXCLUDED;
                        result.EbayCreatedAt = DateTime.Now;

                        _repositoryShopifyAndEbayListing.Update(result);
                    }
                }
            }
            _unitOfWork.Commit();

            ClearCache();
        }

        inventoryItemList.Items = inventoryItemList.Items
            .Where(x => !x.SKU.ToUpperInvariant().Contains(allSKU)
                && x.Available > 0 && DateTime.Now.Date.AddDays(-3) >= x.CreatedDate.Date)
            .ToList();

        if (inventoryItemList.Items.Count != 0)
        {
            string[] skuList = inventoryItemList.Items
                .Select(s => s.SKU)
                .ToArray();

            skuList = skuList.Select(s => s.ToUpperInvariant()).ToArray();

            string[] result = _repositoryShopifyAndEbayListing
                .AsNoTracking()
                .Where(x => isShopify
                    ? (skuList.Contains(x.SKU) && (x.ShopifyStatus.Equals(ProcessTypeEnum.PROCESSED) || x.ShopifyStatus.Equals(ProcessTypeEnum.FAILED)))
                    : (skuList.Contains(x.SKU) && (x.EbayStatus.Equals(ProcessTypeEnum.PROCESSED) || x.EbayStatus.Equals(ProcessTypeEnum.FAILED))))
                .Select(x => x.SKU)
                .ToArray();

            result = result.Select(s => s.ToUpperInvariant()).ToArray();

            inventoryItemList.Items = inventoryItemList.Items.Where(x => !x.SKU.ToUpperInvariant().Contains(result)).ToList();
        }

        int shopifyCount = 30;
        int ebayCount = 50;

        if (isShopify)
        {
            var data = _generalsettingRepository
                .AsNoTracking()
                .FirstOrDefault(w => w.IsActive && w.Key.ToLower() == "SHOPFIY_LISTING_ITEM_COUNT");

            if (data != null && !string.IsNullOrEmpty(data.Value))
            {
                shopifyCount = Convert.ToInt32(data.Value);
            }
        }
        else
        {
            var data = _generalsettingRepository
                .AsNoTracking()
                .FirstOrDefault(w => w.IsActive && w.Key.ToLower() == "EBAY_LISTING_ITEM_COUNT");

            if (data != null && !string.IsNullOrEmpty(data.Value))
            {
                ebayCount = Convert.ToInt32(data.Value);
            }
        }

        inventoryItemList.Items = inventoryItemList.Items.Take(isShopify ? shopifyCount : ebayCount).ToList();

        int listingPages = (int)Math.Ceiling((double)inventoryItemList.Items.Count / processItemCount);

        for (int j = 1; j <= listingPages; j++)
        {
            var skip = j == 1 ? 0 : ((j - 1) * processItemCount);
            var processItems = inventoryItemList.Items.Skip(skip).Take(processItemCount).ToList();

            if (isShopify)
                cretateTemplateResponse = await CretateTemplateForShopify(processItems, token);
            else
            {
                cretateTemplateResponse = await CretateTemplateForEbay(processItems, token);
            }

            if (cretateTemplateResponse != null && cretateTemplateResponse.AllCreatedIds.Count != 0 && isShopify)
            {
                await ProcessTemplateForShopify(cretateTemplateResponse,token, isShopify);
            }
        }
    }

    private async Task<CretateTemplateResponseDto> CretateTemplateForShopify(
        List<InventoryItem> items,
        string token)
    {
        CretateTemplateRequestDto cretateTemplateRequestDto = new CretateTemplateRequestDto();
        cretateTemplateRequestDto.request = new Request();
        cretateTemplateRequestDto.request.ChannelType = 1;
        cretateTemplateRequestDto.request.ChannelName = "SHOPIFY";
        cretateTemplateRequestDto.request.Parameters = new Parameters();
        cretateTemplateRequestDto.request.Parameters.Token = "00000000-0000-0000-0000-000000000000";
        cretateTemplateRequestDto.request.Parameters.InventoryItemIds = new List<string>();
        foreach (var item in items)
        {
            if (item.Available > 0 && DateTime.Now.Date.AddDays(-3) >= item.CreatedDate.Date)
                cretateTemplateRequestDto.request.Parameters.InventoryItemIds.Add(item.Id);
        }
        cretateTemplateRequestDto.request.Parameters.ChannelId = 2;
        cretateTemplateRequestDto.request.PaginationParameters = new PaginationParameters();
        cretateTemplateRequestDto.request.PaginationParameters.PageNumber = 1;
        cretateTemplateRequestDto.request.PaginationParameters.EntriesPerPage = cretateTemplateRequestDto.request.Parameters.InventoryItemIds.Count;
        cretateTemplateRequestDto.request.ConfiguratorId = 2;

        return await CallCretateTemplateApi(items, token, cretateTemplateRequestDto);
    }

    private async Task<CretateTemplateResponseDto> CretateTemplateForEbay(
        List<InventoryItem> items,
        string token
        )
    {

        EbayCreateTemplete ebayParameters = new EbayCreateTemplete();

        foreach (var item in items)
        {
            if (item.Available > 0 && DateTime.Now.Date.AddDays(-3) >= item.CreatedDate.Date)
                ebayParameters.parameters.InventoryItemIds.Add(item.Id);
        }

        ebayParameters.parameters.Source = "Ebay";
        ebayParameters.parameters.SubSource = "Ebay1";
        ebayParameters.parameters.ConfigId = "7d5deb8c-970a-4167-9d60-4b5dd46e94df";
        ebayParameters.parameters.Token = "00000000-0000-0000-0000-000000000000";
        ebayParameters.parameters.TemplatesType = "Simple";
        return await CallCreateEbayTemplateApi(items, token, ebayParameters);

    }

    private static async Task<CretateTemplateResponseDto> CallCretateTemplateApi(
        List<InventoryItem> items,
        string token,
        CretateTemplateRequestDto cretateTemplateRequestDto)
    {
        var inventoryFilterJson = JsonConvert.SerializeObject(cretateTemplateRequestDto);

        var jsonResult = RestHelper.SendShopifylisting("https://eu-ext.linnworks.net/api/GenericListings/CreateTemplates", inventoryFilterJson, token);

        if (jsonResult.StatusCode == HttpStatusCode.OK)
        {
            var returnData = JsonConvert.DeserializeObject<CretateTemplateResponseDto>(jsonResult.Content);

            foreach (var data in returnData.TemplatesInfo)
            {
                var AvailableRec = items.FirstOrDefault(x => x.SKU.ToLower() == data.Info.SKU.Value.ToLower());
                if (AvailableRec != null)
                {
                    data.Available = AvailableRec.Available;
                }
            }
            return returnData;
        }
        return null;
    }

    /// <summary>
    /// Call create ebay template api
    /// </summary>
    /// <param name="items"></param>
    /// <param name="token"></param>
    /// <param name="ebayParameters"></param>
    /// <param name="moduleName"></param>
    /// <returns></returns>
    private async Task<CretateTemplateResponseDto> CallCreateEbayTemplateApi(
        List<InventoryItem> items,
        string token,
        EbayCreateTemplete ebayParameters
        )
    {
        var inventoryFilterJson = JsonConvert.SerializeObject(ebayParameters);

        var jsonResult = RestHelper.SendShopifylisting("https://eu-ext.linnworks.net/api/Listings/CreateEbayTemplates", inventoryFilterJson, token);

        var systemErrorLog2 = new SystemLog()
        {
            ModuleName = "CretateTemplateForEbay",
            RequestHeader = string.Join(",", items.Select(m => Convert.ToString(m.Channels?.EBAY1?.Templates?.Count))),
            RequestJson = string.Join(",", items.Select(m => m.SKU)),
            ResponseJson = string.Join(",", items.Select(m => Convert.ToString(m.Channels?.EBAY1?.FilteredListingCount))),
            Message = "Ebay Template Created",
            Status = "",
            IsError = false
        };

        _systemLogService.Create(systemErrorLog2);

        if (jsonResult.StatusCode == HttpStatusCode.OK)
        {
            var ebayListingResponseDtoRoot = JsonConvert.DeserializeObject<EbayListingResponseDtoRoot>(jsonResult.Content);

            Thread.Sleep(2000);

            bool isEnding = await EbayListingResponse(items, ebayListingResponseDtoRoot.Items, "CREATING", token);

            systemErrorLog2 = new SystemLog()
            {
                ModuleName = "CretateTemplateForEbay",
                RequestHeader = string.Join(",", items.Select(m => Convert.ToString(m.Channels?.EBAY1?.Templates?.Count))),
                RequestJson = string.Join(",", items.Select(m => m.SKU)),
                ResponseJson = string.Join(",", items.Select(m => Convert.ToString(m.Channels?.EBAY1?.FilteredListingCount))),
                Message = "Listing Created",
                Status = "",
                IsError = false
            };

            _systemLogService.Create(systemErrorLog2);

            return null;
        }
        return null;
    }

    /// <summary>
    /// Ebay listing response
    /// </summary>
    /// <param name="items"></param>
    /// <param name="ebayListingResponseDtos"></param>
    /// <param name="status"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    private async Task<bool> EbayListingResponse(
        List<InventoryItem> items,
        List<EbayListingResponseDto> ebayListingResponseDtos,
        string status,
        string token)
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
        if (response.StatusCode == HttpStatusCode.NoContent)
        {
            foreach (var tempInfo in items)
            {
                var result = _repositoryShopifyAndEbayListing
                    .AsNoTracking()
                    .FirstOrDefault(x => x.SKU.ToUpper() == tempInfo.SKU.ToUpper());

                if (result != null)
                {
                    result.EbayStatus = ProcessTypeEnum.PROCESSED;
                    result.EbayCreatedAt = DateTime.Now;
                    result.IsEbayCreateTemplate = true;

                    _repositoryShopifyAndEbayListing.Update(result);
                }
                else
                {
                    _repositoryShopifyAndEbayListing.Add(new ShopifyAndEbayListing()
                    {
                        ItemID = tempInfo.IntId,
                        SKU = tempInfo.SKU,
                        Quantity = tempInfo.Available,
                        ShopifyStatus = ProcessTypeEnum.NOTPROCESSED,
                        EbayStatus = ProcessTypeEnum.PROCESSED,
                        Title = tempInfo.Title,
                        ShopifyErrorMsg = string.Empty,
                        EbayErrorMsg = string.Empty,
                        ShopifyCreatedAt = null,
                        EbayCreatedAt = DateTime.Now,
                        IsShopifyCreateTemplate = false,
                        IsEbayCreateTemplate = true
                    });
                }
            }

            _unitOfWork.Commit();

            ClearCache();

            return true;
        }
        return false;
    }

    /// <summary>
    /// Process template for shopify
    /// </summary>
    /// <param name="cretateTemplateResponse"></param>
    /// <param name="moduleName"></param>
    /// <param name="token"></param>
    /// <param name="isShopify"></param>
    /// <returns></returns>
    private async Task<bool> ProcessTemplateForShopify(
        CretateTemplateResponseDto cretateTemplateResponse,

        string token,
        bool isShopify)
    {
        ProcessTemplateRequestDto processTemplateRequestDto = new ProcessTemplateRequestDto();
        processTemplateRequestDto.request = new RequestTemmpleteProcess();
        processTemplateRequestDto.request.ChannelType = "Shopify";
        processTemplateRequestDto.request.ChannelName = "SHOPIFY";
        processTemplateRequestDto.request.TemplateRequests = new List<TemplateRequest>();

        foreach (var temp in cretateTemplateResponse.TemplatesInfo)
        {
            if (temp.Info.SKU.Errors.Count == 0)
            {
                processTemplateRequestDto.request.TemplateRequests.Add(new TemplateRequest()
                {
                    TemplateId = temp.Info.Id.Value,
                    Action = "Create"
                });
            }
        }

        return await CallProcessTemplateApi(processTemplateRequestDto, cretateTemplateResponse, isShopify, token);
    }

    /// <summary>
    /// Call process template api
    /// </summary>
    /// <param name="processTemplateRequestDto"></param>
    /// <param name="cretateTemplateResponse"></param>
    /// <param name="isShopify"></param>
    /// <param name="token"></param>
    /// <param name="moduleName"></param>
    /// <returns></returns>
    private async Task<bool> CallProcessTemplateApi(
        ProcessTemplateRequestDto processTemplateRequestDto,
        CretateTemplateResponseDto cretateTemplateResponse,
        bool isShopify,
        string token)
    {
        var processTemplateFilterJson = JsonConvert.SerializeObject(processTemplateRequestDto);

        Thread.Sleep(2000);

        var jsonResult = RestHelper.SendShopifylisting("https://eu-ext.linnworks.net/api/GenericListings/ProcessTemplates", processTemplateFilterJson, token);
        if (jsonResult.StatusCode == HttpStatusCode.OK)
        {
            foreach (var tempInfo in cretateTemplateResponse.TemplatesInfo)
            {
                var result = _repositoryShopifyAndEbayListing
                    .AsNoTracking()
                    .FirstOrDefault(x => x.SKU.ToUpper() == tempInfo.Info.SKU.Value.ToUpper());

                if (result != null)
                {
                    if (isShopify)
                    {
                        result.ShopifyStatus = ProcessTypeEnum.PROCESSED;
                        result.ShopifyCreatedAt = DateTime.Now;
                        result.IsShopifyCreateTemplate = true;
                    }
                    else
                    {
                        result.EbayStatus = ProcessTypeEnum.PROCESSED;
                        result.EbayCreatedAt = DateTime.Now;
                        result.IsEbayCreateTemplate = true;
                    }
                    _repositoryShopifyAndEbayListing.Update(result);
                }
                else
                {
                    _repositoryShopifyAndEbayListing.Add(new ShopifyAndEbayListing()
                    {
                        ItemID = tempInfo.Info.Id.Value,
                        SKU = tempInfo.Info.SKU.Value,
                        Quantity = tempInfo.Available,
                        ShopifyStatus = isShopify ? ProcessTypeEnum.PROCESSED : ProcessTypeEnum.NOTPROCESSED,
                        EbayStatus = !isShopify ? ProcessTypeEnum.PROCESSED : ProcessTypeEnum.NOTPROCESSED,
                        Title = tempInfo.Info.Title.Value,
                        ShopifyErrorMsg = string.Empty,
                        EbayErrorMsg = string.Empty,
                        ShopifyCreatedAt = isShopify ? DateTime.Now : null,
                        EbayCreatedAt = !isShopify ? DateTime.Now : null,
                        IsShopifyCreateTemplate = isShopify,
                        IsEbayCreateTemplate = !isShopify
                    });
                }
            }

            _unitOfWork.Commit();

            ClearCache();

            return true;
        }
        else
        {
            foreach (var tempInfo in cretateTemplateResponse.TemplatesInfo)
            {
                var result = _repositoryShopifyAndEbayListing
                    .AsNoTracking()
                    .FirstOrDefault(x => x.SKU.ToUpper() == tempInfo.Info.SKU.Value.ToUpper());

                if (result != null)
                {
                    if (isShopify)
                    {
                        result.ShopifyStatus = ProcessTypeEnum.FAILED;
                        result.ShopifyErrorMsg = jsonResult.Content;
                        result.ShopifyCreatedAt = DateTime.Now;
                        result.IsShopifyCreateTemplate = false;
                    }
                    else
                    {
                        result.EbayStatus = ProcessTypeEnum.FAILED;
                        result.EbayErrorMsg = jsonResult.Content;
                        result.EbayCreatedAt = DateTime.Now;
                        result.IsEbayCreateTemplate = false;
                    }
                    _repositoryShopifyAndEbayListing.Update(result);
                }
                else
                {
                    _repositoryShopifyAndEbayListing.Add(new ShopifyAndEbayListing()
                    {
                        ItemID = tempInfo.Info.Id.Value,
                        SKU = tempInfo.Info.SKU.Value,
                        Quantity = tempInfo.Available,
                        ShopifyStatus = isShopify ? ProcessTypeEnum.FAILED : ProcessTypeEnum.NOTPROCESSED,
                        EbayStatus = !isShopify ? ProcessTypeEnum.FAILED : ProcessTypeEnum.NOTPROCESSED,
                        Title = tempInfo.Info.Title.Value,
                        ShopifyErrorMsg = isShopify ? jsonResult.Content : string.Empty,
                        EbayErrorMsg = !isShopify ? jsonResult.Content : string.Empty,
                        ShopifyCreatedAt = isShopify ? DateTime.Now : null,
                        EbayCreatedAt = !isShopify ? DateTime.Now : null,
                        IsShopifyCreateTemplate = false,
                        IsEbayCreateTemplate = false
                    });
                }
            }

            _unitOfWork.Commit();

            ClearCache();
        }
        return false;
    }

    /// <summary>
    /// Clear cache
    /// </summary>
    private static void ClearCache()
    {
        DatabaseFormCacheManager.ClearCache();
    }

    /// <summary>
    /// Get shopify and ebay listing
    /// </summary>
    /// <param name="filterDto"></param>
    /// <returns></returns>
    public async Task<Result> GetShopifyAndEbayListingAsync(ShopifyAndEbayListingFilterDto filterDto)
    {
        var filter = filterDto ?? new ShopifyAndEbayListingFilterDto();

        var query = _repositoryShopifyAndEbayListing
            .AsNoTracking()
            .Where(x => filter.ListingType == ListingTypeEnum.SHOPIFY
                ? (x.ShopifyStatus == filter.ListingStatus)
                : (x.EbayStatus == filter.ListingStatus))
            .Select(s => new ShopifyAndEbayListingDto()
            {
                Id = s.Id,
                ItemID = s.ItemID,
                SKU = s.SKU,
                Title = s.Title,
                ListingStatus = filter.ListingType == ListingTypeEnum.SHOPIFY ? s.ShopifyStatus : s.EbayStatus,
                Quantity = s.Quantity,
                ErrorMsg = filter.ListingType == ListingTypeEnum.SHOPIFY ? s.ShopifyErrorMsg : s.EbayErrorMsg,
                CreatedAt = filter.ListingType == ListingTypeEnum.SHOPIFY ? s.ShopifyCreatedAt : s.EbayCreatedAt
            });

        query = new ShopifyAndEbayListingFilters(query, filter)
            .FilteredQuery();
        query = new ShopifyAndEbayListingOrder(query, filter)
            .OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size).ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Get deleted ebay listing
    /// </summary>
    /// <param name="filterDto"></param>
    /// <returns></returns>
    public async Task<Result> DeletedEbayListingAsync(DeleteTemplateRequestDto filterDto)
    {
        var filter = filterDto ?? new DeleteTemplateRequestDto();

        var query = _ebayTemplateRepository
            .AsNoTracking()
            .Where(x => x.IsDeleted)
            .Select(s => new DeleteEbayListingDto()
            {
                Id = s.Id,
                SKU = s.SKU,
                Title = s.Title,
                ErrorMsg = s.ErrorMessage,
                DeletedAt = s.DeletedAt
            });

        query = new DeleteEbayListingFilters(query, filter)
            .FilteredQuery();
        query = new DeleteEbayListingOrder(query, filter)
            .OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size)
            .ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Ebay end and relist
    /// </summary>
    /// <param name="filterDto"></param>
    /// <returns></returns>
    public async Task<Result> EbayEndAndRelistAsync(EbayEndAndRelistRequestDto filterDto)
    {
        var filter = filterDto ?? new EbayEndAndRelistRequestDto();

        var query = _ebayTemplateRepository
            .AsNoTracking()
            .Where(x => x.IsRelist)
            .Select(s => new EbayEndAndRelistDto()
            {
                Id = s.Id,
                SKU = s.SKU,
                Title = s.Title,
                ReListStatus = s.ReListStatus,
                EndListStatus = s.EndListStatus,
                ReListAt = s.ReListAt

            });

        query = new EbayEndAndRelistFilters(query, filter)
            .FilteredQuery();
        query = new EbayEndAndRelistOrder(query, filter)
            .OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size)
            .ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Get ebay listing
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetProcessTypeDropdown()
    {

        var processTypeData = (
            from ProcessTypeEnum e in Enum.GetValues(typeof(ProcessTypeEnum))
            select new IdNameIntDto()
            {
                Id = e.ToInt32(),
                Name = e.ToString()
            });

        return await new Result()
            .SetDataAsync(processTypeData);
    }

    /// <summary>
    /// Get listing type dropdown
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetListingTypeDropdown()
    {

        var listingTypeData = (
            from ListingTypeEnum e in Enum.GetValues(typeof(ListingTypeEnum))
            select new IdNameIntDto()
            {
                Id = e.ToInt32(),
                Name = e.ToString()
            });

        return await new Result()
            .SetDataAsync(listingTypeData);
    }

    /// <summary>
    /// Get today processed shopify and ebay count
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetTodayProcessedShopifyAndEbayCount()
    {
        ShopifyAndEbayCount shopifyAndEbayCount = new ShopifyAndEbayCount();

        shopifyAndEbayCount.Shopify = await _repositoryShopifyAndEbayListing
            .AsNoTracking()
            .Where(x => x.ShopifyStatus == ProcessTypeEnum.PROCESSED
                  && x.ShopifyCreatedAt.HasValue && x.ShopifyCreatedAt.Value.Date == DateTime.Now.Date).CountAsync();

        shopifyAndEbayCount.Ebay = await _repositoryShopifyAndEbayListing
            .AsNoTracking()
           .Where(x => x.EbayStatus == ProcessTypeEnum.PROCESSED
                 && x.EbayCreatedAt.HasValue && x.EbayCreatedAt.Value.Date == DateTime.Now.Date).CountAsync();

        return await new Result()
            .SetDataAsync(shopifyAndEbayCount);
    }
}
