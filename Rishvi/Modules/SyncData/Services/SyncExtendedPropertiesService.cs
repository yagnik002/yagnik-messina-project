using Hangfire.Server;

using LinnworksAPI;

using LinnworksMacroHelpers;

using Rishvi.Modules.Core.Authorization;
using Rishvi.Modules.ErrorLogs.Models;
using Rishvi.Modules.ErrorLogs.Services;
using Rishvi.Modules.SyncData.Models;

using System.Data.SqlClient;

namespace Rishvi.Modules.SyncData.Services;

/// <summary>
/// Service responsible for managing extended properties.
/// </summary>
public class SyncExtendedPropertiesService : ISyncExtendedPropertiesService
{
    private readonly ISystemLogService _systemLogService;
    private readonly LinnworkAppCredentialSettings _linnworkAppCredentialSettings;
    private readonly IRepository<ExtendedProperties> _extendedPropertyRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ConnectionStringSettings _connectionStringSettings;

    private readonly List<string> _intrestedPropeties = new() { "Armpit to armpit (inches)", "Length (inches)", "Collar to hem (inches)", "Collar to Hem (inches)", "UK Shoe Size", "Rise (inches)", "Rise", "US Shoe Size", "Sole Length", "Height (inches)", "Width (inches)", "Chest Size", "Waist (inches)", "Armpit to cuff (inches)", "armpit to cuff (inches)", "EU Shoe Size", "Circumference (inches)", "Heel Height (inches)", "Gender", "Size", "eBay Category ID" };

    public SyncExtendedPropertiesService(
       ISystemLogService systemLogService,
       IRepository<ExtendedProperties> extendedPropertyRepository,
       IUnitOfWork unitOfWork,
       IOptions<ConnectionStringSettings> connectionStrings,
       IOptions<LinnworkAppCredentialSettings> linnworkAppCredentialSettings)
    {
        _systemLogService = systemLogService;
        _extendedPropertyRepository = extendedPropertyRepository;
        _unitOfWork = unitOfWork;
        _linnworkAppCredentialSettings = linnworkAppCredentialSettings.Value;
        _connectionStringSettings = connectionStrings.Value;
    }

    /// <summary>
    /// Sync extended properties
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    public Task<Result> SyncData(PerformContext context)
    {
        try
        {
            LinnworksMacroBaseStatic
                .AuthorizeByApplication(
                    Guid.Parse(_linnworkAppCredentialSettings.Token),
                    Guid.Parse(_linnworkAppCredentialSettings.ApplicationId),
                    Guid.Parse(_linnworkAppCredentialSettings.ApplicationSecret));

            CreateLogEntry("SyncExtendedPropertiesService", "Success", "Start", "", "", false);

            bool hasRecordExists = this._extendedPropertyRepository.Get().FirstOrDefault() != null;

            DateTime startDate = DateTime.UtcNow.AddDays(-8);
            DateTime endDate = DateTime.UtcNow;

            foreach (var item in _intrestedPropeties)
            {
                try
                {
                    string query = @"SELECT SI.ItemNumber, IE.ProperyValue
                                     FROM StockItem SI
                                     INNER JOIN Stockitem_ExtendedProperties IE ON IE.fkStockItemid = SI.pkStockItemID AND IE.ProperyName ='" + item + "'";

                    if (hasRecordExists)
                    {
                        query = query + " AND SI.CreationDate BETWEEN '" + startDate.ToString("yyyy-MM-dd") + "' AND '" + endDate.ToString("yyyy-MM-dd") + "'";
                    }

                    CustomScriptResult queryResult = LinnworksMacroBaseStatic
                        .Api
                        .Dashboards
                        .ExecuteCustomScriptQuery(new ExecuteCustomScriptQueryRequest() { Script = query });

                    if (queryResult?.TotalResults > 0)
                    {
                        string xml = JsonConvert.DeserializeXmlNode(JsonConvert.SerializeObject(new { queryResult.Results }), "DataList").OuterXml;
                        using (SqlConnection conn = new(_connectionStringSettings.Connection))
                        {
                            string spText = "dbo.SyncExtendedProperties";

                            SqlCommand cmd1 = new(spText, conn)
                            {
                                CommandType = CommandType.StoredProcedure
                            };

                            cmd1.Parameters.AddWithValue("@data", xml);
                            cmd1.Parameters.AddWithValue("@property", item);
                            cmd1.CommandTimeout = 600;

                            conn.Open();
                            cmd1.ExecuteNonQuery();
                            conn.Close();
                        }
                        context?.WriteLine($"Query Execute: {query}");
                        xml = string.Empty;
                        queryResult.Results.Clear();
                        Thread.Sleep(1000);
                    }
                }
                catch (Exception innerex)
                {
                    context?.WriteLine($"Error: {innerex.Message}");

                    CreateLogEntry("SyncExtendedPropertiesService", "Error", "End", "", innerex.Message, true);
                }
            }
            CreateLogEntry("SyncExtendedPropertiesService", "Success", "End", "", "", false);
        }
        catch (Exception ex)
        {
            context?.WriteLine($"Error: {ex.Message}");

            CreateLogEntry("SyncExtendedPropertiesService", "Error", "End", "", ex.Message, true);
        }

        return new Result()
            .SetSuccessAsync("success");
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
}
