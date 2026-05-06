using AutoMapper.QueryableExtensions;

using Rishvi.Modules.EmailTemplates.Admin.Models.DTOs;
using Rishvi.Modules.EmailTemplates.CacheManagers;
using Rishvi.Modules.EmailTemplates.Models;
using Rishvi.Modules.EmailTemplates.Models.DTOs;
using Rishvi.Modules.EmailTemplates.Validators;

namespace Rishvi.Modules.EmailTemplates.Services;

/// <summary>
/// Service for managing email templates
/// </summary>
public class EmailTemplateService : IEmailTemplateService
{
    private readonly IMapper _mapper;
    private readonly IRepository<EmailTemplate> _emailTemplateRepository;
    private readonly EmailTemplateEditValidator _validatorEdit;
    private readonly IUnitOfWork _unitOfWork;

    public EmailTemplateService(
        IMapper mapper,
        IRepository<EmailTemplate> emailTemplateRepository,
        EmailTemplateEditValidator validatorEdit,
        IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _emailTemplateRepository = emailTemplateRepository;
        _validatorEdit = validatorEdit;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Check if email template is active
    /// </summary>
    /// <param name="emailTemplateType"></param>
    /// <returns></returns>
    public bool IsEmailTemplateActive(string emailTemplateType)
    {
        return _emailTemplateRepository
            .AsNoTracking()
            .Any(f => f.EmailTemplateType == emailTemplateType && f.IsActive);
    }

    /// <summary>
    /// List all email templates
    /// </summary>
    /// <returns></returns>
    public async Task<Result> ListAsync()
    {
        var data = await _emailTemplateRepository
            .AsNoTracking()
            .Select(s => new EmailTemplateListtDto
            {
                Id = s.Id,
                EmailTemplateType = s.EmailTemplateType,
                Name = s.Name,
                TemplateType = s.TemplateType == TemplateType.Admin ? "Admin" : s.TemplateType == TemplateType.User ? "User" : " ",
                Subject = s.Subject,
                IsActive = s.IsActive,
                IsActiveText = s.IsActive ? "Active" : "Inactive",
                CreatedAt = s.CreatedAt,
                UpdatedAt = s.UpdatedAt
            }).ToListAsync();

        return await new Result()
            .SetDataAsync(data);
    }

    /// <summary>
    /// Get email template by id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        return await new Result().SetDataAsync(
            id == Guid.Empty
                ? new EmailTemplateEditDto() { IsActive = true }
                : await _emailTemplateRepository
                    .AsNoTracking()
                    .Where(w => w.Id == id)
                    .ProjectTo<EmailTemplateEditDto>(new MapperConfiguration(mcg => mcg.CreateMap<EmailTemplate, EmailTemplateEditDto>()))
                    .FirstOrDefaultAsync());
    }

    /// <summary>
    /// Edit email template
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(EmailTemplateEditDto dto)
    {
        dto = dto ?? new EmailTemplateEditDto();

        var result = await _validatorEdit
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }

        var entity = await _emailTemplateRepository
            .AsNoTracking()
            .FirstAsync(s => s.Id == dto.Id);

        if (entity == null)
        {
            return null;
        }

        _mapper.Map(dto, entity);

        if (!string.IsNullOrEmpty(dto.ToEmail))
        {
            dto.ToEmails = dto.ToEmail.Trim().TrimEnd(',').Split(',').Select(s => new EmailClass
            {
                Email = s.Trim()
            }).ToList();
        }
        else
        {
            dto.ToEmails = new List<EmailClass>();
        }

        if (!string.IsNullOrEmpty(dto.CcEmail))
        {
            dto.CcEmails = dto.CcEmail.Trim().TrimEnd(',').Split(',').Select(s => new EmailClass
            {
                Email = s.Trim()
            }).ToList();
        }
        else
        {
            dto.CcEmails = new List<EmailClass>();
        }

        if (!string.IsNullOrEmpty(dto.BccEmail))
        {
            dto.BccEmails = dto.BccEmail.Trim().TrimEnd(',').Split(',').Select(s => new EmailClass
            {
                Email = s.Trim()
            }).ToList();
        }
        else
        {
            dto.BccEmails = new List<EmailClass>();
        }

        await _emailTemplateRepository.UpdateAsync(entity);
        await _unitOfWork.CommitAsync();

        EmailTemplateCacheManager.ClearCache();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        return result;
    }

    /// <summary>
    /// Check if email template is active
    /// </summary>
    /// <param name="emailTemplateType"></param>
    /// <returns></returns>
    public async Task<bool> IsEmailTemplateActiveAsync(string emailTemplateType)
    {
        return await _emailTemplateRepository.AsNoTracking().AnyAsync(f => f.EmailTemplateType == emailTemplateType && f.IsActive);
    }
}
