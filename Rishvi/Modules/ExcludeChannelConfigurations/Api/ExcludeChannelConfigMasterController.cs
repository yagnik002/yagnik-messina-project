using Rishvi.Modules.ExcludeChannelConfigurations.Models.DTOs;
using Rishvi.Modules.ExcludeChannelConfigurations.Services;

namespace Rishvi.Modules.ExcludeChannelConfigurations.Api;

/// <summary>
/// Controller for managing exclude channel configurations.
/// </summary>
[Route("api/exclude-channel-config-masters")]
public class ExcludeChannelConfigurationsController : BaseController
{
	private readonly IExcludeChannelConfigMasterService _excludeChannelConfigMasterService;

	/// <summary>
	/// Initializes a new instance of the <see cref="ExcludeChannelConfigurationsController"/> class.
	/// </summary>
	/// <param name="excludeChannelConfigMasterService">The exclude channel configuration master service.</param>
	public ExcludeChannelConfigurationsController(
		IExcludeChannelConfigMasterService excludeChannelConfigMasterService)
	{
		_excludeChannelConfigMasterService = excludeChannelConfigMasterService;
	}

	/// <summary>
	/// Gets all exclude channels.
	/// </summary>
	/// <returns>A list of all exclude channels.</returns>
	[HttpGet("get-exclude-channel")]
	[AuthorizeApiAdminUser()]
	public async Task<IActionResult> GetAllExcludeChannelsAsync()
	{
		return Result(await _excludeChannelConfigMasterService.GetAllExcludeChannelsAsync());
	}

	/// <summary>
	/// Adds or updates exclude channels.
	/// </summary>
	/// <param name="dto">The exclude channel configuration master data transfer object.</param>
	/// <returns>The result of the add or update operation.</returns>
	[HttpPost, Route("add-update-excludechannels")]
	[AuthorizeApiAdminUser()]
	public async Task<IActionResult> AddUpdateExcludeChannels([FromBody] ExcludeChannelConfigMasterCreateDto dto)
	{
		return Result(await _excludeChannelConfigMasterService.AddUpdateExcludeChannels(dto));
	}

	/// <summary>
	/// Gets an exclude channel configuration by its ID.
	/// </summary>
	/// <param name="id">The ID of the exclude channel configuration.</param>
	/// <returns>The exclude channel configuration with the specified ID.</returns>
	[HttpGet("get-exclude-channel-config-byid/{id:Guid}")]
	[AuthorizeApiAdminUser()]
	public async Task<IActionResult> GetExcludeChannelConfigByIdAsync(Guid id)
	{
		return Result(await _excludeChannelConfigMasterService.GetExcludeChannelConfigByIdAsync(id));
	}
}
