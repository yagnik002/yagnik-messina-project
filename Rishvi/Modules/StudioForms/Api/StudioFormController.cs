using Rishvi.Modules.DatabaseForms.Models.DTOs;
using Rishvi.Modules.StudioForms.Data.Permissions;
using Rishvi.Modules.StudioForms.Models.DTOs;
using Rishvi.Modules.StudioForms.Services;

namespace Rishvi.Modules.StudioForms.Api;

/// <summary>
/// Controller for managing studio forms.
/// </summary>
[Route("api/studio-forms")]
public class StudioFormsController : BaseController
{
    private readonly IStudioFormService _studioFormService;

    /// <summary>
    /// Initializes a new instance of the <see cref="StudioFormsController"/> class.
    /// </summary>
    /// <param name="studioFormService">The studio form service.</param>
    public StudioFormsController(IStudioFormService studioFormService)
    {
        _studioFormService = studioFormService;
    }

    /// <summary>
    /// Gets studio form group by filter.
    /// </summary>
    /// <param name="dto">The filter DTO.</param>
    /// <returns>The result of the operation.</returns>
    [HttpGet("get-studio-form-group-by")]
    [AuthorizeApiAdminUser(permissions: [StudioFormPermission.List])]
    public async Task<IActionResult> GetStudioFormGroupByAsync([FromQuery] StudioFormGroupByFilterDto dto)
    {
        return Result(await _studioFormService.GetStudioFormGroupByAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Gets a list of studio forms.
    /// </summary>
    /// <param name="dto">The filter DTO.</param>
    /// <returns>The result of the operation.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [StudioFormPermission.List])]
    public async Task<IActionResult> Get([FromQuery] StudioFormFilterDto dto)
    {
        return Result(await _studioFormService.ListAsync(dto, HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Gets a studio form by ID.
    /// </summary>
    /// <param name="id">The studio form ID.</param>
    /// <returns>The result of the operation.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [StudioFormPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _studioFormService.ByIdAsync(id));
    }

    /// <summary>
    /// Gets the previous and next studio forms.
    /// </summary>
    /// <param name="dto">The filter DTO.</param>
    /// <returns>The result of the operation.</returns>
    [HttpGet("get-previous-next-studio-forms")]
    [AuthorizeApiAdminUser(permissions: [StudioFormPermission.List])]
    public async Task<IActionResult> GetPreviousNextDatabaseForms([FromQuery] StudioFormFilterDto dto)
    {
        return Result(await _studioFormService.GetPreviousNextStudioForms(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Creates a new studio form.
    /// </summary>
    /// <param name="dto">The creation DTO.</param>
    /// <returns>The result of the operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser(permissions: [StudioFormPermission.Create])]
    public async Task<IActionResult> Post([FromBody] StudioFormCreateDto dto)
    {
        return Result(await _studioFormService.CreateAsync(dto, HttpContext.Request.Headers));
    }

    
    /// <summary>
    /// Updates a studio form.
    /// </summary>
    /// <param name="dto">The edit DTO.</param>
    /// <returns>The result of the operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser(permissions: [StudioFormPermission.Edit])]
    public async Task<IActionResult> Put([FromBody] StudioFormEditDto dto)
    {
        return Result(await _studioFormService.EditAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Deletes studio forms.
    /// </summary>
    /// <param name="dto">The IDs DTO.</param>
    /// <returns>The result of the operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [StudioFormPermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _studioFormService.DeleteAsync(dto));
    }

    /// <summary>
    /// Recovers a list of studio forms.
    /// </summary>
    /// <param name="userId">The user ID.</param>
    /// <param name="studioId">The studio ID.</param>
    /// <param name="date">The date.</param>
    /// <returns>The result of the operation.</returns>
    [HttpGet, Route("recover-studio-forms-list/{userId:Guid}/{studioId:Guid}/{date}")]
    [AuthorizeApiAdminUser(permissions: [StudioFormPermission.Recover])]
    public async Task<IActionResult> RecoverStudioFormsListAsync(Guid userId, Guid studioId, string date)
    {
        return Result(await _studioFormService.RecoverStudioFormsListAsync(userId, studioId, date, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Deletes a group list of studio forms.
    /// </summary>
    /// <param name="userId">The user ID.</param>
    /// <param name="studioId">The studio ID.</param>
    /// <param name="date">The date.</param>
    /// <returns>The result of the operation.</returns>
    [HttpGet, Route("delete-studio-forms-group-list/{userId:Guid}/{studioId:Guid}/{date}")]
    [AuthorizeApiAdminUser(permissions: [StudioFormPermission.Delete])]
    public async Task<IActionResult> DeleteStudioFormsGroupListAsync(Guid userId, Guid studioId, string date)
    {
        return Result(await _studioFormService.DeleteStudioFormsGroupListAsync(userId, studioId, date, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Archives studio forms.
    /// </summary>
    /// <param name="dto">The IDs DTO with flag.</param>
    /// <returns>The result of the operation.</returns>
    [HttpPost, Route("archive")]
    [AuthorizeApiAdminUser(permissions: [StudioFormPermission.Archive])]
    public async Task<IActionResult> Archive([FromBody] IdsDtoWithFlag dto)
    {
        return Result(await _studioFormService.ArchiveAsync(dto));
    }

    /// <summary>
    /// Archives a group list of studio forms.
    /// </summary>
    /// <param name="userId">The user ID.</param>
    /// <param name="studioId">The studio ID.</param>
    /// <param name="date">The date.</param>
    /// <param name="isArchive">The archive flag.</param>
    /// <returns>The result of the operation.</returns>
    [HttpGet, Route("archive-studio-forms-group-list/{userId:Guid}/{studioId:Guid}/{date}/{isArchive}")]
    [AuthorizeApiAdminUser(permissions: [StudioFormPermission.Archive])]
    public async Task<IActionResult> ArchiveStudioFormsGroupListAsync(Guid userId, Guid studioId, string date, bool isArchive)
    {
        return Result(await _studioFormService.ArchiveStudioFormsGroupListAsync(userId, studioId, date, isArchive, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Saves studio form assigned users.
    /// </summary>
    /// <param name="dto">The list of assigned user DTOs.</param>
    /// <returns>The result of the operation.</returns>
    [HttpPost, Route("save-studio-form-assign-user")]
    [AuthorizeApiAdminUser(permissions: [StudioFormPermission.AssignedUsers])]
    public async Task<IActionResult> SaveStudioFormAssignUser([FromBody] List<StudioFormAssignUserDto> dto)
    {
        return Result(await _studioFormService.SaveStudioFormAssignUsers(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Gets studio form assigned users.
    /// </summary>
    /// <param name="studioId">The studio ID.</param>
    /// <param name="date">The date.</param>
    /// <returns>The result of the operation.</returns>
    [HttpGet, Route("studio-forms-assigned-users/{studioId:Guid}/{date}")]
    [AuthorizeApiAdminUser(permissions: [StudioFormPermission.AssignedUsers])]
    public async Task<IActionResult> GetStudioFormAssignedUsers(Guid studioId, DateTime date)
    {
        return Result(await _studioFormService.GetStudioFormAssignUsers(studioId, date));
    }

    /// <summary>
    /// Updates tags for studio forms.
    /// </summary>
    /// <param name="dto">The database form tags DTO.</param>
    /// <returns>The result of the operation.</returns>
    [HttpPost("update-tags-for-studio-form")]
    [AuthorizeApiAdminUser]
    public async Task<IActionResult> UpdateTagsForDbForms([FromBody] DatabaseFormTagsDto dto)
    {
        return Result(await _studioFormService.UpdateTagsAsync(dto));
    }

    /// <summary>
    /// Gets tags by studio.
    /// </summary>
    /// <param name="studioid">The studio ID.</param>
    /// <param name="date">The date.</param>
    /// <returns>The result of the operation.</returns>
    [HttpGet("get-tags-by-stuido")]
    public async Task<IActionResult> GetTagsByStudio(Guid studioid, DateTime date)
    {
        return Result(await _studioFormService.GetTagsByStudio(studioid, date));
    }

    /// <summary>
    /// Gets studio form ID by SKU.
    /// </summary>
    /// <param name="sku">The SKU.</param>
    /// <returns>The result of the operation.</returns>
    [HttpGet("get-studio-form-id-by-sku/{sku}")]
    public async Task<IActionResult> GetStudioFormIdBySkuAsync(string sku)
    {
        return Result(await _studioFormService.GetStudioFormIdBySkuAsync(sku));
    }

    /// <summary>
    /// Gets studio form user ID, studio ID, and date by SKU.
    /// </summary>
    /// <param name="sku">The SKU.</param>
    /// <returns>The result of the operation.</returns>
    [HttpGet("get-studio-form-user-studio-and-date-by-sku/{sku}")]
    public async Task<IActionResult> GetStudioFormUserIdStudioIdAndDateBySkuAsync(string sku)
    {
        return Result(await _studioFormService.GetStudioFormUserIdStudioIdAndDateBySkuAsync(sku));
    }
}
