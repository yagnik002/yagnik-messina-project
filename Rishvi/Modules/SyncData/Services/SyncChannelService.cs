using LinnworksMacroHelpers;

using RestSharp;

using Rishvi.Modules.Core.Authorization;
using Rishvi.Modules.ErrorLogs.Models;
using Rishvi.Modules.ErrorLogs.Services;
using Rishvi.Modules.SyncData.Models.DTOs;

namespace Rishvi.Modules.SyncData.Services;

/// <summary>
/// Service responsible for managing sync channel.
/// </summary>
public class SyncChannelService : ISyncChannelService
{
    private readonly ISystemLogService _systemLogService;
    private readonly LinnworkAppCredentialSettings _linnworkAppCredentialSettings;

    public SyncChannelService(
        ISystemLogService systemLogService,
        IOptions<LinnworkAppCredentialSettings> linnworkAppCredentialSettings)
    {
        _systemLogService = systemLogService;
        _linnworkAppCredentialSettings = linnworkAppCredentialSettings.Value;
    }

    /// <summary>
    /// Sync Channel Download Listing
    /// </summary>
    /// <returns></returns>
    public async Task<Result> SyncChannelDownloadListing()
    {
        try
        {
            var systemErrorLog = new SystemLog()
            {
                ModuleName = "SyncChannelDownloadListing Start",
                RequestHeader = "",
                RequestJson = "",
                ResponseJson = "",
                Status = "Success",
                IsError = false
            };

            _systemLogService.Create(systemErrorLog);

            List<DownloadListingRequestDto> channelList = new List<DownloadListingRequestDto>();

            DownloadListingRequestDto channel = new DownloadListingRequestDto()
            {
                channelId = 5,
                source = "ETSY",
                functionName = "DownloadListings",
                propertyName = "DownloadListings"
            };

            channelList.Add(channel);

            LinnworksMacroBaseStatic
                .AuthorizeByApplication(
                    Guid.Parse(_linnworkAppCredentialSettings.Token),
                    Guid.Parse(_linnworkAppCredentialSettings.ApplicationId),
                    Guid.Parse(_linnworkAppCredentialSettings.ApplicationSecret));

            var token = LinnworksMacroBaseStatic.authorized.Token.ToString();

            foreach (var downloadListingRequestDto in channelList)
            {
                var requestBody = JsonConvert.SerializeObject(downloadListingRequestDto);

                var client = new RestClient("https://eu-ext.linnworks.net/api/ChannelIntegration/ExecConfigMethod");

                RestRequest request = new RestRequest();
                request.Method = Method.Get;

                request.AddHeader("Authorization", token);
                request.AddHeader("Content-Type", "application/json");

                request.AddParameter("application/json", requestBody, ParameterType.RequestBody);

                RestResponse response = client.Execute(request);

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var systemErrorLog1 = new SystemLog()
                    {
                        ModuleName = "SyncChannelDownloadListing",
                        RequestHeader = "",
                        RequestJson = requestBody,
                        ResponseJson = response.Content,
                        Status = "Success",
                        IsError = false
                    };

                    _systemLogService.Create(systemErrorLog1);
                }
                else
                {
                    var systemErrorLog2 = new SystemLog()
                    {
                        ModuleName = "SyncChannelDownloadListing",
                        RequestHeader = "",
                        RequestJson = requestBody,
                        ResponseJson = response.Content,
                        Status = "Error",
                        IsError = false
                    };

                    _systemLogService.Create(systemErrorLog2);
                }
            }
        }
        catch (Exception ex)
        {
            var systemErrorLog = new SystemLog()
            {
                ModuleName = "SyncChannelDownloadListing",
                RequestHeader = "",
                RequestJson = "",
                ResponseJson = ex.InnerException.Message + " " + ex.Message,
                Status = "Sync Channel Download Listing Failed Catch Exception",
                IsError = true
            };

            _systemLogService.Create(systemErrorLog);
        }

        return await new Result().SetSuccessAsync("success");
    }

    /// <summary>
    /// Sync Channel Linked SKU
    /// </summary>
    /// <returns></returns>
    public async Task<Result> SyncChannelLinkedSKU()
    {
        try
        {
            var systemErrorLog = new SystemLog()
            {
                ModuleName = "SyncChannelLinkedSKU Start",
                RequestHeader = "",
                RequestJson = "",
                ResponseJson = "",
                Status = "Success",
                IsError = false
            };

            _systemLogService.Create(systemErrorLog);

            List<LinkedSkuRequestDto> linkedSkuList = new List<LinkedSkuRequestDto>();

            LinkedSkuRequestDto linkedSku = new LinkedSkuRequestDto()
            {
                processId = Guid.NewGuid().ToString(),
                channelOptions = new ChannelOptions()
                {
                    ChannelId = 5,
                    Keyword = "",
                    Page = 1,
                    ShowLinked = true,
                    ShowOnPage = 50,
                    LinkAllBatchSize = 1000,
                    ShowUnlinked = true,
                    Source = "ETSY",
                    SubSource = "MessinaHembryVintage",
                    IsMultiLocation = false
                }
            };

            linkedSkuList.Add(linkedSku);

            LinnworksMacroBaseStatic
                .AuthorizeByApplication(
                    Guid.Parse(_linnworkAppCredentialSettings.Token),
                    Guid.Parse(_linnworkAppCredentialSettings.ApplicationId),
                    Guid.Parse(_linnworkAppCredentialSettings.ApplicationSecret));

            var token = LinnworksMacroBaseStatic.authorized.Token.ToString();

            foreach (var linkedSkuRequestDto in linkedSkuList)
            {
                var requestBody = JsonConvert.SerializeObject(linkedSkuRequestDto);

                var client = new RestClient("https://eu-ext.linnworks.net/api/ChannelMapping/LinkAutomaticallyBySku");

                RestRequest request = new RestRequest();
                request.Method = Method.Get;

                request.AddHeader("Authorization", token);
                request.AddHeader("Content-Type", "application/json");

                request.AddParameter("application/json", requestBody, ParameterType.RequestBody);

                RestResponse response = client.Execute(request);

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var systemErrorLog1 = new SystemLog()
                    {
                        ModuleName = "SyncChannelLinkedSKU",
                        RequestHeader = "",
                        RequestJson = requestBody,
                        ResponseJson = response.Content,
                        Status = "Success",
                        IsError = false
                    };

                    _systemLogService.Create(systemErrorLog1);
                }
                else
                {
                    var systemErrorLog2 = new SystemLog()
                    {
                        ModuleName = "SyncChannelLinkedSKU",
                        RequestHeader = "",
                        RequestJson = requestBody,
                        ResponseJson = response.Content,
                        Status = "Error",
                        IsError = false
                    };

                    _systemLogService.Create(systemErrorLog2);
                }
            }
        }
        catch (Exception ex)
        {
            var systemErrorLog = new SystemLog()
            {
                ModuleName = "SyncChannelLinkedSKU",
                RequestHeader = "",
                RequestJson = "",
                ResponseJson = ex.InnerException.Message + " " + ex.Message,
                Status = "Sync Channel Download Listing Failed Catch Exception",
                IsError = true
            };

            _systemLogService.Create(systemErrorLog);
        }

        return await new Result().SetSuccessAsync("success");
    }
}
