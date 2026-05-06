using Microsoft.Extensions.Caching.Memory;

using Rishvi.Modules.LookUps.Data.Permissions;
using Rishvi.Modules.LookUps.Models.DTOs;
using Rishvi.Modules.LookUps.Services;

namespace Rishvi.Modules.LookUps.Api;

/// <summary>
/// Controller for managing look-ups.
/// </summary>
[Route("api/look-ups")]
public class LookUpsController : BaseController
{
    private readonly ILookUpService _lookUpService;
    private readonly IMemoryCache _memoryCache;

    /// <summary>
    /// Initializes a new instance of the <see cref="LookUpsController"/> class.
    /// </summary>
    /// <param name="lookUpService">The look-up service.</param>
    /// <param name="memoryCache">The memory cache.</param>
    public LookUpsController(
        ILookUpService lookUpService, IMemoryCache memoryCache)
    {
        _lookUpService = lookUpService;
        _memoryCache = memoryCache;
    }

    /// <summary>
    /// Gets a list of look-ups based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of look-ups.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [LookUpPermission.List])]
    public async Task<IActionResult> Get([FromQuery] LookUpFilterDto dto)
    {
        return Result(await _lookUpService.ListAsync(dto, HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Gets a look-up by its ID.
    /// </summary>
    /// <param name="id">The ID of the look-up.</param>
    /// <returns>The look-up with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [LookUpPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _lookUpService.ByIdAsync(id));
    }

    /// <summary>
    /// Creates a new look-up.
    /// </summary>
    /// <param name="dto">The look-up data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser(permissions: [LookUpPermission.Create])]
    public async Task<IActionResult> Post([FromBody] LookUpCreateDto dto)
    {
        this._memoryCache.Remove("GET_ALL_LOOKUP");
        return Result(await _lookUpService.CreateAsync(dto, HttpContext.Request.Headers));
    }

    

    /// <summary>
    /// Updates an existing look-up.
    /// </summary>
    /// <param name="dto">The look-up data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser(permissions: [LookUpPermission.Edit])]
    public async Task<IActionResult> Put([FromBody] LookUpEditDto dto)
    {
        this._memoryCache.Remove("GET_ALL_LOOKUP");
        return Result(await _lookUpService.EditAsync(dto));
    }

    /// <summary>
    /// Updates and deletes an existing look-up.
    /// </summary>
    /// <param name="dto">The look-up edit delete data transfer object.</param>
    /// <returns>The result of the update delete operation.</returns>
    [HttpPut("look-up-edit-delete")]
    [AuthorizeApiAdminUser(permissions: [LookUpPermission.Edit])]
    public async Task<IActionResult> EditDeleteAsync([FromBody] LookUpEditDeleteDto dto)
    {
        this._memoryCache.Remove("GET_ALL_LOOKUP");
        return Result(await _lookUpService.EditDeleteAsync(dto));
    }

    /// <summary>
    /// Deletes look-ups based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the look-ups to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [LookUpPermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        this._memoryCache.Remove("GET_ALL_LOOKUP");
        return Result(await _lookUpService.DeleteAsync(dto));
    }

    /// <summary>
    /// Gets all look-up master data.
    /// </summary>
    /// <returns>All look-up master data.</returns>
    [HttpGet, Route("get-all-look-up-master")]
    public async Task<IActionResult> GetAllLookUpMaster()
    {
        return Result(await _lookUpService.GetAllLookUpMaster());
    }

    /// <summary>
    /// Gets all look-ups.
    /// </summary>
    /// <returns>All look-ups.</returns>
    [HttpGet, Route("get-all-look-ups")]
    public async Task<IActionResult> GetAllLookUp()
    {
        var result = this._memoryCache.Get<Core.Result>("GET_ALL_LOOKUP");
        if (result == null)
        {
            result = await _lookUpService.GetAllLookUp();
            this._memoryCache.Set<Core.Result>("GET_ALL_LOOKUP", result, TimeSpan.FromMinutes(15));
        }

        return Result(result);
    }

    /// <summary>
    /// Gets look-up data for a dropdown based on the provided ID.
    /// </summary>
    /// <param name="id">The ID for the dropdown data.</param>
    /// <returns>The look-up data for the dropdown.</returns>
    [HttpGet, Route("get-look-up-for-dropdown/{id:int}")]
    public async Task<IActionResult> GetLookUpForDropdown(int id)
    {
        return Result(await _lookUpService.GetLookUpForDropdown(id));
    }

    /// <summary>
    /// Gets studio look-up data for a dropdown based on the provided ID.
    /// </summary>
    /// <param name="id">The ID for the studio dropdown data.</param>
    /// <returns>The studio look-up data for the dropdown.</returns>
    [HttpGet, Route("get-studio-look-up-for-dropdown/{id:int}")]
    public async Task<IActionResult> GetStudioLookUpForDropdown(int id)
    {
        return Result(await _lookUpService.GetStudioLookUpForDropdown(id));
    }
}
