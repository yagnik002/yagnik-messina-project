using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.EmailTemplates.Admin.Models.DTOs;
using Rishvi.Modules.EmailTemplates.Data.Permissions;
using Rishvi.Modules.EmailTemplates.Models;
using Rishvi.Modules.EmailTemplates.Services;

namespace Rishvi.Modules.EmailTemplates.Controllers;

/// <summary>
/// Controller for managing email templates.
/// </summary>
[ApiExplorerSettings(IgnoreApi = true)]
[Route("admin/email-templates/api")]
public class EmailTemplatesController : BaseController
{
    private readonly IEmailTemplateService _emailTemplateAdminService;

    /// <summary>
    /// Initializes a new instance of the <see cref="EmailTemplatesController"/> class.
    /// </summary>
    /// <param name="emailTemplateAdminService">The email template service.</param>
    public EmailTemplatesController(
        IEmailTemplateService emailTemplateAdminService)
    {
        _emailTemplateAdminService = emailTemplateAdminService;
    }

    /// <summary>
    /// Gets all email templates.
    /// </summary>
    /// <returns>A list of all email templates.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser([EmailTemplatePermission.List])]
    public async Task<IActionResult> Get()
    {
        return Result(await _emailTemplateAdminService.ListAsync());
    }

    /// <summary>
    /// Gets an email template by its ID.
    /// </summary>
    /// <param name="id">The ID of the email template.</param>
    /// <returns>The email template with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser([EmailTemplatePermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _emailTemplateAdminService.ByIdAsync(id));
    }

    /// <summary>
    /// Updates an existing email template.
    /// </summary>
    /// <param name="dto">The email template data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser([EmailTemplatePermission.Edit])]
    public async Task<IActionResult> Put([FromBody] EmailTemplateEditDto dto)
    {
        return Result(await _emailTemplateAdminService.EditAsync(dto));
    }

    /// <summary>
    /// Gets the email template types.
    /// </summary>
    /// <returns>A list of email template types.</returns>
    [HttpGet, Route("get-template-type")]
    [AuthorizeApiAdminUser([EmailTemplatePermission.List])]
    public async Task<IActionResult> GetEmailTemplateType()
    {
        return Result(await new Result().SetDataAsync(Enumeration.GetAll<TemplateType>()));
    }
}
