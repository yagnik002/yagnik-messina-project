using LinnworksMacroHelpers;

using Rishvi.Modules.BrandLookupPercentages.Models;
using Rishvi.Modules.Core.Authorization;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.ErrorLogs.Models;
using Rishvi.Modules.ErrorLogs.Services;
using Rishvi.Modules.SyncData.Models.DTOs;

using System.Data.Common;

namespace Rishvi.Modules.SyncData.Services;

/// <summary>
/// Service responsible for managing Price Sold.
/// </summary>
public class PriceSoldSyncService : IPriceSoldSyncService
{
    private readonly ISystemLogService _systemLogService;
    private readonly LinnworkAppCredentialSettings _linnworkAppCredentialSettings;
    private readonly IRepository<PriceSuggestorLog> _priceSuggestorLogRepository;
    private readonly IUnitOfWork _unitOfWork;
    private SqlContext _context { get; }

    public PriceSoldSyncService(
        SqlContext context,
        ISystemLogService systemLogService,
        IRepository<PriceSuggestorLog> priceSuggestorLogRepository,
        IUnitOfWork unitOfWork,
        IOptions<LinnworkAppCredentialSettings> linnworkAppCredentialSettings)
    {
        _context = context;
        _systemLogService = systemLogService;
        _priceSuggestorLogRepository = priceSuggestorLogRepository;
        _unitOfWork = unitOfWork;
        _linnworkAppCredentialSettings = linnworkAppCredentialSettings.Value;
    }

    /// <summary>
    /// Sync price sold
    /// </summary>
    /// <returns></returns>
    public async Task<Result> SyncPriceSold()
    {
        LinnworksMacroBaseStatic
            .AuthorizeByApplication(
                Guid.Parse(_linnworkAppCredentialSettings.Token),
                Guid.Parse(_linnworkAppCredentialSettings.ApplicationId),
                Guid.Parse(_linnworkAppCredentialSettings.ApplicationSecret));

        var token = LinnworksMacroBaseStatic.authorized.Token.ToString();

        var jsondto = new JsonDto();

        jsondto.Script = @"SELECT
                                --oi.fkStockItemId_processed AS StockItemId,
                                --si.ItemNumber,
                                sep_Brand.ProperyValue AS Brand,
                                sep_eBayCat.ProperyValue AS EbayCategory,
                                --CONCAT(sep_Brand.ProperyValue, '|', sep_eBayCat.ProperyValue) AS [BrandEbayCategory],
                                AVG(oi.fPricePerUnit) AS AvgPriceSold,
                                MIN(oi.fPricePerUnit) AS MinPriceSold,
                                MAX(oi.fPricePerUnit) AS MaxPriceSold,
                                COUNT(oi.fkStockItemId_processed) AS Orders,
                                SUM(oi.nQty) AS Soldunits,
                                SUM(oi.fPricePerUnit) AS TotalSalesValue
                                FROM OrderItem oi
                                INNER JOIN StockItem si 
                                        ON si.pkStockItemID = oi.fkStockItemId_processed 
                                        AND si.IsArchived = '0' 
                                        AND si.bLogicalDelete = '0'
                                INNER JOIN StockItem_ExtendedProperties sep_Brand
                                        ON sep_Brand.fkStockItemId = si.pkStockItemID AND sep_Brand.ProperyName = 'Brand'
                                INNER JOIN StockItem_ExtendedProperties sep_eBayCat
                                ON sep_eBayCat.fkStockItemId = si.pkStockItemID AND sep_eBayCat.ProperyName = 'eBay Category ID'
                                GROUP BY sep_Brand.ProperyValue, sep_eBayCat.ProperyValue 
                                --oi.fkStockItemId_processed,
                                --si.ItemNumber,
                                --CONCAT(sep_Brand.ProperyValue, '|', sep_eBayCat.ProperyValue)";

        var jsonQuery = JsonConvert.SerializeObject(jsondto);
        var restResult = RestHelper.Send(jsonQuery, token);

        if (restResult.StatusCode == HttpStatusCode.OK)
        {
            try
            {
                var itemDto = JsonConvert.DeserializeObject<PriceSoldResponseDto>(restResult.Content);

                for (int i = 0; i < itemDto.Results.Length;)
                {
                    var priceSoldList = itemDto.Results.Skip(i).Take(2000).ToList();

                    DbCommand cmd = _context
                        .LoadStoredProc("sp_InsertPriceSoldSuggestion")
                        .WithSqlParam("json", JsonConvert.SerializeObject(priceSoldList));

                    var insertresult = DbHelper.ExecuteStoredProc<dynamic>(cmd).ToList();

                    i = i + 2000;
                }

                var priceSuggestorLog = new PriceSuggestorLog()
                {
                    Name = "Sync Sold Price",
                    Description = "Sold Price Sync Successfully.",
                    Status = "Success",
                    NextExecutionDate = DateTime.UtcNow.AddMonths(1)
                };

                _priceSuggestorLogRepository.Add(priceSuggestorLog);
                _unitOfWork.Commit();
            }
            catch (Exception ex)
            {
                var systemErrorLog = new SystemLog()
                {
                    ModuleName = "SyncPriceSold",
                    RequestHeader = "",
                    RequestJson = "",
                    ResponseJson = ex.InnerException.Message + " " + ex.Message,
                    Status = "PriceSold Sync Failed Catch Exception",
                    IsError = true
                };

                _systemLogService.Create(systemErrorLog);
            }
        }
        else
        {
            var priceSuggestorLog = new PriceSuggestorLog()
            {
                Name = "Sync Sold Price",
                Description = "Sold Price Sync Failed Due to Custom Script Query Failed.",
                Status = "Failed",
                NextExecutionDate = DateTime.UtcNow.AddMonths(1)
            };

            _priceSuggestorLogRepository.Add(priceSuggestorLog);
            _unitOfWork.Commit();

            var systemFailedLog = new SystemLog()
            {
                ModuleName = "SyncPriceSold",
                RequestHeader = "",
                RequestJson = "",
                ResponseJson = null,
                Status = "PriceSold Custom Script Query Failed",
                IsError = true
            };

            _systemLogService.Create(systemFailedLog);
        }

        return await new Result().SetSuccessAsync("success");
    }

    /// <summary>
    /// Sync price retail
    /// </summary>
    /// <returns></returns>
    public async Task<Result> SyncPriceRetail()
    {
        LinnworksMacroBaseStatic
            .AuthorizeByApplication(
                Guid.Parse(_linnworkAppCredentialSettings.Token),
                Guid.Parse(_linnworkAppCredentialSettings.ApplicationId),
                Guid.Parse(_linnworkAppCredentialSettings.ApplicationSecret));

        var token = LinnworksMacroBaseStatic.authorized.Token.ToString();

        var jsondto = new JsonDto();

        jsondto.Script = @"SELECT
                                --oi.fkStockItemId_processed AS StockItemId,
                                --si.ItemNumber,
                                --CONCAT(sep_Brand.ProperyValue, '|', sep_eBayCat.ProperyValue) AS [Brand|eBayCategory],
                                sep_Brand.ProperyValue AS Brand,
                                sep_eBayCat.ProperyValue AS EbayCategory,
                                AVG(si.RetailPrice) AS AvgPriceRetail
                                FROM
                                StockItem si 
                                INNER JOIN StockItem_ExtendedProperties sep_Brand
                                        ON sep_Brand.fkStockItemId = si.pkStockItemID AND sep_Brand.ProperyName = 'Brand'
                                INNER JOIN StockItem_ExtendedProperties sep_eBayCat
                                        ON sep_eBayCat.fkStockItemId = si.pkStockItemID AND sep_eBayCat.ProperyName = 'eBay Category ID'
                                WHERE
                                si.IsArchived = '0' 
                                AND si.bLogicalDelete = '0'
                                GROUP BY sep_Brand.ProperyValue, sep_eBayCat.ProperyValue 
                                --oi.fkStockItemId_processed,
                                --si.ItemNumber,
                                --CONCAT(sep_Brand.ProperyValue, '|', sep_eBayCat.ProperyValue)";

        var jsonQuery = JsonConvert.SerializeObject(jsondto);
        var restResult = RestHelper.Send(jsonQuery, token);

        if (restResult.StatusCode == System.Net.HttpStatusCode.OK)
        {
            try
            {
                var itemDto = JsonConvert.DeserializeObject<PriceRetailResponseDto>(restResult.Content);

                for (int i = 0; i < itemDto.Results.Length;)
                {
                    var PriceRetailList = itemDto.Results.Skip(i).Take(2000).ToList();

                    DbCommand cmd = _context
                        .LoadStoredProc("sp_InsertPriceRetailSuggestion")
                        .WithSqlParam("json", JsonConvert.SerializeObject(PriceRetailList));

                    var insertresult = DbHelper.ExecuteStoredProc<dynamic>(cmd).ToList();

                    i = i + 2000;
                }
            }
            catch (Exception ex)
            {
                var systemErrorLog = new SystemLog()
                {
                    ModuleName = "SyncPriceRetail",
                    RequestHeader = "",
                    RequestJson = "",
                    ResponseJson = ex.InnerException.Message + " " + ex.Message,
                    Status = "PriceRetail Sync Failed Catch Exception",
                    IsError = true
                };

                _systemLogService.Create(systemErrorLog);
            }
        }
        else
        {
            var systemFailedLog = new SystemLog()
            {
                ModuleName = "SyncPriceRetail",
                RequestHeader = "",
                RequestJson = "",
                ResponseJson = null,
                Status = "PriceRetail Custom Script Query Failed",
                IsError = true
            };

            _systemLogService.Create(systemFailedLog);
        }

        return await new Result().SetSuccessAsync("success");
    }
}
